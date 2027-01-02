from FAUNA_kit import *

f = Bicho('macaco', 768)
f.quadrupede((0, 0.285, 0), (0, 0.285, -0.06), (0, 0.29, 0.05), (0, 0.33, 0.12), (0, 0.375, 0.155), (0, 0.358, 0.175), (0.058, 0.39, 0.15), [(0, 0.3, -0.13), (0, 0.325, -0.22), (0, 0.39, -0.285), (0, 0.47, -0.285), (0, 0.515, -0.235)],
    ((0.05, 0.285, 0.08), (0.066, 0.17, 0.045), (0.066, 0.045, 0.085), (0.066, 0, 0.1)), ((0.045, 0.265, -0.09), (0.076, 0.165, -0.015), (0.07, 0.045, -0.1), (0.07, 0, -0.07)))
inside_, target = vec(0, 0.265, -0.01), vec(0.004, 0.27, 0.236)
f.bone('fruta', (inside_ + target) / 2, 'peito')
f.bone('mao', (0.066, 0.02, 0.12), 'pataFD')
coat, dark, sand, skin = (112, 72, 42), (44, 29, 22), (214, 170, 112), (222, 176, 142)
head = (0, 0.385, 0.185)
zoom = [(head, 1.2, 0.11)]


def make(f):
    m = f.massa(0.0042, 0.016)
    m.ball((0, 0.28, 0.05), (0.066, 0.072, 0.085), 'peito', 0.03)
    m.ball((0, 0.27, -0.02), (0.06, 0.064, 0.085), 'corpo', 0.04)
    m.ball((0, 0.275, -0.085), (0.061, 0.062, 0.065), 'quadril', 0.04)
    m.cone((0, 0.305, 0.085), (0, 0.365, 0.145), 0.05, 0.042, 'pescoco', 0.03)
    m.cone((0.045, 0.285, 0.075), (0.066, 0.17, 0.045), 0.035, 0.021, 'pernaFD', 0.025, True)
    m.cone((0.066, 0.17, 0.045), (0.066, 0.055, 0.08), 0.021, 0.0135, 'canelaFD', 0.012, True)
    m.cone((0.042, 0.265, -0.085), (0.076, 0.168, -0.02), 0.046, 0.026, 'pernaTD', 0.025, True)
    m.cone((0.076, 0.165, -0.018), (0.07, 0.05, -0.095), 0.023, 0.0135, 'canelaTD', 0.012, True)
    for leg, x, z, long in (('pataFD', 0.066, 0.085, 1.0), ('pataTD', 0.07, -0.1, 1.3)):
        m.cone((x, 0.045, z), (x, 0.017, z + 0.012), 0.0135, 0.0145, leg, 0.008, True)
        m.cone((x, 0.016, z + 0.008), (x, 0.012, z + 0.032 * long), 0.0155, 0.0135, leg, 0.008, True)
        for k in range(4):
            u = k - 1.5
            m.cone((x + u * 0.0068, 0.012, z + 0.032 * long), (x + u * 0.0098, 0.0075, z + 0.066 * long - abs(u) * 0.004), 0.0068, 0.0054, leg, 0.003, True)
        m.cone((x - 0.008, 0.013, z + 0.012), (x - 0.027, 0.008, z + 0.034), 0.0078, 0.006, leg, 0.004, True)
    m.chain([(0, 0.295, -0.12), (0, 0.325, -0.22), (0, 0.39, -0.285), (0, 0.47, -0.285), (0, 0.515, -0.235), (0, 0.495, -0.175), (0, 0.45, -0.17)], [0.026, 0.02, 0.0185, 0.0175, 0.0165, 0.015, 0.011], ['cauda1', 'cauda2', 'cauda3', 'cauda4', 'cauda5', 'cauda5'], 0.02)
    c = 'cabeca'
    m.ball((0, 0.392, 0.16), (0.054, 0.05, 0.058), c, 0.02)
    m.ball((0.027, 0.372, 0.187), (0.03, 0.03, 0.028), c, 0.02, None, True)
    m.ball((0, 0.369, 0.21), (0.0275, 0.0215, 0.024), c, 0.016)
    m.ball((0, 0.381, 0.222), (0.011, 0.0085, 0.01), c, 0.008)
    m.cone((0, 0.408, 0.205), (0.033, 0.404, 0.196), 0.0105, 0.01, c, 0.012, True)
    m.ball((0.0195, 0.392, 0.217), (0.0145, 0.0125, 0.0125), c, 0.006, None, True, True)
    m.box((0, 0.3478, 0.225), (0.04, 0.0065, 0.032), c, 0.004, euler(4), 0.004, cut=True)
    m.cone((0.05, 0.387, 0.15), (0.063, 0.392, 0.145), 0.016, 0.015, 'orelhaD', 0.008, True)
    m.ball((0.07, 0.393, 0.153), (0.008, 0.0105, 0.009), 'orelhaD', 0.004, None, True, True)
    m.cone((0, 0.428, 0.17), (0, 0.446, 0.146), 0.026, 0.012, c, 0.02)
    m.cone((0.026, 0.424, 0.16), (0.034, 0.437, 0.142), 0.017, 0.007, c, 0.016, True)
    body = f.malha(m, 5200, zoom)

    def tone(p, n):
        x, y, z = p.T
        ax = np.abs(x)
        hair = fios(p, 420, 3, 0.2)
        out = tinge(flat(p, coat), dark, ramp(0.27, 0.34, y) * ramp(0.04, 0.0, ax) * 0.45)
        out = tinge(out, sand, np.clip(ramp(0.05, 0.1, z) * ramp(0.24, 0.27, y) * ramp(0.02, 0.05, ax) * ramp(0.35, 0.32, y) + ramp(-0.35, -0.85, n[:, 1]) * (y > 0.19) * ramp(-0.12, -0.04, z), 0, 1) * 0.85)
        out = tinge(out, dark, np.clip(ramp(0.18, 0.11, y) + ramp(-0.15, -0.24, z) * ramp(0.28, 0.32, y), 0, 1) * 0.92)
        skull = np.linalg.norm(p - vec(0, 0.385, 0.165), axis=1)
        skull = ramp(0.094, 0.07, skull)
        cap = ramp(-0.006, 0.006, np.maximum(y - 0.412 - 0.35 * np.maximum(0, 0.02 - ax), (0.166 - z) * 0.7 - 0.0 + (y - 0.395) * 0.5)) * skull
        face = ramp(0.168, 0.182, z + 0.06 * (y - 0.38)) * skull
        ruff = skull * ramp(0.148, 0.16, z) * ramp(0.34, 0.35, y)
        out = tinge(out, (226, 188, 134), ruff * 0.9)
        mask = np.maximum(ramp(0.021, 0.013, np.hypot(ax - 0.0195, (y - 0.391) * 1.15)), ramp(0.034, 0.026, np.hypot(ax, (y - 0.369) * 1.25))) * (z > 0.182)
        out = np.where((mask > 0)[:, None], tinge(out, skin, mask), out)
        out = tinge(out, (120, 72, 58), mask * ramp(0.373, 0.36, y) * 0.55)
        burns = ramp(0.0075, 0.004, np.abs(ax - 0.046 + (0.38 - y) * 0.3)) * (y < 0.41) * (y > 0.335) * skull * ramp(0.15, 0.165, z)
        out = tinge(out, dark, np.maximum(cap, burns))
        out = tinge(out, (36, 22, 18), ramp(0.0125, 0.0105, np.hypot(ax - 0.0195, (y - 0.3915) * 1.1)) * (z > 0.19))
        out = tinge(out, (40, 20, 18), ramp(0.0032, 0.002, np.hypot(ax - 0.0052, (y - 0.3785) * 0.8)) * (z > 0.215))
        out = tinge(out, (96, 46, 42), line(y - 0.3555, 0.0016) * (z > 0.205) * (ax < 0.03))
        ear = ramp(0.05, 0.057, ax) * ramp(0.358, 0.37, y) * ramp(0.425, 0.415, y) * ramp(0.178, 0.166, z)
        out = tinge(out, (176, 122, 98), ear * 0.9)
        hand = ramp(0.03, 0.02, y)
        out = tinge(out, (58, 40, 34), hand)
        out = tinge(out, (26, 18, 16), line(np.sin((ax - np.where(z > 0, 0.066, 0.07)) * 460), 0.22) * (y < 0.02) * 0.6)
        out = tinge(out, (120, 86, 74), ramp(-0.6, -0.9, n[:, 1]) * (y < 0.01) * 0.8)
        fuzzy = 1 - 0.8 * np.clip(mask + hand + ear, 0, 1)
        return out * (1 + (hair - 0.5) * 0.75 * fuzzy)[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    j = f.massa(0.003, 0.02)
    j.cone((0.02, 0.3515, 0.178), (0.011, 0.3515, 0.214), 0.011, 0.0095, 'mandibula', 0.01, True)
    j.ball((0, 0.3505, 0.2135), (0.0172, 0.0088, 0.0115), 'mandibula', 0.008)
    j.ball((0, 0.346, 0.196), (0.021, 0.0085, 0.024), 'mandibula', 0.01)
    f.layer(f.malha(j, 260), lambda p, n: tinge(tinge(flat(p, (176, 124, 98)), (150, 62, 62), ramp(0.6, 0.85, n[:, 1])), sand, ramp(0.2, 0.185, p[:, 2]) * 0.7), 2)
    teeth = Pile()
    for s in (-1, 1):
        teeth.spike((s * 0.0115, 0.3575, 0.218), (s * 0.012, 0.349, 0.219), 0.0026, 'White', 'cabeca', 5, steps=1)
        teeth.block((s * 0.004, 0.357, 0.2235), (0.0072, 0.005, 0.003), 'White', 'cabeca', 0.001)
        teeth.block((s * 0.0037, 0.3525, 0.2205), (0.0068, 0.005, 0.003), 'White', 'mandibula', 0.001)
    f.layer(teeth, lambda p, n: flat(p, (246, 238, 214)), 2, 0.2)
    f.olho((0.0195, 0.3915, 0.2105), 0.0108, (0.16, 0.02, 1), ((156, 88, 34), (70, 36, 16)), 0.46, (236, 224, 206), (150, 104, 80), open_=138, share=0.84, shine=0.24)
    fruit = Pile()
    line_ = [inside_ + vec(x, 0.016 * (x / 0.05) ** 2 - 0.006, 0) for x in np.linspace(-0.05, 0.05, 8)]
    fruit.tube(line_, [0.004, 0.0085, 0.0122, 0.0135, 0.0135, 0.0122, 0.0085, 0.004], 'White', 'fruta', 7)
    f.layer(fruit, lambda p, n: tinge(flat(p, (250, 206, 48)) * (0.9 + 0.2 * grain(p, 300, 3))[:, None], (84, 62, 24), ramp(0.041, 0.047, np.abs(p[:, 0]))), 1.5, 0.0)


f.esculpe(make)
base = dict(pescoco=(-4, 0, 0), cabeca=(4, 0, 0))


def cauda(t, k=1.0, lift=0):
    return dict(cauda1=(lift, 8 * k * onda(t), 0), cauda2=(0, 10 * k * onda(t, 1, -0.1), 0), cauda3=(5 * k * onda(t, 2, -0.1), 10 * k * onda(t, 1, -0.2), 0), cauda4=(8 * k * onda(t, 2, -0.2), 0, 0), cauda5=(14 * k * onda(t, 2, -0.3), 0, 0))


def espia(t, spots):
    yaw = 0.0
    for start, value in spots: yaw += (value - yaw) * ease(min(1.0, max(0.0, (t - start) / 0.035)))
    return yaw


def parado(t):
    b = onda(t, 3)
    yaw = espia(t, ((0.08, 45), (0.3, -40), (0.45, -15), (0.6, 30), (0.86, 0)))
    return Pose((0, -0.004 + 0.002 * b, 0), {**base, **cauda(t), **piscada(f, t, (0.1, 0.32, 0.62, 0.66), 0.02), 'peito': (-b, yaw * 0.15, 0), 'pescoco': (-6, yaw * 0.35, 0), 'cabeca': (4 + 5 * onda(t, 2, 0.2), yaw * 0.5, yaw * 0.25)})


f.clip('parado', 4.5, [parado(i / 60) for i in range(60)], True)
andadura(f, 1.4, 6.5, 0.48, 1.5, {**base, 'pescoco': (4, 0, 0), 'cabeca': (-4, 0, 0), 'cauda1': (6, 0, 0)}, sway=6, drop=0.016, bob=0.009, tail=10, gallop=22, spring=0.05, high=0.08, lift=0.045, rush_duty=0.24, rush=dict(TE=0.0, TD=0.06, FE=0.48, FD=0.55), tails=5, fold=40, perk=14)


def sentado(t, hold, back=-62):
    bite = [vec(0.006, 0, 0), vec(0, 0, 0)]
    pose = Pose((0, -0.155, -0.02), dict(corpo=(back, 0, 0), quadril=(-6, 0, 0), peito=(10, 0, 0), pescoco=(28, 0, 0), cabeca=(26, 0, 0), cauda1=(26, 20, 0), cauda2=(20, 24, 0), cauda3=(-10, 20, 0)), dict(TE=(-0.035, 0, 0.125), TD=(0.035, 0, 0.125)))
    if not hold: pose.feet.update(FE=(0.0, 0.055, 0.0), FD=(0.0, 0.055, 0.0))
    return pose


def fruta_em(pose, turn=180.0):
    pose = com(pose, fruta=(turn, 0, 0))
    frames, _ = f.frames(pose)
    spin, base_ = frames['fruta']
    spot = base_ + spin @ (inside_ - f.bones['fruta'][0])
    for name, s in (('FE', -1), ('FD', 1)):
        pose.feet[name] = spot + vec(s * 0.03, -0.006, -0.006) - vec(s * 0.066, 0.0, 0.125)
        pose.pitch[name] = -62
    return pose


def comer(t):
    b = onda(t, 8)
    look = espia(t, ((0.15, 10), (0.4, 0), (0.62, -10), (0.85, 0)))
    pose = sentado(t, True)
    pose = com(pose, peito=(10 - b * 0.6, 0, 0), pescoco=(25 + 3 * onda(t, 4), look * 0.4, 0), cabeca=(24 + 4 * onda(t, 4), look * 0.6, look * 0.3), mandibula=(8 + 9 * b, 5 * onda(t, 8, 0.25), 0), cauda4=(10 * onda(t, 2), 0, 0), cauda5=(16 * onda(t, 2, -0.1), 0, 0), **piscada(f, t, (0.17, 0.64), 0.025))
    return fruta_em(pose, 180 - 5 * onda(t, 4))


def senta(t):
    b = onda(t, 2)
    look = espia(t, ((0.1, 42), (0.35, -42), (0.72, 0)))
    scratch = onda(t, 14) * (0.42 < t < 0.7)
    pose = sentado(t, False)
    pose = com(pose, peito=(10 - b, 0, 0), pescoco=(28, look * 0.4, 0), cabeca=(24, look * 0.6, look * 0.2 + 2 * scratch), cauda4=(12 * onda(t, 2), 0, 0), cauda5=(18 * onda(t, 2, -0.1), 0, 0), **piscada(f, t, (0.12, 0.37, 0.74), 0.025))
    k = ease(min(1, max(0, (t - 0.38) / 0.05))) - ease(min(1, max(0, (t - 0.7) / 0.05)))
    frames, _ = f.frames(pose)
    spin, base_ = frames['cabeca']
    spot = base_ + spin @ (vec(0.062, 0.43, 0.165) - f.bones['cabeca'][0]) + vec(0.01, 0.012 * scratch, 0.006 * scratch)
    pose.feet['FD'] = vec(*pose.feet['FD']) * (1 - k) + (spot - vec(0.066, 0, 0.13)) * k
    pose.pitch['FD'] = -70 * k
    return pose


f.clip('comer', 3.0, f.deita([comer(i / 64) for i in range(64)]), True)
f.clip('senta', 5.0, f.deita([senta(i / 84) for i in range(84)]), True)


def descansar(t):
    b = onda(t, 2)
    pose = sentado(t, False, -46)
    pose.move = vec(0, -0.16, -0.01)
    return com(pose, peito=(18 - b, 0, 0), pescoco=(40 + b, 0, 0), cabeca=(38 + 2 * b, 8, 14), **cauda(t, 0.3, 24), **f.pisca(0.95))


f.clip('descansar', 5.0, f.deita([descansar(i / 40) for i in range(40)]), True)
solto = Pose((0, -0.004, 0), base)
baixo = Pose((0, -0.085, -0.03), dict(corpo=(-8, 0, 0), quadril=(-8, 0, 0), pescoco=(-10, 0, 0), cabeca=(6, 0, 0), cauda1=(14, 0, 0)), dict(FE=(0, 0, 0.02), FD=(0, 0, 0.02)))
voa = Pose((0, 0.1, 0.06), dict(corpo=(-26, 0, 0), peito=(-10, 0, 0), quadril=(18, 0, 0), pescoco=(8, 0, 0), cabeca=(8, 0, 0), mandibula=(14, 0, 0), cauda1=(-10, 0, 0), cauda3=(-20, 0, 0)), dict(FE=(-0.03, 0.27, 0.16), FD=(0.03, 0.29, 0.18), TE=(0, 0.1, -0.15), TD=(0, 0.08, -0.12)), pitch=dict(FE=-60, FD=-60, TE=60, TD=60))
agarra = Pose((0, 0.03, 0.08), dict(corpo=(-14, 0, 0), quadril=(-22, 0, 0), pescoco=(4, 0, 0), cabeca=(6, 0, 0), cauda1=(18, 0, 0)), dict(FE=(0, 0.13, 0.14), FD=(0, 0.14, 0.15), TE=(-0.01, 0.07, 0.14), TD=(0.01, 0.06, 0.14)), pitch=dict(FE=-30, FD=-30, TE=-20, TD=-20))
f.clip('pula', 0.9, keyed([(0, solto), (0.2, baixo, quick), (0.26, baixo), (0.42, voa, quick), (0.58, voa), (0.72, agarra), (0.9, solto)], 0.9, 28))


def avisar(t):
    k = onda(t, 5)
    return Pose((0, -0.03 + 0.03 * abs(k), 0), dict(corpo=(-16, 0, 3 * k), peito=(-6, 0, 0), quadril=(8, 0, 0), pescoco=(4, 0, 0), cabeca=(10 + 5 * k, 0, 8 * onda(t, 5, 0.25)), mandibula=(30 + 8 * k, 0, 0), cauda1=(20, 12 * k, 0), cauda5=(20 * k, 0, 0)), dict(FE=(-0.01, 0.045 * max(0, k), 0.02), FD=(0.01, 0.045 * max(0, -k), 0.02)))


f.clip('avisar', 1.2, [avisar(i / 40) for i in range(40)], True)
cede = Pose((0, -0.1, 0), dict(corpo=(6, 0, -12), pescoco=(20, 0, 0), cabeca=(12, 0, -10), mandibula=(14, 0, 0), **f.pisca(0.6)), dict(FE=(-0.02, 0, 0.05), FD=(0.02, 0, -0.03)))
chao = dict(pescoco=(8, 4, 0), cabeca=(4, 0, 12), mandibula=(12, 0, 0), cauda1=(-10, 0, 10), cauda2=(-20, 0, 0), pernaFE=(-30, 0, 6), canelaFE=(-14, 0, 0), pernaFD=(-60, 0, 8), canelaFD=(-10, 0, 0), pernaTE=(14, 0, 4), pernaTD=(-10, 0, 8), canelaTD=(20, 0, 0), **f.pisca(1))
caido = f.chao(deitado(f, 1, 0.07, chao), 0.006)
f.clip('morrer', 1.2, keyed([(0, solto), (0.24, cede, quick), (0.55, caido, heavy), (0.66, f.chao(deitado(f, 1, 0.07, chao, (0, 0, -8)))), (0.8, caido), (1.2, caido)], 1.2, 30))

if __name__ == '__main__': f.fim(head, 0.14)
