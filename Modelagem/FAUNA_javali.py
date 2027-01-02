from FAUNA_kit import *

f = Bicho('javali')
f.quadrupede((0, 0.5, 0), (0, 0.5, -0.18), (0, 0.52, 0.14), (0, 0.55, 0.32), (0, 0.54, 0.46), (0, 0.455, 0.5), (0.075, 0.655, 0.46), [(0, 0.53, -0.47), (0, 0.45, -0.525)],
    ((0.09, 0.43, 0.24), (0.11, 0.27, 0.19), (0.11, 0.085, 0.235), (0.11, 0, 0.25)), ((0.085, 0.44, -0.32), (0.115, 0.3, -0.24), (0.11, 0.155, -0.4), (0.11, 0, -0.355)))
coat, night, rust, gray = (74, 54, 42), (34, 26, 24), (126, 84, 54), (142, 118, 98)
head = (0, 0.53, 0.58)
zoom = [(head, 1.0, 0.24)]


def make(f):
    m = f.massa(0.0075, 0.03)
    m.ball((0, 0.52, 0.16), (0.155, 0.21, 0.24), 'peito', 0.07)
    m.ball((0, 0.63, 0.14), (0.08, 0.1, 0.17), 'peito', 0.07)
    m.ball((0, 0.48, -0.08), (0.14, 0.165, 0.27), 'corpo', 0.08)
    m.ball((0, 0.485, -0.3), (0.13, 0.155, 0.19), 'quadril', 0.07)
    m.cone((0, 0.55, 0.26), (0, 0.55, 0.45), 0.165, 0.115, 'pescoco', 0.08)
    m.cone((0.085, 0.43, 0.24), (0.11, 0.28, 0.2), 0.085, 0.05, 'pernaFD', 0.05, True)
    m.cone((0.11, 0.27, 0.19), (0.11, 0.1, 0.228), 0.044, 0.027, 'canelaFD', 0.025, True)
    m.cone((0.085, 0.44, -0.32), (0.115, 0.31, -0.255), 0.105, 0.06, 'pernaTD', 0.05, True)
    m.cone((0.115, 0.3, -0.24), (0.11, 0.165, -0.39), 0.05, 0.029, 'canelaTD', 0.025, True)
    m.cone((0.11, 0.155, -0.4), (0.11, 0.06, -0.365), 0.029, 0.025, 'pataTD', 0.015, True)
    for leg, z in (('pataFD', 0.235), ('pataTD', -0.37)):
        m.cone((0.11, 0.085, z), (0.11, 0.05, z + 0.008), 0.027, 0.028, leg, 0.015, True)
        for u in (-1, 1): m.cone((0.11 + u * 0.013, 0.045, z + 0.01), (0.11 + u * 0.017, 0.014, z + 0.035), 0.0195, 0.0165, leg, 0.005, True)
        m.cone((0.125, 0.075, z - 0.022), (0.128, 0.055, z - 0.036), 0.011, 0.006, leg, 0.006, True)
    m.chain([(0, 0.53, -0.45), (0, 0.45, -0.525), (0, 0.33, -0.535)], [0.026, 0.014, 0.009], ['cauda1', 'cauda2'], 0.03)
    m.ball((0, 0.305, -0.535), (0.018, 0.045, 0.018), 'cauda2', 0.02)
    c = 'cabeca'
    m.ball((0, 0.555, 0.48), (0.1, 0.115, 0.12), c, 0.06)
    m.cone((0, 0.545, 0.53), (0, 0.497, 0.76), 0.082, 0.045, c, 0.05)
    m.ball((0.058, 0.49, 0.53), (0.045, 0.055, 0.075), c, 0.04, None, True)
    m.cone((0, 0.499, 0.765), (0, 0.5, 0.785), 0.046, 0.0465, c, 0.008)
    m.box((0, 0.5, 0.85), (0.1, 0.1, 0.05), c, 0.006, euler(-6), 0.004, cut=True)
    m.ball((0.0175, 0.501, 0.803), (0.0095, 0.0135, 0.014), c, 0.006, None, True, True)
    m.ball((0.03, 0.47, 0.71), (0.026, 0.02, 0.045), c, 0.02, None, True)
    m.ball((0.073, 0.582, 0.585), (0.016, 0.0165, 0.018), c, 0.01, None, True, True)
    m.cone((0.045, 0.606, 0.59), (0.075, 0.6, 0.56), 0.02, 0.018, c, 0.02, True)
    m.box((0, 0.44, 0.71), (0.08, 0.018, 0.11), c, 0.01, euler(8), 0.01, cut=True)
    m.cone((0.066, 0.645, 0.465), (0.108, 0.735, 0.44), 0.036, 0.011, 'orelhaD', 0.02, True)
    m.cone((0.082, 0.668, 0.492), (0.109, 0.725, 0.466), 0.019, 0.006, 'orelhaD', 0.008, True, True)
    body = f.malha(m, 4300, zoom)

    def tone(p, n):
        x, y, z = p.T
        ax = np.abs(x)
        hair = 0.55 * fios(p, 150, 3, 0.36) + 0.45 * fios(p, 330, 5, 0.36)
        out = tinge(flat(p, coat), rust, ramp(0.5, 0.36, y) * ramp(0.25, 0.3, y) * 0.55 + ramp(0.5, 0.75, grain(p * (1, 1, 0.5), 9, 7)) * 0.35)
        out = tinge(out, night, np.clip(ramp(0.3, 0.17, y) + ramp(0.62, 0.72, y) * 0.9, 0, 1))
        out = tinge(out, gray, ramp(0.35, 0.95, hair) * 0.42)
        cheek = ramp(0.06, 0.02, np.hypot(z - 0.58, (y - 0.5) * 1.3) - 0.02) * (ax > 0.04)
        out = tinge(out, (176, 146, 116), cheek * 0.45)
        out = tinge(out, night, ramp(0.62, 0.74, z) * 0.55)
        snout = ramp(0.768, 0.779, z)
        out = tinge(out, (134, 86, 82), snout)
        out = tinge(out, (40, 22, 22), ramp(0.0135, 0.0095, np.hypot((ax - 0.0175) * 1.25, y - 0.501)) * (z > 0.785))
        out = tinge(out, (84, 48, 48), line(y - 0.527, 0.0022) * line(x, 0.03) * (z > 0.785) * 0.7)
        out = tinge(out, (20, 14, 14), ramp(0.024, 0.0185, np.linalg.norm(np.stack([(ax - 0.07) * 0.6, y - 0.582, z - 0.588], axis=1), axis=1)))
        out = tinge(out, (30, 18, 18), ramp(0.468, 0.46, y + (z - 0.7) * 0.12) * (z > 0.62) * (y > 0.43) * (ax < 0.07) * 0.9)
        ear = (y > 0.66) * ramp(0.1, 0.5, n[:, 2]) * (ax > 0.06)
        out = tinge(out, (128, 90, 78), ear * 0.7)
        hoof = ramp(0.045, 0.036, y)
        out = tinge(out, (24, 20, 20), hoof)
        plain_ = np.clip(hoof + snout, 0, 1)
        return out * (1 + (hair - 0.5) * 0.9 * (1 - plain_))[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    j = f.massa(0.006, 0.03)
    j.cone((0.046, 0.462, 0.52), (0.018, 0.452, 0.725), 0.036, 0.022, 'mandibula', 0.03, True)
    j.ball((0, 0.45, 0.735), (0.03, 0.02, 0.028), 'mandibula', 0.02)
    j.ball((0, 0.446, 0.63), (0.042, 0.024, 0.1), 'mandibula', 0.02)

    def chin(p, n):
        out = flat(p, (66, 48, 40)) * (0.7 + 0.6 * fios(p, 200, 3))[:, None]
        return tinge(out, (150, 74, 72), ramp(0.6, 0.85, n[:, 1]) * (np.abs(p[:, 0]) < 0.03) * (p[:, 2] > 0.6))
    f.layer(f.malha(j, 380), chin, 1.4)
    tusk = Pile()
    for s in (-1, 1):
        tusk.tube([(s * 0.032, 0.455, 0.7), (s * 0.058, 0.47, 0.712), (s * 0.075, 0.505, 0.715), (s * 0.077, 0.545, 0.7), (s * 0.07, 0.572, 0.682)], [0.013, 0.0135, 0.0115, 0.0075, 0.0015], 'White', 'mandibula', 7)
        tusk.tube([(s * 0.038, 0.478, 0.672), (s * 0.056, 0.478, 0.676), (s * 0.066, 0.498, 0.674), (s * 0.067, 0.516, 0.666)], [0.011, 0.0105, 0.0075, 0.0015], 'White', 'cabeca', 6)
    f.layer(tusk, lambda p, n: tinge(flat(p, (242, 230, 196)), (150, 112, 66), ramp(0.49, 0.465, p[:, 1]) * 0.8), 1.6, 0.4)
    crest = Pile()
    random = np.random.default_rng(5)
    for i, z in enumerate(np.linspace(0.52, -0.34, 34)):
        x = (i % 3 - 1) * 0.02
        bone = 'cabeca' if z > 0.46 else 'pescoco' if z > 0.28 else 'peito' if z > 0.02 else 'corpo' if z > -0.18 else 'quadril'
        spot, n = onto(m, (x, 0.5, z), (0, 1, 0), -0.014, 0.4)
        tall = 0.1 * (0.45 + 0.75 * math.exp(-((z - 0.2) / 0.22) ** 2)) * random.uniform(0.85, 1.15) * (0.55 if z > 0.38 else 1.0)
        ponta(crest, spot, spot + vec(x * 0.9, tall, -tall * 0.8), 0.029, bone, 4, 0.45)
    f.layer(crest, lambda p, n: tinge(flat(p, (36, 27, 25)), (110, 84, 64), grain(p * (1, 0.2, 0.3), 190, 3) * 0.55), 1.0, 0.4)
    f.olho((0.0705, 0.582, 0.586), 0.0148, (1, 0.05, 0.75), ((150, 74, 30), (70, 30, 14)), 0.46, (34, 20, 18), (50, 36, 30), open_=106, share=0.9, shine=0.22, brava=0.35)


f.esculpe(make)
base = dict(pescoco=(6, 0, 0), cabeca=(4, 0, 0))


def orelhas(t, k=1):
    return dict(orelhaE=(0, 16 * k * max(0, onda(t, 4)), 0), orelhaD=(0, -16 * k * max(0, onda(t, 3, 0.3)), 0))


def parado(t):
    b, s, sniff = onda(t, 2), onda(t), onda(t, 18) * (0.3 < t < 0.6)
    return Pose((0.006 * s, -0.004 + 0.003 * b, 0), {**base, **orelhas(t), **piscada(f, t, (0.25, 0.7), 0.03), 'peito': (-0.8 * b, 0, 0), 'pescoco': (6 + b, 9 * s, 0), 'cabeca': (4 + 0.9 * sniff, 7 * onda(t, 1, 0.1), 3 * s), 'cauda1': (6, 24 * onda(t, 5), 0), 'cauda2': (0, 30 * onda(t, 5, -0.1), 0)})


f.clip('parado', 4.0, [parado(i / 60) for i in range(60)], True)
andadura(f, 1.2, 7.0, 0.66, 1.95, {**base, 'pescoco': (12, 0, 0), 'cabeca': (2, 0, 0)}, sway=3.5, drop=0.01, bob=0.009, tail=16, gallop=13, spring=0.05, high=0.11, lift=0.06, rush_duty=0.28, tails=2, fold=50, perk=50)


def comer(t):
    root_, s = onda(t, 5), onda(t)
    return Pose((0, -0.07, 0.02), {**orelhas(t), 'corpo': (7, 0, 0), 'peito': (8, 0, 0), 'pescoco': (26 + 3 * root_, 13 * s, 0), 'cabeca': (10 - 8 * root_, 8 * s, 4 * onda(t, 5, 0.25)), 'mandibula': (5 + 5 * onda(t, 10), 0, 0), 'cauda1': (8, 24 * onda(t, 4), 0), **piscada(f, t, (0.5,), 0.04, 0.2)}, dict(FE=(-0.02, 0, 0.05), FD=(0.02, 0, 0)))


f.clip('comer', 2.6, f.deita([comer(i / 52) for i in range(52)]), True)


def descansar(t):
    b = onda(t, 2)
    return Pose((0, -0.27 + 0.004 * b, 0), {**orelhas(t, 0.8), **f.pisca(0.92), 'peito': (-b, 0, 0), 'pescoco': (16 + b, 3, 0), 'cabeca': (6 + b, 0, 5), 'cauda1': (20, 14 * max(0, onda(t, 3)), 0)}, **esfinge(0.16, 0.12, -56, 0.015))


f.clip('descansar', 5.0, f.deita([descansar(i / 44) for i in range(44)]), True)
solto = Pose((0, -0.004, 0), base)
mira = dict(pescoco=(24, 0, 0), cabeca=(14, 0, 0), orelhaE=(-35, 0, 0), orelhaD=(-35, 0, 0))


def avisar(t):
    k = (t * 2) % 1
    lift = math.sin(math.pi * min(1, k / 0.42)) if k < 0.42 else 0
    drag = ease(min(1, max(0, (k - 0.42) / 0.4))) * (1 - ease(max(0, (k - 0.84) / 0.16)))
    side = 'FE' if t < 0.5 else 'FD'
    return Pose((0, -0.045, -0.03), {**mira, 'corpo': (5, 0, 0), 'pescoco': (24 + 3 * onda(t, 4), 0, 0), 'cabeca': (14, 0, 6 * onda(t, 2)), 'mandibula': (7 + 5 * onda(t, 4), 0, 0), 'cauda1': (55, 10 * onda(t, 6), 0), **f.pisca(0.2)}, {side: (0, 0.1 * lift, 0.07 * lift - 0.13 * drag)}, pitch={side: 45 * lift})


f.clip('avisar', 1.6, [avisar(i / 48) for i in range(48)], True)
recua = Pose((0, -0.07, -0.13), {**mira, 'corpo': (4, 0, 0), 'pescoco': (30, 0, 0), 'cabeca': (20, 0, 0), 'cauda1': (55, 0, 0), **f.pisca(0.2)})
entra = Pose((0, -0.02, 0.24), {**mira, 'corpo': (7, 0, 0), 'pescoco': (34, 0, 0), 'cabeca': (22, 0, 0), 'cauda1': (60, 0, 0)}, dict(FE=(0, 0, 0.3), FD=(0, 0.04, 0.24), TE=(0, 0.03, -0.06), TD=(0, 0, 0)), pitch=dict(TE=40, TD=30))
ergue = Pose((0, 0.02, 0.3), {**mira, 'corpo': (-9, 0, 0), 'peito': (-8, 6, 0), 'pescoco': (-22, 10, 0), 'cabeca': (-24, 8, 16), 'mandibula': (14, 0, 0), 'cauda1': (60, 0, 0)}, dict(FE=(0, 0.07, 0.34), FD=(0, 0.09, 0.3), TE=(0, 0, 0.2), TD=(0, 0, 0.16)))
f.clip('atacar', 1.0, keyed([(0, solto), (0.26, recua, quick), (0.34, recua), (0.48, entra, heavy), (0.6, ergue, quick), (0.7, ergue), (1.0, solto)], 1.0, 32))
cede = Pose((0, -0.17, 0), dict(corpo=(7, 0, -12), pescoco=(16, 0, 0), cabeca=(8, 0, -10), mandibula=(12, 0, 0), **f.pisca(0.5)), dict(FE=(-0.04, 0, -0.08), FD=(0.02, 0, -0.12)))
chao = dict(pescoco=(6, 4, 0), cabeca=(4, 0, 8), mandibula=(14, 0, 0), pernaFE=(-16, 0, 6), canelaFE=(-16, 0, 0), pernaFD=(-2, 0, 8), canelaFD=(-24, 0, 0), pernaTE=(12, 0, 4), canelaTE=(12, 0, 0), pernaTD=(-6, 0, 8), canelaTD=(20, 0, 0), cauda1=(10, 20, 0), **f.pisca(1))
caido = f.chao(deitado(f, 1, 0.14, chao), 0.012)
f.clip('morrer', 1.4, keyed([(0, solto), (0.3, cede, quick), (0.68, caido, heavy), (0.8, f.chao(deitado(f, 1, 0.15, chao, (0, 0, -6)))), (0.96, caido), (1.4, caido)], 1.4, 32))

if __name__ == '__main__': f.fim(head, 0.32)
