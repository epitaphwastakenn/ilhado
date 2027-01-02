from FAUNA_kit import *

f = Bicho('onca')
f.quadrupede((0, 0.58, 0), (0, 0.6, -0.2), (0, 0.58, 0.16), (0, 0.64, 0.4), (0, 0.7, 0.56), (0, 0.655, 0.6), (0.082, 0.785, 0.55), [(0, 0.6, -0.5), (0, 0.46, -0.66), (0, 0.31, -0.78), (0, 0.25, -0.95)],
    ((0.1, 0.54, 0.32), (0.125, 0.35, 0.25), (0.125, 0.1, 0.31), (0.125, 0, 0.35)), ((0.095, 0.55, -0.37), (0.13, 0.36, -0.27), (0.12, 0.18, -0.5), (0.12, 0, -0.43)))
gold, deep, cream, black = (216, 146, 62), (176, 102, 38), (243, 226, 196), (30, 21, 17)
head = (0, 0.7, 0.66)
zoom = [(head, 1.3, 0.2)]


def pata(m, bone, x, z, both=True, big=1.0):
    m.cone((x, 0.1, z - 0.045), (x, 0.045, z - 0.01), 0.044 * big, 0.05 * big, bone, 0.02, both)
    for k in range(4):
        u = k - 1.5
        m.cone((x + u * 0.024 * big, 0.046, z), (x + u * 0.03 * big, 0.027, z + 0.058 - abs(u) * 0.012), 0.027 * big, 0.026 * big, bone, 0.01, both)


def make(f):
    m = f.massa(0.0075, 0.032)
    m.ball((0, 0.545, 0.2), (0.15, 0.185, 0.25), 'peito', 0.05)
    m.ball((0, 0.6, 0.3), (0.12, 0.13, 0.17), 'peito', 0.06)
    m.ball((0, 0.535, -0.08), (0.135, 0.155, 0.27), 'corpo', 0.08)
    m.ball((0, 0.47, -0.1), (0.105, 0.11, 0.2), 'corpo', 0.07)
    m.ball((0, 0.57, -0.36), (0.135, 0.145, 0.19), 'quadril', 0.07)
    m.ball((0.075, 0.655, 0.25), (0.05, 0.08, 0.1), 'peito', 0.05, None, True)
    m.chain([(0, 0.62, 0.34), (0, 0.66, 0.46), (0, 0.7, 0.58)], [0.135, 0.118, 0.1], ['pescoco', 'pescoco'], 0.07)
    m.cone((0.09, 0.56, 0.3), (0.118, 0.44, 0.31), 0.09, 0.078, 'pernaFD', 0.05, True)
    m.cone((0.118, 0.44, 0.3), (0.126, 0.34, 0.255), 0.076, 0.058, 'pernaFD', 0.04, True)
    m.cone((0.126, 0.34, 0.255), (0.125, 0.12, 0.3), 0.058, 0.044, 'canelaFD', 0.03, True)
    pata(m, 'pataFD', 0.125, 0.345, True, 1.14)
    m.cone((0.09, 0.56, -0.36), (0.125, 0.39, -0.3), 0.122, 0.078, 'pernaTD', 0.06, True)
    m.cone((0.128, 0.37, -0.275), (0.12, 0.2, -0.47), 0.064, 0.038, 'canelaTD', 0.03, True)
    m.ball((0.124, 0.3, -0.38), (0.042, 0.075, 0.055), 'canelaTD', 0.03, None, True)
    m.cone((0.12, 0.19, -0.495), (0.12, 0.07, -0.455), 0.038, 0.042, 'pataTD', 0.02, True)
    pata(m, 'pataTD', 0.12, -0.43, True, 1.02)
    m.chain([(0, 0.62, -0.47), (0, 0.47, -0.655), (0, 0.32, -0.775), (0, 0.25, -0.94), (0, 0.285, -1.08)], [0.052, 0.036, 0.034, 0.034, 0.03], ['cauda1', 'cauda2', 'cauda3', 'cauda4'], 0.05)
    c = 'cabeca'
    m.ball((0, 0.725, 0.61), (0.106, 0.095, 0.115), c, 0.04)
    m.ball((0.068, 0.685, 0.625), (0.066, 0.066, 0.074), c, 0.04, None, True)
    m.cone((0, 0.772, 0.65), (0, 0.724, 0.762), 0.047, 0.036, c, 0.05)
    m.cone((0.03, 0.682, 0.7), (0.027, 0.678, 0.772), 0.047, 0.034, c, 0.03, True)
    m.ball((0.024, 0.685, 0.772), (0.027, 0.025, 0.03), c, 0.01, None, True)
    m.cone((0, 0.728, 0.74), (0, 0.716, 0.806), 0.027, 0.0185, c, 0.014)
    m.cone((0.02, 0.775, 0.69), (0.074, 0.772, 0.655), 0.024, 0.029, c, 0.025, True)
    m.ball((0.058, 0.737, 0.69), (0.024, 0.021, 0.022), c, 0.012, None, True, True)
    m.box((0, 0.63, 0.725), (0.09, 0.026, 0.1), c, 0.01, euler(2), 0.01, cut=True)
    m.cone((0.07, 0.78, 0.55), (0.09, 0.808, 0.542), 0.036, 0.029, 'orelhaD', 0.018, True)
    m.ball((0.089, 0.802, 0.576), (0.022, 0.026, 0.02), 'orelhaD', 0.01, None, True, True)
    body = f.malha(m, 4700, zoom)
    legs = lambda p: p[:, 1] < 0.42
    radius = lambda p, n: np.where(np.linalg.norm(p - vec(*head), axis=1) < 0.19, 0.027, np.where(p[:, 2] < -0.56, 0.05, np.where(p[:, 1] < 0.2, 0.032, np.where(p[:, 1] < 0.4, 0.046, np.where((p[:, 2] > 0.42), 0.05, 0.074)))))
    seeds, ways, sizes = semeia(body, radius, 4)
    spin = np.random.default_rng(8).uniform(0, math.tau, (len(seeds), 3))

    def tone(p, n):
        x, y, z = p.T
        face = np.linalg.norm(p - vec(*head), axis=1)
        under = ramp(-0.35, -0.85, n[:, 1]) * (y > 0.3) * (z < 0.5)
        under = np.maximum(under, ramp(0.49, 0.41, y) * ramp(0.07, 0.03, np.abs(x)) * (y > 0.3))
        inner = ramp(0.095, 0.06, np.abs(x)) * (y < 0.42) * (z > -0.6)
        light = np.clip(np.maximum(under, inner * 0.8), 0, 1)
        out = tinge(flat(p, gold), deep, ramp(0.64, 0.74, y) * (face > 0.1) * 0.55)
        muzzle = ramp(0.012, -0.012, np.hypot(np.abs(x) - 0.028, (y - 0.672) * 1.1) - 0.045) * (z > 0.69)
        brows = ramp(0.014, 0.004, np.hypot(np.abs(x) - 0.052, (y - 0.772) * 1.6)) * (z > 0.66)
        chin = ramp(0.675, 0.655, y) * (z > 0.5)
        light = np.clip(light + muzzle + chin + brows * 0.8, 0, 1)
        out = tinge(out, cream, light)
        near, far = perto(p, seeds)
        r, off = sizes[near], p - seeds[near]
        up = np.where(np.abs(ways[near][:, 1:2]) > 0.8, vec(0, 0, 1)[None], vec(0, 1, 0)[None])
        a = unit(np.cross(up, ways[near]))
        b = np.cross(ways[near], a)
        turn = np.arctan2(np.sum(off * b, axis=1), np.sum(off * a, axis=1))
        wobble = 1 + 0.16 * np.sin(2 * turn + spin[near, 0]) + 0.1 * np.sin(5 * turn + spin[near, 1]) + 0.35 * (grain(p, 60, 5) - 0.5)
        u = far / r * wobble
        gaps = np.sin(3 * turn + spin[near, 2]) + 0.45 * np.sin(5 * turn + spin[near, 0])
        ringed = (r > 0.06) | ((r > 0.045) & (y > 0.42) & (z > -0.56))
        ring = ramp(0.16, 0.1, np.abs(u - 0.44)) * ramp(-0.95, -0.6, gaps)
        dot = ramp(0.13, 0.08, np.hypot(u, 0.02)) * (np.sin(spin[near, 1] * 7) > -0.2)
        solid = ramp(0.42, 0.34, u)
        fill = ramp(0.46, 0.4, u) * ringed
        out = tinge(out, deep, fill * (1 - light) * 0.75)
        mark = np.where(ringed, np.maximum(ring, dot), solid)
        free = 1 - np.clip(muzzle * 1.2 + (z > 0.7) * 1.0 + brows, 0, 1)
        out = tinge(out, black, mark * free * np.where(light > 0.5, 0.86, 0.96))
        bands = (z < -0.72) & (y < 0.5)
        along_ = np.where(bands, np.arctan2(z + 0.72, 0.4 - y), 0)
        rings = ramp(0.25, 0.5, np.sin((z * 1.0 - y * 0.35) * 58)) * ramp(-0.74, -0.8, z)
        out = tinge(out, black, np.maximum(rings, ramp(-1.0, -1.03, z)) * 0.95)
        whisk = np.minimum.reduce([np.hypot(z - 0.752 + k * 0.014, y - 0.69 + j * 0.011 + k * 0.002) for k in range(3) for j in range(3)])
        out = tinge(out, black, ramp(0.0042, 0.0026, whisk) * (np.abs(x) > 0.035))
        nose = ramp(0.003, -0.003, np.maximum(np.abs(x) - 0.019 - (y - 0.712) * 0.5, np.abs(y - 0.716) - 0.0135)) * ramp(0.782, 0.79, z)
        out = tinge(out, (196, 104, 92), nose)
        out = tinge(out, (26, 16, 16), np.maximum(line(np.abs(x) - 0.01 - (0.712 - y) * 0.3, 0.0045) * (np.abs(y - 0.712) < 0.007) * (z > 0.79), line(x, 0.0028) * (y < 0.704) * ramp(0.672, 0.684, y) * (z > 0.77)))
        out = tinge(out, (196, 160, 122), muzzle * np.clip(ramp(0.02, 0.0, np.abs(x)) * 0.4 + ramp(0.045, 0.062, np.abs(x)) * 0.5 + ramp(0.69, 0.668, y) * 0.35, 0, 1))
        lip = ramp(0.6635, 0.6585, y + 0.14 * np.maximum(0, 0.69 - z)) * (z > 0.64) * (z < 0.82) * (y > 0.64)
        out = tinge(out, (26, 16, 16), lip)
        roof = (n[:, 1] < -0.7) * (z > 0.62) * (np.abs(x) < 0.048) * (y > 0.63) * (y < 0.672)
        out = tinge(out, (150, 62, 62), roof)
        eye = np.linalg.norm(np.stack([(np.abs(x) - 0.058) * 0.9, y - 0.737 - (np.abs(x) - 0.058) * 0.35, (z - 0.69) * 0.8], axis=1), axis=1)
        out = tinge(out, black, ramp(0.0285, 0.0245, eye) * (z > 0.64) * (z < 0.73))
        out = tinge(out, black, ramp(0.0055, 0.003, np.abs(np.abs(x) - 0.043 + (0.735 - y) * 0.35)) * ramp(0.7, 0.72, y) * (y < 0.735) * (z > 0.7) * 0.8)
        ear = (y > 0.782) * (np.abs(x) > 0.062) * (z < 0.6)
        inside_ = ear * (n[:, 2] > 0.25)
        out = tinge(out, black, ear * (n[:, 2] < 0.1) * ramp(0.02, 0.026, np.hypot(np.abs(x) - 0.088, y - 0.806)) * 0.95)
        out = tinge(out, (196, 158, 128), inside_ * 0.85)
        toes = (y < 0.05) * line(np.sin((np.abs(x) - 0.1225) * 118), 0.24) * (n[:, 2] > 0.1)
        out = tinge(out, black, toes * 0.55)
        out = tinge(out, (60, 40, 36), ramp(-0.75, -0.9, n[:, 1]) * (y < 0.02))
        return out * (0.84 + 0.32 * fios(p, 210, 2, 0.4))[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    j = f.massa(0.0055, 0.03)
    j.cone((0.042, 0.642, 0.61), (0.02, 0.645, 0.752), 0.024, 0.021, 'mandibula', 0.02, True)
    j.ball((0, 0.645, 0.76), (0.032, 0.021, 0.024), 'mandibula', 0.02)
    j.ball((0, 0.646, 0.69), (0.045, 0.018, 0.08), 'mandibula', 0.02)
    j.ball((0, 0.677, 0.7), (0.03, 0.02, 0.08), 'mandibula', 0.01, cut=True)

    def jaw(p, n):
        out = flat(p, cream) * (0.86 + 0.28 * grain(p, 240, 2))[:, None]
        up = ramp(0.45, 0.7, n[:, 1]) * (np.abs(p[:, 0]) < 0.034) * (p[:, 2] > 0.62)
        out = tinge(out, (170, 70, 72), up)
        return tinge(out, (26, 16, 16), line(n[:, 1] - 0.45, 0.3) * (p[:, 1] > 0.65) * (p[:, 2] > 0.64))
    f.layer(f.malha(j, 420), jaw, 1.8)
    extra = Pile()
    extra.sphere((0, 0.661, 0.695), (0.018, 0.007, 0.055), 'White', 'mandibula', euler(4), 5, 8)
    f.layer(extra, lambda p, n: flat(p, (206, 92, 96)), 2)
    teeth = Pile()
    for s in (-1, 1):
        teeth.spike((s * 0.028, 0.668, 0.765), (s * 0.029, 0.628, 0.77), 0.0085, 'White', 'cabeca', 6, steps=2)
        teeth.spike((s * 0.02, 0.65, 0.757), (s * 0.021, 0.682, 0.76), 0.0068, 'White', 'mandibula', 6, steps=2)
        for k in range(2): teeth.spike((s * (0.035 + k * 0.005), 0.668, 0.725 - k * 0.026), (s * (0.035 + k * 0.005), 0.65, 0.723 - k * 0.026), 0.0085, 'White', 'cabeca', 5, steps=1)
    for s in (-1, 1):
        for leg, x, z, big in (('pataF', 0.125, 0.345, 1.14), ('pataT', 0.12, -0.43, 1.02)):
            for k in range(4):
                u = k - 1.5
                tip = vec(s * x + u * 0.03 * big, 0.034, z + 0.078 - abs(u) * 0.012 + 0.026 * (big - 1))
                teeth.spike(tip, tip + (0, -0.016, 0.017), 0.0065, 'White', leg + ('D' if s > 0 else 'E'), 5, steps=1)
    f.layer(teeth, lambda p, n: tinge(flat(p, (244, 236, 214)), (70, 54, 44), ramp(0.1, 0.05, p[:, 1]) * 0.8), 1.5, 0.3)
    f.olho((0.058, 0.737, 0.686), 0.0215, (0.5, 0.1, 1), ((226, 196, 76), (150, 120, 30)), 0.3, (40, 30, 22), (54, 34, 22), open_=117, brava=0.3, luz=(120, 150, 40))


def entorta(p):
    w = ramp(0.33, 0.56, p[:, 2])[:, None]
    center = vec(0, 0.67, 0.48)
    out = p + (center + (p - center) * 0.89 - vec(0, 0.012, 0.05) - p) * w
    lift = np.exp(-((p[:, 2] - 0.24) / 0.13) ** 2 - ((np.abs(p[:, 0]) - 0.055) / 0.06) ** 2) * ramp(0.56, 0.7, p[:, 1])
    out[:, 1] += 0.045 * lift
    return out


f.entorta = entorta
f.esculpe(make)
base = dict(pescoco=(8, 0, 0), cabeca=(-6, 0, 0), cauda1=(-4, 0, 0), cauda4=(-14, 0, 0))


def rabo(t, k=1.0):
    return dict(cauda1=(-4, 6 * k * onda(t), 0), cauda2=(2, 12 * k * onda(t, 1, -0.1), 0), cauda3=(4, 18 * k * onda(t, 1, -0.2), 0), cauda4=(-16 - 10 * onda(t, 2, -0.3), 24 * k * onda(t, 1, -0.3), 0))


def parado(t):
    b, s = onda(t, 2), onda(t)
    look = 20 * max(-1, min(1, 1.7 * onda(t, 1, 0.1)))
    return Pose((0.014 * s, -0.01 + 0.004 * b, 0), {**base, **rabo(t), **piscada(f, t, (0.26, 0.8)), 'corpo': (0, 0, 0.8 * s), 'peito': (-1.2 * b, 0, -0.8 * s), 'pescoco': (8 + 1.2 * b, look * 0.5, 0), 'cabeca': (-6 - b, look * 0.6, 0.1 * look), 'orelhaE': (0, 16 * max(0, onda(t, 3)), 0), 'orelhaD': (0, -16 * max(0, onda(t, 2, 0.4)), 0)})


f.clip('parado', 4.5, [parado(i / 40) for i in range(40)], True)
walking = {**base, 'pescoco': (20, 0, 0), 'cabeca': (-18, 0, 0)}
andadura(f, 1.6, 9.0, 1.12, 3.5, walking, sway=6, drop=0.03, tail=12, gallop=17, spring=0.06, high=0.17, lift=0.075, rush_duty=0.22, tails=4)
solto = Pose((0, -0.01, 0), base)


def espreita(t):
    a = onda(t, 1, 0.05)
    return Pose((0.012 * a, -0.155, 0), {**base, 'peito': (4, 5 * a, -6 * a), 'quadril': (-3, -5 * a, 5 * a), 'pescoco': (22, -5 * a, 0), 'cabeca': (-22, 0, 0), 'orelhaE': (-30, 0, 0), 'orelhaD': (-30, 0, 0), 'cauda1': (20, 4 * a, 0), 'cauda2': (6, 6 * a, 0), 'cauda3': (-4, 10 * a, 0), 'cauda4': (10 + 24 * onda(t, 3), 16 * onda(t, 2), 0), **f.pisca(0.25)})


f.clip('espreitar', 1.5, marcha(30, dict(TE=0.0, FE=0.24, TD=0.5, FD=0.74), 0.7, 1.0, 0.07, 40, espreita), True, 1.0)
low_ = Pose((0, -0.19, 0.06), dict(peito=(18, 0, 0), quadril=(-10, 0, 0), pescoco=(44, 0, 0), cabeca=(24, 0, 0), mandibula=(14, 0, 0), cauda1=(20, 0, 0)), dict(FE=(-0.03, 0, 0.1), FD=(0.03, 0, 0.02)))


def comer(t):
    b, s = onda(t, 4), onda(t)
    return com(low_, pescoco=(52 + 3 * b, 10 * s, 0), cabeca=(12 - 5 * b, 4 * s, 12 * s), mandibula=(13 + 12 * b, 0, 0), **rabo(t, 0.7), **f.pisca(0.35))


f.clip('comer', 2.4, f.deita([comer(i / 36) for i in range(36)]), True)
dog = esfinge(0.2, 0.13, -62)


def descansar(t):
    b, s = onda(t, 2), onda(t)
    yawn = max(0.0, 1 - abs(t - 0.62) / 0.12) ** 0.6 if abs(t - 0.62) < 0.12 else 0.0
    return Pose((0, -0.35 + 0.003 * b, 0), {**rabo(t, 0.8), 'peito': (-5 - b, 0, 0), 'pescoco': (-2 + b - 16 * yawn, 8 * s, 0), 'cabeca': (2 - 14 * yawn, 8 * s, 0), 'mandibula': (52 * yawn, 0, 0), 'cauda1': (38, 12, 0), 'cauda2': (12, 24, 0), 'cauda3': (-28, 26 + 8 * s, 0), 'cauda4': (-28 + 16 * max(0, onda(t, 3)), 20, 0), **piscada(f, t, (0.2, 0.62), 0.1, 0.45)}, **dog)


f.clip('descansar', 6.0, f.deita([descansar(i / 54) for i in range(54)]), True)
arma = Pose((0, -0.2, -0.14), dict(corpo=(4, 0, 0), peito=(6, 0, 0), quadril=(-10, 0, 0), pescoco=(8, 0, 0), cabeca=(-16, 0, 0), mandibula=(16, 0, 0), orelhaE=(-40, 0, 0), orelhaD=(-40, 0, 0), cauda1=(22, 0, 0), cauda4=(20, 0, 0)), dict(FE=(-0.02, 0, 0.06), FD=(0.02, 0, 0.06)))
salto = Pose((0, 0.16, 0.14), dict(corpo=(-22, 0, 0), peito=(-8, 0, 0), quadril=(12, 0, 0), pescoco=(8, 0, 0), cabeca=(4, 0, 0), mandibula=(50, 0, 0), orelhaE=(-50, 0, 0), orelhaD=(-50, 0, 0), cauda1=(20, 0, 0), cauda2=(20, 0, 0)), dict(FE=(-0.06, 0.52, 0.36), FD=(0.06, 0.46, 0.3), TE=(0, 0.05, -0.18), TD=(0, 0.04, -0.12)), pitch=dict(FE=-30, FD=-30, TE=66, TD=62))
crava = Pose((0, -0.03, 0.26), dict(corpo=(6, 0, 0), peito=(8, 0, 0), quadril=(-10, 0, 0), pescoco=(26, 8, 0), cabeca=(-4, 6, 16), mandibula=(3, 0, 0), orelhaE=(-50, 0, 0), orelhaD=(-50, 0, 0), cauda1=(30, 0, 0)), dict(FE=(-0.03, 0.05, 0.36), FD=(0.03, 0.02, 0.3), TE=(0, 0.1, 0.12), TD=(0, 0.06, 0.18)), pitch=dict(TE=30, TD=30))
f.clip('atacar', 1.05, keyed([(0, solto), (0.3, arma, quick), (0.38, arma), (0.54, salto, quick), (0.66, crava, heavy), (0.78, crava), (1.05, solto)], 1.05, 30), False)
ruge0 = Pose((0, -0.03, -0.05), dict(corpo=(-3, 0, 0), peito=(4, 0, 0), pescoco=(14, 0, 0), cabeca=(-10, 0, 0), mandibula=(12, 0, 0), orelhaE=(-40, 0, 0), orelhaD=(-40, 0, 0), cauda1=(16, 0, 0)))
ruge1 = Pose((0, -0.06, 0.05), dict(corpo=(4, 0, 0), peito=(-4, 0, 0), pescoco=(-4, 0, 0), cabeca=(-20, 0, 0), mandibula=(56, 0, 0), orelhaE=(-55, 0, 0), orelhaD=(-55, 0, 0), cauda1=(26, 0, 0), cauda4=(30, 0, 0), **f.pisca(0.5)), dict(FE=(-0.03, 0, 0.05), FD=(0.03, 0, 0.05)))
f.clip('avisar', 1.9, keyed([(0, solto), (0.35, ruge0), (0.55, ruge1, quick), (0.8, com(ruge1, cabeca=(-20, 9, 4))), (1.05, com(ruge1, cabeca=(-20, -9, -4))), (1.3, ruge1), (1.9, solto)], 1.9, 40))
cede = Pose((0, -0.22, 0), dict(corpo=(4, 0, -12), pescoco=(20, -10, 0), cabeca=(10, 0, -10), mandibula=(20, 0, 0), **f.pisca(0.5)), dict(FE=(-0.04, 0, 0.1), FD=(0.02, 0, -0.06)))
chao = dict(pescoco=(14, 6, 0), cabeca=(10, 0, 14), mandibula=(14, 0, 0), cauda1=(10, 0, 12), cauda2=(10, 0, 14), pernaFE=(-24, 0, 6), canelaFE=(-20, 0, 0), pataFE=(36, 0, 0), pernaFD=(-4, 0, 8), canelaFD=(-30, 0, 0), pataFD=(40, 0, 0), pernaTE=(14, 0, 4), canelaTE=(18, 0, 0), pernaTD=(-8, 0, 8), canelaTD=(26, 0, 0), **f.pisca(0.9))
caido = f.chao(deitado(f, 1, 0.15, chao), 0.012)
f.clip('morrer', 1.5, keyed([(0, solto), (0.3, cede, quick), (0.7, caido, heavy), (0.84, f.chao(deitado(f, 1, 0.17, chao, (0, 0, -6)))), (1.0, caido), (1.5, caido)], 1.5, 34))

if __name__ == '__main__': f.fim((0, 0.685, 0.58), 0.25)
