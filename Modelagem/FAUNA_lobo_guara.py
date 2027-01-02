from FAUNA_kit import *

f = Bicho('lobo_guara')
f.quadrupede((0, 0.72, 0), (0, 0.72, -0.14), (0, 0.72, 0.12), (0, 0.79, 0.24), (0, 0.93, 0.35), (0, 0.895, 0.385), (0.05, 1.0, 0.335), [(0, 0.74, -0.35), (0, 0.66, -0.45), (0, 0.55, -0.52)],
    ((0.06, 0.66, 0.2), (0.075, 0.45, 0.15), (0.075, 0.1, 0.2), (0.075, 0, 0.215)), ((0.06, 0.68, -0.24), (0.08, 0.46, -0.16), (0.075, 0.24, -0.33), (0.075, 0, -0.27)))
red, deep, ink, milk = (206, 108, 46), (150, 70, 34), (30, 23, 24), (246, 232, 208)
head = (0, 0.93, 0.44)
zoom = [(head, 1.2, 0.2)]


def make(f):
    m = f.massa(0.0066, 0.026)
    m.ball((0, 0.7, 0.13), (0.09, 0.135, 0.16), 'peito', 0.05)
    m.ball((0, 0.715, -0.05), (0.077, 0.1, 0.2), 'corpo', 0.06)
    m.ball((0, 0.71, -0.22), (0.082, 0.1, 0.14), 'quadril', 0.05)
    m.chain([(0, 0.75, 0.18), (0, 0.83, 0.27), (0, 0.925, 0.35)], [0.098, 0.078, 0.064], ['pescoco', 'pescoco'], 0.05)
    line_ = [(0.355, 0.985), (0.32, 0.955), (0.28, 0.91), (0.24, 0.872), (0.19, 0.84), (0.13, 0.825), (0.06, 0.81), (-0.01, 0.803)]
    crina(m, [(0, y - 0.006, z) for z, y in line_], [0.02, 0.045, 0.06, 0.062, 0.058, 0.048, 0.032, 0.012], ['pescoco' if z > 0.2 else 'peito' if z > 0.03 else 'corpo' for z, y in line_], 0.022)
    m.cone((0.055, 0.68, 0.19), (0.075, 0.46, 0.155), 0.052, 0.031, 'pernaFD', 0.04, True)
    m.cone((0.075, 0.45, 0.15), (0.075, 0.11, 0.195), 0.0275, 0.019, 'canelaFD', 0.015, True)
    m.cone((0.055, 0.69, -0.24), (0.08, 0.47, -0.175), 0.07, 0.036, 'pernaTD', 0.05, True)
    m.cone((0.08, 0.46, -0.16), (0.075, 0.25, -0.32), 0.032, 0.0195, 'canelaTD', 0.015, True)
    m.cone((0.075, 0.24, -0.33), (0.075, 0.05, -0.285), 0.0205, 0.019, 'pataTD', 0.012, True)
    for leg, z in (('pataFD', 0.2), ('pataTD', -0.285)):
        m.cone((0.075, 0.09, z), (0.075, 0.035, z + 0.012), 0.02, 0.025, leg, 0.012, True)
        for k in range(4):
            u = k - 1.5
            m.cone((0.075 + u * 0.011, 0.034, z + 0.012), (0.075 + u * 0.0155, 0.018, z + 0.052 - abs(u) * 0.007), 0.0155, 0.0145, leg, 0.007, True)
    m.chain([(0, 0.735, -0.33), (0, 0.66, -0.45), (0, 0.55, -0.52), (0, 0.44, -0.545)], [0.036, 0.046, 0.043, 0.012], ['cauda1', 'cauda2', 'cauda3'], 0.03)
    c = 'cabeca'
    m.ball((0, 0.945, 0.38), (0.06, 0.055, 0.07), c, 0.03)
    m.ball((0.035, 0.92, 0.385), (0.034, 0.037, 0.045), c, 0.03, None, True)
    m.cone((0, 0.935, 0.41), (0, 0.912, 0.545), 0.04, 0.0205, c, 0.035)
    m.ball((0, 0.9195, 0.562), (0.0145, 0.0125, 0.0125), c, 0.008)
    m.ball((0.033, 0.949, 0.43), (0.0145, 0.0135, 0.014), c, 0.008, None, True, True)
    m.box((0, 0.877, 0.5), (0.05, 0.0135, 0.075), c, 0.008, euler(6), 0.006, cut=True)
    m.cone((0.045, 0.98, 0.345), (0.07, 1.075, 0.33), 0.034, 0.03, 'orelhaD', 0.02, True)
    m.cone((0.07, 1.075, 0.33), (0.088, 1.145, 0.322), 0.03, 0.008, 'orelhaD', 0.01, True)
    m.cone((0.056, 1.0, 0.376), (0.085, 1.125, 0.344), 0.021, 0.008, 'orelhaD', 0.008, True, True)
    body = f.malha(m, 5200, zoom)

    def tone(p, n):
        x, y, z = p.T
        ax = np.abs(x)
        hair = fios(p, 260, 3, 0.55)
        out = tinge(flat(p, red), deep, ramp(0.72, 0.82, y) * ramp(0.3, 0.1, z) * 0.5)
        out = tinge(out, (232, 158, 88), ramp(-0.1, -0.8, n[:, 1]) * ramp(0.56, 0.62, y) * (y < 0.8) * 0.7)
        mane = ramp(0.032, 0.014, ax) * ramp(-0.03, 0.06, z) * ramp(0.37, 0.34, z) * ramp(0.1, 0.45, n[:, 1] - 0.3 * n[:, 2])
        out = tinge(out, ink, mane * 0.95)
        stock = ramp(0.5, 0.41, y + 0.04 * grain(p, 22, 4)) * (z > -0.42)
        out = tinge(out, ink, stock * 0.96)
        throat = ramp(0.05, -0.03, n[:, 1] - 0.5 * (0.9 - y)) * ramp(0.24, 0.3, z) * ramp(0.05, 0.03, ax) * ramp(0.945, 0.9, y) * (y > 0.7) * ramp(0.47, 0.44, z)
        out = tinge(out, milk, np.clip(throat, 0, 1))
        brush_ = (z < -0.38) & (y < 0.72)
        out = tinge(out, milk, brush_ * ramp(0.58, 0.52, y))
        out = tinge(out, ink, ramp(0.435, 0.51, z) * ramp(0.965, 0.945, y) * ramp(0.86, 0.88, y) * 0.92)
        out = tinge(out, milk, ramp(0.9, 0.885, y) * ramp(0.36, 0.4, z) * ramp(0.47, 0.44, z) * 0.9)
        out = tinge(out, (16, 12, 14), (z > 0.545) * ramp(0.905, 0.912, y))
        out = tinge(out, (70, 54, 54), ramp(0.004, 0.0025, np.hypot(ax - 0.0055, y - 0.919)) * (z > 0.565))
        out = tinge(out, (20, 14, 14), ramp(0.0215, 0.0175, np.linalg.norm(np.stack([(ax - 0.032) * 0.8, (y - 0.949) * 1.15, z - 0.432], axis=1), axis=1)))
        ear = ramp(0.985, 1.0, y) * ramp(0.03, 0.04, ax)
        out = tinge(out, (244, 214, 186), ear * ramp(0.25, 0.5, n[:, 2]) * ramp(1.14, 1.1, y))
        out = tinge(out, deep, ear * ramp(0.0, -0.3, n[:, 2]) * 0.6)
        out = tinge(out, (70, 34, 24), ear * ramp(1.1, 1.135, y) * 0.8)
        out = tinge(out, (60, 44, 44), line(np.sin((ax - 0.075) * 290), 0.25) * (y < 0.035) * (n[:, 2] > 0.1) * 0.7)
        return out * (0.72 + 0.56 * hair)[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    j = f.massa(0.0046, 0.025)
    j.cone((0.027, 0.892, 0.39), (0.01, 0.889, 0.528), 0.0165, 0.0105, 'mandibula', 0.02, True)
    j.ball((0, 0.888, 0.53), (0.0155, 0.0105, 0.014), 'mandibula', 0.01)
    j.ball((0, 0.886, 0.46), (0.024, 0.011, 0.06), 'mandibula', 0.012)

    def chin(p, n):
        out = tinge(flat(p, milk), ink, ramp(0.47, 0.5, p[:, 2]) * 0.9) * (0.8 + 0.4 * fios(p, 300, 3))[:, None]
        return tinge(out, (196, 96, 100), ramp(0.6, 0.85, n[:, 1]) * (np.abs(p[:, 0]) < 0.02) * (p[:, 2] > 0.41))
    f.layer(f.malha(j, 340), chin, 1.8)
    teeth = Pile()
    for s in (-1, 1):
        ponta(teeth, (s * 0.0135, 0.899, 0.528), (s * 0.0145, 0.882, 0.532), 0.0042, 'cabeca', 5)
        ponta(teeth, (s * 0.011, 0.893, 0.52), (s * 0.0115, 0.907, 0.523), 0.0036, 'mandibula', 5)
        for k in range(3): ponta(teeth, (s * (0.016 + 0.003 * k), 0.899, 0.5 - 0.022 * k), (s * (0.016 + 0.003 * k), 0.889, 0.498 - 0.022 * k), 0.0048, 'cabeca', 4)
    f.layer(teeth, lambda p, n: flat(p, (246, 238, 218)), 1.5, 0.2)
    f.olho((0.0305, 0.949, 0.4305), 0.0125, (0.62, 0.06, 1), ((214, 142, 48), (110, 58, 20)), 0.4, (40, 26, 20), (70, 36, 22), open_=120, share=0.86, shine=0.22, luz=(150, 100, 30))


f.esculpe(make)
base = dict(pescoco=(0, 0, 0), cabeca=(4, 0, 0))


def orelhas(t, k=1.0):
    return dict(orelhaE=(6 * k * onda(t, 2), 34 * k * max(0, onda(t, 1, 0.1)), -6 * k * max(0, onda(t, 3))), orelhaD=(6 * k * onda(t, 2, 0.3), -34 * k * max(0, onda(t, 1, 0.55)), 6 * k * max(0, onda(t, 3, 0.4))))


def vira(t, spots):
    yaw = 0.0
    for start, value in spots: yaw += (value - yaw) * ease(min(1.0, max(0.0, (t - start) / 0.06)))
    return yaw


def parado(t):
    b, yaw = onda(t, 2), vira(t, ((0.1, 36), (0.4, -30), (0.72, 0)))
    lift = ease(min(1, max(0, (t - 0.4) / 0.08))) - ease(min(1, max(0, (t - 0.72) / 0.08)))
    return Pose((0.006 * onda(t), -0.006 + 0.003 * b, 0), {**base, **orelhas(t), **piscada(f, t, (0.12, 0.42, 0.74), 0.025), 'peito': (-b, 0, 0), 'pescoco': (-5 * lift + b, yaw * 0.4, 0), 'cabeca': (4, yaw * 0.6, yaw * 0.25), 'cauda1': (0, 5 * onda(t), 0), 'cauda2': (0, 8 * onda(t, 1, -0.1), 0)}, {'FD': (0, 0.085 * lift, 0.03 * lift)}, pitch=dict(FD=55 * lift))


f.clip('parado', 4.5, [parado(i / 54) for i in range(54)], True)
andadura(f, 1.5, 9.5, 1.0, 3.1, {**base, 'pescoco': (12, 0, 0), 'cabeca': (-8, 0, 0)}, gait=dict(TE=0.0, FE=0.1, TD=0.5, FD=0.6), sway=3.5, drop=0.014, bob=0.02, tail=9, nod=5, gallop=15, spring=0.08, high=0.24, lift=0.17, rush_duty=0.23, tails=3, fold=70, perk=34)
low_ = Pose((0, -0.17, 0.06), dict(corpo=(12, 0, 0), peito=(14, 0, 0), pescoco=(66, 0, 0), cabeca=(4, 0, 0), cauda1=(-6, 0, 0)), dict(FE=(-0.05, 0, 0.16), FD=(0.05, 0, 0.08)))


def comer(t):
    b, s = onda(t, 5), onda(t)
    return com(low_, pescoco=(66 + 2 * b, 8 * s, 0), cabeca=(4 - 5 * b, 5 * s, 7 * s), mandibula=(9 + 9 * b, 0, 0), **orelhas(t, 0.6), **piscada(f, t, (0.5,), 0.04, 0.2))


f.clip('comer', 2.4, f.deita([comer(i / 44) for i in range(44)]), True)


def descansar(t):
    b = onda(t, 2)
    wake = max(0, 1 - abs(t - 0.66) / 0.1)
    return Pose((0, -0.56 + 0.003 * b, 0), {**orelhas(t, 0.5), **f.pisca(0.95 - 0.8 * ease(wake)), 'pescoco': (34 - 30 * ease(wake), 24, 0), 'cabeca': (20 - 12 * ease(wake), 18, 10), 'cauda1': (16, 30, 0), 'cauda2': (34, 34, 0), 'cauda3': (26, 30, 0)}, **esfinge(0.27, 0.2, -64, 0.02))


f.clip('descansar', 6.0, f.deita([descansar(i / 54) for i in range(54)]), True)
solto = Pose((0, -0.006, 0), base)
chama = dict(corpo=(-4, 0, 0), pescoco=(-16, 0, 0), cabeca=(-26, 0, 0), orelhaE=(-30, 0, 0), orelhaD=(-30, 0, 0), cauda1=(-6, 0, 0), **f.pisca(0.45))
quieto = Pose((0, -0.01, 0), {**chama, 'mandibula': (4, 0, 0)})
grita = Pose((0, 0.004, 0.02), {**chama, 'pescoco': (-20, 0, 0), 'cabeca': (-34, 0, 0), 'mandibula': (34, 0, 0), 'peito': (-5, 0, 0)})
f.clip('avisar', 2.6, keyed([(0, solto), (0.4, quieto), (0.55, grita, quick), (0.8, quieto), (1.15, quieto), (1.3, grita, quick), (1.6, quieto), (1.85, quieto), (2.0, grita, quick), (2.2, quieto), (2.6, solto)], 2.6, 52))
mira = Pose((0, 0.03, -0.03), dict(corpo=(-3, 0, 0), pescoco=(18, 0, 0), cabeca=(34, 0, 0), orelhaE=(16, 10, 0), orelhaD=(16, -10, 0), cauda1=(20, 0, 0)))
mira2 = com(mira, cabeca=(34, 0, 24))
junta = Pose((0, -0.2, -0.1), dict(corpo=(-6, 0, 0), quadril=(-10, 0, 0), pescoco=(18, 0, 0), cabeca=(24, 0, 0), orelhaE=(10, 0, 0), orelhaD=(10, 0, 0), cauda1=(30, 0, 0)))
sobe = Pose((0, 0.42, 0.16), dict(corpo=(-16, 0, 0), quadril=(16, 0, 0), pescoco=(40, 0, 0), cabeca=(44, 0, 0), cauda1=(36, 0, 0), cauda2=(20, 0, 0)), dict(FE=(0, 0.58, 0.2), FD=(0, 0.56, 0.2), TE=(0, 0.3, -0.05), TD=(0, 0.28, -0.05)), pitch=dict(FE=70, FD=70, TE=60, TD=60))
cai = Pose((0, 0.16, 0.34), dict(corpo=(38, 0, 0), quadril=(-6, 0, 0), pescoco=(34, 0, 0), cabeca=(16, 0, 0), mandibula=(20, 0, 0), cauda1=(46, 0, 0), cauda2=(20, 0, 0)), dict(FE=(0, 0.02, 0.44), FD=(0, 0.02, 0.44), TE=(0, 0.34, 0.14), TD=(0, 0.3, 0.14)), pitch=dict(TE=50, TD=50))
pega = Pose((0, -0.18, 0.28), dict(corpo=(14, 0, 0), peito=(8, 0, 0), pescoco=(58, 0, 0), cabeca=(2, 0, 0), cauda1=(30, 0, 0)), dict(FE=(-0.03, 0, 0.42), FD=(0.03, 0, 0.42), TE=(0, 0, 0.18), TD=(0, 0, 0.18)))
f.clip('pinote', 2.3, keyed([(0, solto), (0.3, mira), (0.55, mira2), (0.8, mira), (1.0, junta, quick), (1.08, junta), (1.28, sobe, quick), (1.5, cai), (1.62, pega, quick), (1.9, pega), (2.3, solto)], 2.3, 60))
cede = Pose((0, -0.3, 0), dict(corpo=(6, 0, -12), pescoco=(26, -8, 0), cabeca=(14, 0, -8), **f.pisca(0.5)), dict(FE=(-0.04, 0, 0.1), FD=(0.02, 0, -0.06)))
chao = dict(pescoco=(20, 4, 0), cabeca=(8, 0, 10), mandibula=(10, 0, 0), cauda1=(6, 0, 10), pernaFE=(-22, 0, 4), canelaFE=(-16, 0, 0), pernaFD=(-4, 0, 6), canelaFD=(-30, 0, 0), pernaTE=(12, 0, 4), canelaTE=(16, 0, 0), pernaTD=(-8, 0, 6), canelaTD=(24, 0, 0), **f.pisca(1))
caido = f.chao(deitado(f, 1, 0.1, chao), 0.01)
f.clip('morrer', 1.4, keyed([(0, solto), (0.3, cede, quick), (0.7, caido, heavy), (0.82, f.chao(deitado(f, 1, 0.1, chao, (0, 0, -5)))), (0.98, caido), (1.4, caido)], 1.4, 32))

if __name__ == '__main__': f.fim(head, 0.24)
