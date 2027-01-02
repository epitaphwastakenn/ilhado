from FAUNA_kit import *

f = Bicho('capivara')
f.quadrupede((0, 0.36, 0), (0, 0.37, -0.16), (0, 0.36, 0.12), (0, 0.42, 0.28), (0, 0.5, 0.38), (0, 0.44, 0.42), (0.066, 0.612, 0.37), [(0, 0.36, -0.5)],
    ((0.095, 0.3, 0.2), (0.105, 0.19, 0.16), (0.105, 0.055, 0.2), (0.105, 0, 0.22)), ((0.095, 0.31, -0.28), (0.12, 0.2, -0.19), (0.115, 0.1, -0.34), (0.115, 0, -0.3)))
fur, dark, warm, pale = (150, 98, 54), (92, 58, 36), (186, 124, 66), (196, 150, 96)
head = (0, 0.52, 0.5)
zoom = [(head, 1.2, 0.2)]


def make(f):
    m = f.massa(0.0068, 0.03)
    m.ball((0, 0.345, -0.13), (0.185, 0.185, 0.3), 'corpo', 0.08)
    m.ball((0, 0.35, 0.12), (0.155, 0.165, 0.22), 'peito', 0.08)
    m.ball((0, 0.365, -0.3), (0.17, 0.175, 0.2), 'quadril', 0.08)
    m.ball((0, 0.26, -0.08), (0.15, 0.1, 0.24), 'corpo', 0.07)
    m.chain([(0, 0.4, 0.2), (0, 0.46, 0.31), (0, 0.515, 0.4)], [0.14, 0.118, 0.095], ['pescoco', 'pescoco'], 0.07)
    m.cone((0.085, 0.31, 0.19), (0.105, 0.19, 0.17), 0.075, 0.05, 'pernaFD', 0.05, True)
    m.cone((0.105, 0.19, 0.165), (0.105, 0.065, 0.195), 0.046, 0.031, 'canelaFD', 0.03, True)
    m.cone((0.095, 0.31, -0.28), (0.12, 0.205, -0.215), 0.11, 0.07, 'pernaTD', 0.06, True)
    m.cone((0.12, 0.2, -0.2), (0.115, 0.11, -0.325), 0.056, 0.034, 'canelaTD', 0.03, True)
    m.cone((0.115, 0.1, -0.34), (0.115, 0.035, -0.305), 0.033, 0.033, 'pataTD', 0.02, True)
    for leg, x, z, toes in (('pataFD', 0.105, 0.205, 4), ('pataTD', 0.115, -0.295, 3)):
        m.cone((x, 0.055, z - 0.01), (x, 0.028, z + 0.005), 0.032, 0.034, leg, 0.02, True)
        for k in range(toes):
            u = k - (toes - 1) / 2
            m.cone((x + u * 0.016, 0.028, z + 0.01), (x + u * 0.026, 0.015, z + 0.058 - abs(u) * 0.012), 0.018, 0.0155, leg, 0.008, True)
    c = 'cabeca'
    m.ball((0, 0.53, 0.43), (0.09, 0.09, 0.11), c, 0.05)
    m.box((0, 0.525, 0.54), (0.062, 0.066, 0.1), c, 0.06, euler(4), 0.05)
    m.ball((0, 0.545, 0.615), (0.052, 0.042, 0.03), c, 0.03)
    m.ball((0.034, 0.498, 0.6), (0.032, 0.034, 0.038), c, 0.025, None, True)
    m.ball((0.06, 0.485, 0.45), (0.045, 0.058, 0.075), c, 0.05, None, True)
    m.ball((0.07, 0.582, 0.452), (0.022, 0.018, 0.034), c, 0.02, None, True)
    m.ball((0.081, 0.563, 0.462), (0.014, 0.019, 0.021), c, 0.008, None, True, True)
    m.ball((0.019, 0.562, 0.642), (0.0085, 0.008, 0.012), c, 0.006, None, True, True)
    m.box((0, 0.447, 0.565), (0.07, 0.019, 0.09), c, 0.008, euler(2), 0.01, cut=True)
    m.cone((0.064, 0.605, 0.375), (0.08, 0.637, 0.362), 0.026, 0.019, 'orelhaD', 0.014, True)
    m.ball((0.083, 0.633, 0.381), (0.014, 0.019, 0.013), 'orelhaD', 0.006, None, True, True)
    m.ball((0, 0.345, -0.492), (0.02, 0.024, 0.02), 'cauda1', 0.02)
    body = f.malha(m, 4300, zoom)

    def tone(p, n):
        x, y, z = p.T
        long = fios(p, 210, 4, 0.23)
        out = tinge(flat(p, fur), warm, ramp(0.44, 0.24, y) * ramp(0.13, 0.2, y) * 0.75)
        out = tinge(out, dark, ramp(0.44, 0.56, y + 0.05 * grain(p, 14, 3)) * ramp(0.44, 0.3, z) * 0.5)
        out = tinge(out, pale, ramp(-0.3, -0.9, n[:, 1]) * (y > 0.18) * ramp(0.46, 0.3, z) * 0.55)
        out = tinge(out, dark, ramp(0.14, 0.03, y) * 0.85)
        out = tinge(out, (80, 48, 30), ramp(0.53, 0.6, z + 0.25 * (y - 0.52)) * ramp(0.43, 0.48, y) * 0.9)
        out = tinge(out, (72, 46, 32), ramp(0.03, 0.01, np.abs(x)) * ramp(0.42, 0.5, z) * (y > 0.56) * 0.5)
        out = tinge(out, pale, ramp(0.03, 0.022, np.hypot(z - 0.46, (y - 0.56) * 1.2)) * (np.abs(x) > 0.05) * 0.8)
        out = tinge(out, (34, 22, 18), ramp(0.0235, 0.02, np.hypot(z - 0.462, (y - 0.562) * 1.1)) * (np.abs(x) > 0.05))
        nose = ramp(0.585, 0.62, z) * ramp(0.525, 0.54, y)
        out = tinge(out, (46, 30, 28), nose * 0.95)
        out = tinge(out, (14, 9, 9), ramp(0.014, 0.008, np.hypot(np.abs(x) - 0.019, y - 0.561)) * (z > 0.61))
        out = tinge(out, (36, 22, 18), line(x, 0.0035) * (z > 0.6) * (y < 0.535))
        lip = ramp(0.478, 0.47, y) * (z > 0.47) * (np.abs(x) < 0.07) * (y > 0.45)
        out = tinge(out, (40, 24, 20), lip)
        spots = np.minimum.reduce([np.hypot(z - 0.585 + k * 0.017, y - 0.515 + j * 0.013 + 0.004 * (k % 2)) for k in range(4) for j in range(3)])
        out = tinge(out, (34, 20, 16), ramp(0.0038, 0.002, spots) * (np.abs(x) > 0.035))
        out = tinge(out, (62, 40, 32), ramp(0.605, 0.625, y) * ramp(0.42, 0.4, z) * 0.6)
        out = tinge(out, (54, 38, 34), ramp(0.03, 0.022, y) * 0.9)
        out = tinge(out, (30, 20, 18), line(np.sin((np.abs(x) - np.where(z > 0, 0.105, 0.115 + 0.013)) * 125), 0.2) * (y < 0.035) * (n[:, 2] > 0.1) * 0.7)
        return out * (0.62 + 0.72 * long)[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    j = f.massa(0.005, 0.03)
    j.cone((0.042, 0.452, 0.42), (0.02, 0.453, 0.585), 0.026, 0.02, 'mandibula', 0.03, True)
    j.ball((0, 0.452, 0.58), (0.034, 0.022, 0.032), 'mandibula', 0.02)
    j.ball((0, 0.449, 0.5), (0.046, 0.022, 0.09), 'mandibula', 0.02)
    j.ball((0, 0.486, 0.53), (0.026, 0.021, 0.07), 'mandibula', 0.008, cut=True)
    f.layer(f.malha(j, 380), lambda p, n: tinge(flat(p, (160, 112, 68)) * (0.72 + 0.5 * grain(p * (1, 1, 0.2), 200, 2))[:, None], (150, 78, 74), ramp(0.5, 0.75, n[:, 1]) * (np.abs(p[:, 0]) < 0.03) * (p[:, 2] > 0.44)), 1.6)
    teeth = Pile()
    for s in (-1, 1):
        teeth.block((s * 0.0085, 0.468, 0.617), (0.0155, 0.042, 0.009), 'White', 'cabeca', 0.003, euler(6))
        teeth.block((s * 0.008, 0.468, 0.6), (0.014, 0.034, 0.008), 'White', 'mandibula', 0.003)
    f.layer(teeth, lambda p, n: tinge(flat(p, (238, 214, 150)), (190, 140, 70), ramp(0.47, 0.49, p[:, 1]) * 0.6), 2, 0.3)
    f.olho((0.0735, 0.563, 0.462), 0.0175, (1, 0.12, 0.5), ((96, 58, 30), (48, 28, 16)), 0.44, (40, 26, 20), (112, 72, 42), open_=104, share=0.86, shine=0.24)


f.esculpe(make)
base = dict(pescoco=(0, 0, 0))


def orelhas(t):
    k, g = max(0, onda(t, 5)) * (0.5 < t < 0.7), max(0, onda(t, 5)) * (0.1 < t < 0.3)
    return dict(orelhaE=(-26 * k, 0, 0), orelhaD=(-26 * g, 0, 0))


def parado(t):
    b, s = onda(t, 2), onda(t)
    chew = onda(t, 12) * (0.35 < t < 0.8)
    return Pose((0.005 * s, -0.004 + 0.003 * b, 0), {**orelhas(t), **piscada(f, t, (0.22, 0.9), 0.04, 0.12), 'peito': (-0.8 * b, 0, 0), 'pescoco': (1.2 * b, 8 * s, 0), 'cabeca': (-b, 9 * onda(t, 1, 0.1), 0), 'mandibula': (3 + 3 * chew, 5 * chew, 0)})


f.clip('parado', 6.0, [parado(i / 60) for i in range(60)], True)
andadura(f, 1.0, 5.5, 0.56, 1.45, dict(pescoco=(6, 0, 0), cabeca=(-4, 0, 0)), sway=3.5, drop=0.012, bob=0.007, tail=8, gallop=13, spring=0.045, high=0.09, lift=0.04, rush_duty=0.3, tails=1, fold=38)
grass = Pose((0, -0.03, 0.01), dict(corpo=(5, 0, 0), peito=(8, 0, 0), pescoco=(44, 0, 0), cabeca=(20, 0, 0), mandibula=(6, 0, 0)), dict(FE=(-0.01, 0, 0.05), FD=(0.01, 0, -0.02)))


def comer(t):
    chew, s = onda(t, 9), onda(t)
    return com(grass, pescoco=(43 + 2 * onda(t, 2), 12 * s, 0), cabeca=(18 + 3 * onda(t, 2), 5 * s, 0), mandibula=(8 + 6 * chew, 7 * chew, 0), **orelhas(t), **piscada(f, t, (0.4,), 0.04, 0.15))


f.clip('comer', 3.0, f.deita([comer(i / 54) for i in range(54)]), True)


def descansar(t):
    b, s = onda(t, 2), onda(t)
    return Pose((0, -0.155 + 0.004 * b, 0), {**orelhas(t), **f.pisca(0.92 - 0.5 * max(0, 1 - abs(t - 0.5) / 0.1)), 'peito': (-3 - b, 0, 0), 'pescoco': (6 + 2 * b, 4 * s, 0), 'cabeca': (-2 + 2 * b, 0, 3 * s), 'mandibula': (2 + onda(t, 6) * 2 * (t > 0.6), 3 * onda(t, 6) * (t > 0.6), 0)}, **esfinge(0.1, 0.07, -50, 0.012))


f.clip('descansar', 6.0, f.deita([descansar(i / 60) for i in range(60)]), True)


def senta(t):
    b, s = onda(t, 2), onda(t)
    nod = max(0, math.sin(math.pi * min(1, max(0, (t - 0.2) / 0.5)))) ** 2
    wake = max(0, 1 - abs(t - 0.74) / 0.05)
    return Pose((0, -0.075, -0.05), {**orelhas(t), **f.pisca(min(1, 0.25 + nod) - 0.4 * wake), 'corpo': (-33, 0, 0), 'quadril': (-8, 0, 0), 'peito': (4 - b, 0, 0), 'pescoco': (20 + 16 * nod - 6 * wake, 6 * s * (1 - nod), 0), 'cabeca': (12 + 14 * nod - 8 * wake, 0, 7 * nod), 'mandibula': (2 + 5 * nod, 0, 0)}, dict(FE=(0, 0, -0.03), FD=(0, 0, -0.03), TE=(-0.03, 0, 0.13), TD=(0.03, 0, 0.13)), pitch=dict(TE=-52, TD=-52))


f.clip('senta', 6.0, f.deita([senta(i / 60) for i in range(60)]), True)


def nadar(t):
    a, b = onda(t), onda(t, 2)
    pose = Pose((0, 0.006 * b, 0), dict(corpo=(-7, 0, 1.6 * a), peito=(0, 3 * a, 0), quadril=(0, -4 * a, 0), pescoco=(-9 + b, 0, 0), cabeca=(12 - b, 0, 0), pernaFE=(-25 + 38 * a, 0, 0), canelaFE=(-20 - 26 * onda(t, 1, -0.2), 0, 0), pataFE=(30 * onda(t, 1, -0.3), 0, 0), pernaFD=(-25 - 38 * a, 0, 0), canelaFD=(-20 + 26 * onda(t, 1, -0.2), 0, 0), pataFD=(-30 * onda(t, 1, -0.3), 0, 0), pernaTE=(20 - 34 * a, 0, 0), canelaTE=(10 + 30 * onda(t, 1, -0.2), 0, 0), pataTE=(30 - 34 * onda(t, 1, -0.3), 0, 0), pernaTD=(20 + 34 * a, 0, 0), canelaTD=(10 - 30 * onda(t, 1, -0.2), 0, 0), pataTD=(30 + 34 * onda(t, 1, -0.3), 0, 0), **piscada(f, t, (0.5,), 0.06, 0.2)), limp=1.0)
    return pose


f.clip('nadar', 1.1, [nadar(i / 26) for i in range(26)], True, 1.1)
solto = Pose((0, -0.004, 0))
cede = Pose((0, -0.13, 0), dict(corpo=(4, 0, -10), pescoco=(18, 0, 0), cabeca=(10, 0, -8), **f.pisca(0.6)), dict(FE=(-0.03, 0, 0.06), FD=(0.02, 0, -0.03)))
chao = dict(pescoco=(10, 4, 0), cabeca=(6, 0, 8), mandibula=(12, 0, 0), pernaFE=(-18, 0, 6), canelaFE=(-16, 0, 0), pernaFD=(-4, 0, 8), canelaFD=(-22, 0, 0), pernaTE=(10, 0, 4), canelaTE=(14, 0, 0), pernaTD=(-6, 0, 8), canelaTD=(18, 0, 0), **f.pisca(1))
caido = f.chao(deitado(f, 1, 0.15, chao), 0.01)
f.clip('morrer', 1.4, keyed([(0, solto), (0.3, cede, quick), (0.66, caido, heavy), (0.78, f.chao(deitado(f, 1, 0.16, chao, (0, 0, -7)))), (0.94, caido), (1.4, caido)], 1.4, 32))

if __name__ == '__main__': f.fim(head, 0.24, water=dict(nadar=0.43))
