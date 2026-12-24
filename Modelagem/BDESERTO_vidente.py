from BDESERTO_kit import *

orb, R, tall = vec(0, 2.29, 0.1), 0.232, 0.95


def vidente():
    b = Bicho('vidente')
    b.bone('quadril', (0, 1.17, -0.03))
    b.bone('tronco', (0, 1.27, -0.035), 'quadril')
    b.bone('peito', (0, 1.47, -0.02), 'tronco')
    b.bone('pescoco', (0, 1.66, -0.045), 'peito')
    b.bone('nuca', (0, 1.83, -0.06), 'pescoco')
    b.bone('cabeca', (0, 1.98, 0.02), 'nuca')
    b.bone('olho', tuple(orb), 'cabeca')
    for q, e in lados:
        b.bone('aro' + e, (q * 0.03, 2.055, 0.06), 'cabeca')
        b.bone('gola' + e, (q * 0.075, 1.63, -0.07), 'peito')
        b.bone('braco' + e, (q * 0.165, 1.575, -0.03), 'peito')
        b.bone('antebraco' + e, (q * 0.27, 1.2, -0.08), 'braco' + e)
        b.bone('mao' + e, (q * 0.3, 0.8, 0.03), 'antebraco' + e)
        b.bone('dedos' + e, (q * 0.302, 0.68, 0.055), 'mao' + e)
        b.bone('fita' + e, (q * 0.285, 1.1, -0.11), 'antebraco' + e)
        b.bone('coxa' + e, (q * 0.085, 1.15, -0.03), 'quadril')
        b.bone('canela' + e, (q * 0.13, 0.74, 0.13), 'coxa' + e)
        b.bone('tarso' + e, (q * 0.135, 0.33, -0.15), 'canela' + e)
        b.bone('pe' + e, (q * 0.14, 0.05, -0.03), 'tarso' + e)
    b.bone('golaA', (0, 1.65, -0.105), 'peito')
    for i, (x, z) in enumerate(((-0.095, -0.075), (0.0, -0.115), (0.095, -0.075))):
        b.bone('manto%d' % (i + 1), (x, 1.19, z), 'quadril')
        b.bone('manto%db' % (i + 1), (x * 1.3, 0.83, z - 0.06), 'manto%d' % (i + 1))
    return b


def esculpe(b):
    m = Carne(b, 0.009, 0.035)
    m.on('pele', skin)
    m.ball((0, 1.16, -0.03), (0.1, 0.075, 0.08), 'quadril', 0.05)
    m.cone((0, 1.2, -0.035), (0, 1.38, -0.045), 0.052, 0.05, 'tronco', 0.05)
    m.ball((0, 1.52, -0.02), (0.118, 0.135, 0.1), 'peito', 0.055)
    m.ball((0, 1.46, 0.045), (0.07, 0.09, 0.05), 'peito', 0.04)
    m.cone((0.05, 1.59, -0.03), (0.155, 1.585, -0.03), 0.05, 0.046, 'peito', 0.035, True)
    m.cone((0, 1.6, -0.04), (0, 1.83, -0.062), 0.05, 0.034, 'pescoco', 0.04)
    m.cone((0, 1.83, -0.062), (0, 1.98, 0.02), 0.034, 0.036, 'nuca', 0.02)
    m.cone((0, 1.97, 0.01), (0, 2.03, 0.055), 0.04, 0.05, 'cabeca', 0.03)
    for q, e in lados:
        a, c, d, f = (b.at(k + e) for k in ('braco', 'antebraco', 'mao', 'dedos'))
        m.cone(a, c, 0.043, 0.027, 'braco' + e, 0.03)
        m.ball(mix(a, c, 0.24), (0.042, 0.09, 0.046), 'braco' + e, 0.03)
        m.ball(c, 0.032, 'antebraco' + e, 0.015)
        m.cone(c, d, 0.029, 0.021, 'antebraco' + e, 0.015)
        m.ball(mix(c, d, 0.2), (0.037, 0.09, 0.04), 'antebraco' + e, 0.03)
        m.cone(d, f, 0.024, 0.032, 'mao' + e, 0.015)
        a, c, d, f = (b.at(k + e) for k in ('coxa', 'canela', 'tarso', 'pe'))
        m.cone(a, c, 0.072, 0.037, 'coxa' + e, 0.04)
        m.ball(mix(a, c, 0.32) + (0, 0, 0.004), (0.058, 0.15, 0.068), 'coxa' + e, 0.03, swing_to((0, -1, 0), c - a))
        m.ball(c, 0.042, 'canela' + e, 0.02)
        m.cone(c, d, 0.037, 0.021, 'canela' + e, 0.015)
        m.ball(mix(c, d, 0.24) + (0, 0, -0.012), (0.034, 0.1, 0.042), 'canela' + e, 0.03, swing_to((0, -1, 0), d - c))
        m.cone(d, f, 0.022, 0.025, 'tarso' + e, 0.012)
        m.ball(f, (0.034, 0.028, 0.036), 'pe' + e, 0.015)
        for turn in (-34, 0, 34):
            w = euler(0, turn * q) @ vec(0, 0, 1)
            m.cone(f + (0, -0.012, 0), f + w * 0.12 + (0, -0.03, 0), 0.02, 0.015, 'pe' + e, 0.01)
        m.cone(f + (0, -0.012, 0), f + (q * 0.01, -0.03, -0.07), 0.018, 0.014, 'pe' + e, 0.01)
    m.stain('pele', pale, lambda p: np.minimum(np.minimum(p[:, 2] - 0.0, 0.05 + 0.02 * np.sin((p[:, 1] - 1.2) * 9) - np.abs(p[:, 0])), np.minimum(p[:, 1] - 1.235, 1.6 - p[:, 1])))
    for k in range(5): m.stain('pele', dark, lambda p, y=1.67 + 0.05 * k: np.minimum(0.0085 - np.abs(p[:, 1] - y - 0.35 * (p[:, 2] + 0.05)), 0.07 - np.abs(p[:, 0])))
    m.stain('pele', dark, lambda p: 0.44 + 0.03 * np.sin(p[:, 0] * 60 + p[:, 2] * 40) - p[:, 1])
    m.stain('pele', dark, lambda p: np.minimum(np.abs(p[:, 0]) - 0.25, 1.0 + 0.03 * np.sin(p[:, 2] * 60) - p[:, 1]))
    return m


def swing_to(a, b_):
    a, c = unit(vec(*a)), unit(vec(*b_))
    axis = np.cross(a, c)
    return np.eye(3) if np.linalg.norm(axis) < 1e-6 else spin(axis, math.degrees(math.atan2(np.linalg.norm(axis), a @ c)))


def aro(b, body, glow):
    section = lambda w, h: [(-w, -h * 0.35), (-w * 0.45, -h), (w * 0.35, -h * 0.9), (w, -h * 0.3), (w, h * 0.3), (w * 0.35, h * 0.9), (-w * 0.45, h), (-w, h * 0.35)]
    spot_ = lambda t: (math.radians(-97 + 180 * t), -0.03 - 0.055 * math.sin(math.pi * t) + 0.05 * max(0, t - 0.75))
    path, cuts = [], []
    for i in range(17):
        t = i / 16
        a, z = spot_(t)
        path.append(orb + vec(math.cos(a) * R * 0.95, math.sin(a) * R * (1.16 if a > 0 else 1.0), z))
        w = 0.018 + 0.036 * math.sin(math.pi * min(1, t * 0.95 + 0.06)) ** 0.8
        h = 0.022 + 0.03 * math.sin(math.pi * min(1, t * 0.9 + 0.08))
        k = 1 - max(0, t - 0.9) * 8.5
        cuts.append(section(w * k, h * k))
    d = unit(path[9] - path[7])
    inner = unit(np.cross((0, 0, 1), d)) @ unit(orb - path[8]) > 0
    side = Pile()
    sweep(side, path, cuts, [shell, shell, rim, meat, rim, shell, shell, shell] if inner else [shell, rim, rim, shell, shell, rim, rim, meat], 'aroD')
    body.join(side)
    body.raw(flip(side.points), side.faces[:, ::-1], 'White', 'aroE', 40)
    body.colors[-len(side.faces):] = side.colors
    for q, e in lados:
        for t, size in ((0.27, 0.1), (0.45, 0.15), (0.63, 0.15), (0.8, 0.1)):
            a, z = spot_(t)
            d = vec(q * math.cos(a), math.sin(a), 0)
            c = orb + d * R * (1.16 if a > 0 else 1.0) + vec(0, 0, z)
            claw(body, c + d * 0.008, c + d * size + vec(0, 0.02, -size * 0.55), 0.03, 'aro' + e, shell, rim, (0, 0.012, 0.012), 6, 0.62, 0.6)
        for t, size in ((0.36, 0.011), (0.53, 0.0135), (0.7, 0.011)):
            a, z = spot_(t)
            d = vec(q * math.cos(a), math.sin(a), 0)
            lantern(body, glow, orb + d * R * (1.16 if a > 0 else 1.0) * 0.96 + vec(0, 0, z + 0.044) - d * 0.012, vec(0, 0, 1) - d * 0.35, size, 'aro' + e, deep)
        for i in range(2): body.tube([(q * (0.012 + 0.02 * i), 2.02, 0.06), (q * (0.02 + 0.03 * i), 2.07, 0.085), (q * (0.018 + 0.05 * i), 2.115 + 0.012 * i, 0.09)], [0.012, 0.009, 0.004], meat, 'cabeca', 6)
    glow.sphere(orb, 0.068, light, 'olho', None, 9, 16)
    for k in range(3):
        t = math.radians(90 + 120 * k)
        d = vec(math.cos(t), math.sin(t), 0)
        body.crystal(orb + d * 0.086, orb + d * 0.128, 0.0115, pale, 'olho', 5, 0.35)


def vestes(b, m, body, glow):
    for i, (y, w, bone) in enumerate(((1.585, 0.1, 'peito'), (1.49, 0.112, 'peito'), (1.395, 0.085, 'tronco'), (1.31, 0.066, 'tronco'), (1.215, 0.086, 'quadril'))): plate(body, (0, y, onto(m, (0, y, 0), (0, 0, -1))[0][2] + 0.008), (0, -1, 0.04), (0, 0.1, -1), (0.135, w), bone, 82, 0.016, 0.017, 5, 9, 0.35, 0.0, point=0.4)
    for bone, out, L in (('golaA', (0, 0.35, -1), 0.34), ('golaE', (-1, 0.3, -0.42), 0.27), ('golaD', (1, 0.3, -0.42), 0.27)):
        o = unit(vec(*out))
        petal(body, None, b.at(bone) - o * 0.03, unit(vec(0, 1, 0) + o * 0.42), o, L, 0.085, bone, 56, 0.018, 0.4, 0.62, 0.05, 0.05, 0.7, 9, 9, 0, veins=False)
    neck = vec(0, 1.515, 0)
    spot_, n = onto(m, neck, (0, -0.05, 1))
    for turn in (0, 120, 240):
        t = math.radians(turn)
        d = vec(math.sin(t), math.cos(t), 0)
        s = vec(math.cos(t), -math.sin(t), 0)
        body.slab([(-0.021, 0.006), (-0.03, 0.036), (0, 0.082), (0.03, 0.036), (0.021, 0.006)], 0.02, shell, 'peito', np.stack([s, d, np.cross(s, d)], axis=1) if np.cross(s, d)[2] > 0 else np.stack([-s, d, np.cross(-s, d)], axis=1), spot_ + vec(0, 0, 0.004), 0.45, dome=0.006)
    for turn in (60, 180, 300):
        t = math.radians(turn)
        d = vec(math.sin(t), math.cos(t), 0)
        glow.tube([spot_ + d * 0.004 + vec(0, 0, 0.012), spot_ + d * 0.03 + vec(0, 0, 0.012), spot_ + d * 0.052 + vec(0, 0, 0.004)], [0.007, 0.0065, 0.002], light, 'peito', 6)
    glow.sphere(spot_ + vec(0, 0, 0.012), (0.012, 0.012, 0.009), light, 'peito', None, 5, 8)
    for q, e in lados:
        a, c, d, f = (b.at(k + e) for k in ('braco', 'antebraco', 'mao', 'dedos'))
        plate(body, a + (q * 0.035, 0.034, 0), (q * 1, -0.55, 0), (q * 0.45, 1, 0), (0.2, 0.066), 'braco' + e, 84, 0.018, 0.018, 6, 9, 0.4, 0.03, point=0.45)
        plate(body, a + (q * 0.075, -0.035, 0), (q * 0.5, -1, 0), (q, 0.4, 0), (0.15, 0.052), 'braco' + e, 80, 0.014, 0.015, 5, 9, 0.35, 0.02, point=0.45)
        out = unit(vec(q * 0.8, 0, -0.6))
        for t, w in ((0.06, 0.046), (0.38, 0.041), (0.68, 0.033)): plate(body, mix(c, d, t) + out * (w - 0.014), d - c, out, (0.165, w), 'antebraco' + e, 86, 0.012, 0.014, 5, 7, 0.35, point=0.4)
        for t, s in ((0.2, 0.012), (0.42, 0.01), (0.62, 0.008)):
            p, n = onto(m, mix(c, d, t), (q * -0.45, 0, 1), -0.002, 0.12)
            lantern(body, glow, p, n, s, 'antebraco' + e, dark)
        down = unit(f - d)
        for turn in (90, 210, 330):
            t = math.radians(turn)
            r = vec(q * math.cos(t), 0, math.sin(t))
            one = f + r * 0.02
            two = one + down * 0.125 + r * 0.045
            body.tube([one - down * 0.012, mix(one, two, 0.5) + r * 0.013, two], [0.0165, 0.0135, 0.012], dark, 'dedos' + e, 7)
            claw(body, two - down * 0.008, two + down * 0.15 - r * 0.014, 0.014, 'dedos' + e, shell, 'Bone', tuple(r * 0.018), 6, 1.0, 0.45)
        glow.sphere(f + down * 0.032, 0.0155, light, 'mao' + e, None, 5, 8)
        a, c, d, f = (b.at(k + e) for k in ('coxa', 'canela', 'tarso', 'pe'))
        out = unit(vec(q, 0.2, 0.55))
        plate(body, mix(a, c, 0.2) + out * 0.045, c - a, out, (0.24, 0.066), 'coxa' + e, 74, 0.014, 0.016, 6, 9, 0.45, point=0.5)
        plate(body, c + (0, 0.012, 0.034), unit(d - c) + vec(0, 0, 0.3), (q * 0.1, 0.35, 1), (0.16, 0.047), 'canela' + e, 80, 0.008, 0.014, 5, 7, 0.4, point=0.4)
        claw(body, d + (0, 0, -0.006), d + (0, 0.05, -0.1), 0.02, 'tarso' + e, shell, rim, (0, -0.01, 0))
        for turn in (-34, 0, 34):
            w = euler(0, turn * q) @ vec(0, 0, 1)
            claw(body, f + w * 0.075 + (0, -0.018, 0), f + w * 0.175 + (0, -0.044, 0), 0.0185, 'pe' + e, shell, 'Bone', (0, 0.012, 0), 6, 1.0, 0.5)
        claw(body, f + (q * 0.006, -0.018, -0.045), f + (q * 0.012, -0.042, -0.11), 0.016, 'pe' + e, shell, 'Bone', (0, 0.01, 0), 6, 1.0, 0.5)
        a, c = b.at('antebraco' + e), b.at('mao' + e)
        rows = []
        for i in range(9):
            t = i / 8
            root_ = mix(a, c, 0.03 + 0.7 * t) + vec(q * 0.01, 0, -0.022)
            deepness = 0.25 * math.sin(math.pi * min(1, t * 0.82 + 0.18)) * (1.0 if i % 2 else 0.72)
            rows.append([root_, root_ + vec(q * 0.016, -0.02 - deepness * 0.3, -deepness * 0.42), root_ + vec(q * 0.022, -0.045 - deepness * 0.75, -deepness * 0.8)])
        hold = lambda p, e=e: {'antebraco' + e: np.clip(1 - (-(p[:, 2] + 0.09)) / 0.06, 0, 1), 'fita' + e: 1 - np.clip(1 - (-(p[:, 2] + 0.09)) / 0.06, 0, 1)}
        body.sheet(rows, lambda u, v: meat if v < 0.6 else rim, hold, 0.009, 60, deep)
    for i in range(3):
        first, second = 'manto%d' % (i + 1), 'manto%db' % (i + 1)
        top, mid = b.at(first), b.at(second)
        side = vec(1, 0, 0) if i == 1 else unit(vec(0.72, 0, 0.7 if i == 0 else -0.7))
        out = unit(np.cross(side, (0, 1, 0)))
        out = -out if out[2] > 0 else out
        end = mid + (mid - top) * (1.15 if i == 1 else 0.85) + vec(0, 0, -0.03)
        path = [top + vec(0, 0.035, 0.01), mix(top, mid, 0.5) + out * 0.012, mid + out * 0.012, mix(mid, end, 0.55), end]
        fat = (0.62, 0.95, 1.0, 0.68, 0.05)
        wide = 0.082 if i == 1 else 0.07
        rows = [[p + side * wide * f * w + out * (0.02 * (1 - w * w)) for w in (-1, -0.8, -0.3, 0, 0.3, 0.8, 1)] for p, f in zip(path, fat)]
        weights = lambda p, y=mid[1], first=first, second=second: {first: np.clip((p[:, 1] - y + 0.07) / 0.14, 0, 1), second: 1 - np.clip((p[:, 1] - y + 0.07) / 0.14, 0, 1)}
        body.sheet(rows, lambda u, v: rim if v < 0.1 or v > 0.9 or u > 0.9 else shell, weights, 0.013, 60, dark)


def completo():
    b = vidente()
    m = esculpe(b)
    body, glow = m.mesh(3200, True), Pile()
    aro(b, body, glow)
    vestes(b, m, body, glow)
    b.part('corpo;base', body)
    b.part('brilho;base', glow)
    for _, pile, _ in b.parts: pile.points = pile.points * tall
    b.bones = {name: (pivot * tall, parent) for name, (pivot, parent) in b.bones.items()}
    return b


if __name__ == '__main__':
    b = completo()
    base = joined(b)
    if '-foto' in sys.argv:
        conjura = posed(b, {'bracoE': (-70, -10, -40), 'bracoD': (-70, 10, 40), 'antebracoE': (-60, 0, 20), 'antebracoD': (-60, 0, -20), 'peito': (-8, 0, 0)})
        shot('vid_a', [moved(base, (-1.5, 0, 0), 15), moved(base, (-0.4, 0, 0), 90), moved(base, (0.7, 0, 0), 200), moved(conjura, (1.9, 0, 0), 10)], (0.2, 1.4, 6.0), (0.2, 1.25, 0), 48, (1700, 950))
        shot('vid_b', [moved(base, (0, 0, 0), 20)], (0.3, 2.2, 1.9), (0, 1.95, 0), 42, (1000, 950))
    b.finish()
