from FAUNA_kit import *

f = Bicho('jacare')
f.quadrupede((0, 0.22, 0), (0, 0.22, -0.3), (0, 0.22, 0.3), (0, 0.22, 0.58), (0, 0.225, 0.74), (0, 0.185, 0.76), None, [(0, 0.21, -0.58), (0, 0.18, -0.82), (0, 0.15, -1.06), (0, 0.125, -1.3)],
    ((0.14, 0.2, 0.4), (0.27, 0.19, 0.33), (0.285, 0.05, 0.41), (0.285, 0, 0.44)), ((0.13, 0.2, -0.42), (0.28, 0.2, -0.31), (0.3, 0.055, -0.43), (0.3, 0, -0.39)), (1, 0.3, -0.6))
moss, night, straw = (88, 96, 54), (36, 40, 28), (214, 200, 142)
head = (0, 0.225, 0.95)
zoom = [(head, 0.9, 0.3)]


def make(f):
    m = f.massa(0.0095, 0.04)
    m.ball((0, 0.215, 0.05), (0.2, 0.125, 0.44), 'corpo', 0.08)
    m.ball((0, 0.215, 0.34), (0.165, 0.115, 0.24), 'peito', 0.08)
    m.ball((0, 0.215, -0.36), (0.16, 0.115, 0.26), 'quadril', 0.08)
    m.cone((0, 0.215, 0.48), (0, 0.225, 0.74), 0.118, 0.1, 'pescoco', 0.07)
    m.chain([(0, 0.21, -0.5), (0, 0.18, -0.82), (0, 0.15, -1.06), (0, 0.125, -1.3), (0, 0.11, -1.56)], [0.115, 0.082, 0.06, 0.04, 0.012], ['cauda1', 'cauda2', 'cauda3', 'cauda4'], 0.07)
    for z0, z1, h, bone in ((-0.8, -1.05, 0.07, 'cauda2'), (-1.05, -1.3, 0.066, 'cauda3'), (-1.28, -1.52, 0.05, 'cauda4')): m.cone((0, 0.18 + (z0 + 0.8) * 0.11, z0), (0, 0.18 + (z1 + 0.8) * 0.11, z1), h, h * 0.72, bone, 0.05)
    for z0, z1, sx, bone in ((-0.95, -1.5, 0.05, 'cauda3'),): pass
    m.cone((0.12, 0.205, 0.4), (0.27, 0.19, 0.335), 0.066, 0.05, 'pernaFD', 0.05, True)
    m.cone((0.27, 0.19, 0.335), (0.285, 0.055, 0.405), 0.046, 0.032, 'canelaFD', 0.03, True)
    m.cone((0.12, 0.205, -0.42), (0.28, 0.2, -0.315), 0.08, 0.058, 'pernaTD', 0.05, True)
    m.cone((0.28, 0.2, -0.315), (0.3, 0.06, -0.425), 0.053, 0.034, 'canelaTD', 0.03, True)
    for leg, x, z, toes, big in (('pataFD', 0.285, 0.41, 5, 1.0), ('pataTD', 0.3, -0.43, 4, 1.25)):
        m.cone((x, 0.05, z), (x + 0.004, 0.024, z + 0.035), 0.033, 0.03, leg, 0.02, True)
        for k in range(toes):
            u = (k - (toes - 1) / 2) / ((toes - 1) / 2)
            m.cone((x + u * 0.018, 0.022, z + 0.03), (x + 0.006 + u * 0.06 * big, 0.012, z + (0.098 - 0.035 * abs(u)) * big), 0.019, 0.0115, leg, 0.012, True)
    c = 'cabeca'
    m.ball((0, 0.235, 0.78), (0.115, 0.062, 0.12), c, 0.05)
    m.box((0, 0.233, 0.98), (0.078, 0.027, 0.2), c, 0.05, euler(3), 0.024)
    m.ball((0, 0.228, 1.17), (0.082, 0.028, 0.06), c, 0.03)
    m.ball((0.084, 0.222, 0.86), (0.038, 0.03, 0.1), c, 0.035, None, True)
    m.ball((0.056, 0.288, 0.83), (0.034, 0.032, 0.046), c, 0.022, None, True)
    m.ball((0.03, 0.258, 1.18), (0.024, 0.017, 0.026), c, 0.014, None, True)
    m.cone((0.048, 0.262, 0.87), (0.04, 0.25, 1.1), 0.016, 0.01, c, 0.02, True)
    m.ball((0.082, 0.291, 0.842), (0.02, 0.02, 0.025), c, 0.01, None, True, True)
    m.box((0, 0.178, 1.0), (0.14, 0.021, 0.23), c, 0.008, euler(1.2), 0.006, cut=True)
    body = f.malha(m, 4500, zoom)
    scales = semeia(body, lambda p, n: np.where(p[:, 2] > 0.74, 0.02, 0.034), 3, None, 26000)[0]

    def tone(p, n):
        x, y, z = p.T
        ax = np.abs(x)
        who, edge = celulas(p, scales)
        wave = np.random.default_rng(3).random(len(scales))[who]
        out = tinge(flat(p, moss), night, ramp(0.2, 0.7, grain(p * (1, 1, 2.2), 6, 4) * 0.6 + 0.5 * (np.sin(z * 21 + 2 * grain(p, 5, 2)) > 0.35)) * 0.8)
        low = ramp(0.12, -0.45, n[:, 1] + 0.5 * (0.16 - y) / 0.16) * (1 - ramp(0.2, 0.26, ax))
        out = tinge(out, straw, np.clip(low, 0, 1))
        out = tinge(out, (26, 28, 20), ramp(0.006, 0.0015, edge) * (1 - low) * 0.75)
        out = out * (0.8 + 0.4 * wave)[:, None]
        belly = np.maximum(line(np.sin(z * 82), 0.24), line(np.sin(ax * 68 + 0.9), 0.24)) * ramp(-0.5, -0.8, n[:, 1]) * low
        out = tinge(out, (150, 128, 82), belly * 0.6)
        jaw = (z > 0.78) * ramp(0.225, 0.208, y)
        out = tinge(out, (190, 178, 118), jaw * 0.75)
        gum = (z > 0.79) * (n[:, 1] < -0.75) * (y < 0.215)
        out = tinge(out, (212, 148, 124), gum)
        out = tinge(out, (20, 18, 14), ramp(0.0115, 0.008, np.hypot(ax - 0.03, z - 1.19)) * (y > 0.255))
        out = tinge(out, (22, 22, 14), ramp(0.03, 0.024, np.linalg.norm(p - np.stack([np.sign(x) * 0.08, 0 * x + 0.291, 0 * x + 0.842], axis=1), axis=1)))
        out = tinge(out, (54, 48, 34), ramp(0.03, 0.012, y) * (ax > 0.2) * 0.7)
        return out * (0.9 + 0.2 * grain(p, 120, 4))[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    j = f.massa(0.0085, 0.04)
    j.cone((0.088, 0.172, 0.77), (0.05, 0.176, 1.16), 0.032, 0.022, 'mandibula', 0.03, True)
    j.ball((0, 0.174, 1.165), (0.066, 0.022, 0.046), 'mandibula', 0.03)
    j.ball((0, 0.164, 0.95), (0.076, 0.022, 0.2), 'mandibula', 0.03)
    j.ball((0, 0.16, 0.76), (0.08, 0.034, 0.08), 'mandibula', 0.04)

    def chin(p, n):
        out = tinge(flat(p, straw), moss, ramp(0.16, 0.185, p[:, 1]) * 0.8)
        out = tinge(out, (140, 118, 76), np.maximum(line(np.sin(p[:, 2] * 82), 0.24), line(np.sin(p[:, 0] * 90), 0.24)) * ramp(-0.3, -0.7, n[:, 1]) * 0.6)
        out = tinge(out, (216, 150, 124), ramp(0.6, 0.85, n[:, 1]) * (p[:, 2] > 0.8))
        return out * (0.86 + 0.28 * grain(p, 90, 6))[:, None]
    f.layer(f.malha(j, 520), chin, 1.2)
    teeth = Pile()
    edge_up = lambda t: vec(0.083 - 0.022 * math.sin(math.pi * min(1, t * 1.25)) ** 2, 0.203, 0.84 + 0.355 * t)
    for s in (-1, 1):
        for i in range(11):
            t = i / 10
            q = edge_up(t) * (s, 1, 1)
            if t > 0.93: q = vec(s * 0.052, 0.203, 1.212)
            big = 1.5 if i in (3, 8) else 1.0
            ponta(teeth, q + (0, 0.008, 0), q + (s * 0.006, -0.021 * big, 0), 0.0072 * big ** 0.5, c, 4)
        for i in range(10):
            t = (i + 0.5) / 10
            q = edge_up(t) * (s * 0.9, 1, 1)
            ponta(teeth, q + (0, -0.022, 0), q + (s * 0.006, 0.01, 0), 0.0064, 'mandibula', 4)
    f.layer(teeth, lambda p, n: flat(p, (240, 230, 196)), 1.2, 0.2)
    tongue = Pile().sphere((0, 0.183, 0.95), (0.045, 0.012, 0.15), 'White', 'mandibula', None, 5, 8)
    f.layer(tongue, lambda p, n: flat(p, (222, 138, 122)), 1)
    ridge = Pile()
    rows = [(x, z) for z in np.arange(-0.5, 0.52, 0.083) for x in (0.035, 0.1)] + [(0.045, z) for z in (0.6, 0.66)] + [(0.05, z) for z in np.arange(-1.0, -0.55, 0.075)]
    for x, z in rows:
        for s in (-1, 1):
            spot, n = onto(m, (s * x, 0.16, z), (0, 1, 0), 0.0, 0.3)
            bone = 'cauda2' if z < -0.82 else 'cauda1' if z < -0.58 else 'quadril' if z < -0.2 else 'corpo' if z < 0.2 else 'peito' if z < 0.56 else 'pescoco'
            ponta(ridge, spot - n * 0.012 + (0, 0, 0.008), spot + n * (0.032 if x < 0.06 else 0.026) + (0, 0, -0.02), 0.036, bone, 4, 0.6)
    for z in np.arange(-1.5, -1.02, 0.065):
        spot, n = onto(m, (0, 0.13 + (z + 1.3) * 0.08, z), (0, 1, 0), 0.0, 0.3)
        ponta(ridge, spot - (0, 0.014, -0.01), spot + (0, 0.042, -0.026), 0.036, 'cauda4' if z < -1.3 else 'cauda3', 4, 0.45)
    f.layer(ridge, lambda p, n: tinge(tinge(flat(p, (66, 74, 42)), (120, 122, 76), ramp(0.5, 0.95, n[:, 1]) * 0.5), night, grain(p, 30, 3) * 0.5), 0.8, 0.5)
    claws = Pile()
    for s in (-1, 1):
        for leg, x, z, toes, big in (('pataF', 0.285, 0.41, 5, 1.0), ('pataT', 0.3, -0.43, 4, 1.25)):
            for k in range(toes):
                u = (k - (toes - 1) / 2) / ((toes - 1) / 2)
                tip = vec(s * (x + 0.006 + u * 0.062 * big), 0.013, z + (0.104 - 0.035 * abs(u)) * big)
                ponta(claws, tip, tip + (s * u * 0.01, -0.009, 0.024), 0.0075, leg + ('D' if s > 0 else 'E'), 4)
    f.layer(claws, lambda p, n: flat(p, (62, 52, 38)), 0.8, 0.4)
    f.olho((0.0745, 0.291, 0.842), 0.0205, (1, 0.34, 0.42), ((214, 206, 70), (110, 120, 30)), 0.52, (70, 70, 30), (84, 90, 50), slit=0.24, open_=112, share=0.93, shine=0.15)


f.esculpe(make)


def rabo(t, k=1.0, drop=0):
    return {'cauda%d' % (i + 1): (drop if i == 0 else 0, (5 + 4 * i) * k * onda(t, 1, -0.13 * i), 0) for i in range(4)}


deep = -0.075


def parado(t):
    b = onda(t, 2)
    return Pose((0, deep + 0.004 * b, 0), {**rabo(t, 0.5, 4), **piscada(f, t, (0.45,), 0.03), 'pescoco': (3, 6 * onda(t), 0), 'cabeca': (-2 - b, 5 * onda(t, 1, 0.1), 0), 'mandibula': (1.5 + b, 0, 0)})


f.clip('parado', 6.0, [parado(i / 48) for i in range(48)], True)


def rasteja(t):
    a = onda(t, 1, 0.05)
    return Pose((0.02 * a, -0.03 + 0.008 * onda(t, 2), 0), dict(corpo=(0, 0, 3 * a), peito=(0, 12 * a, 0), quadril=(0, -12 * a, 0), pescoco=(2, -9 * a, 0), cabeca=(-2, -6 * a, 0), cauda1=(3, 9 * onda(t, 1, -0.1), 0), cauda2=(0, 15 * onda(t, 1, -0.22), 0), cauda3=(0, 18 * onda(t, 1, -0.36), 0), cauda4=(0, 20 * onda(t, 1, -0.5), 0)))


f.clip('andar', 0.72 / 0.9, marcha(28, dict(TE=0.0, FE=0.3, TD=0.5, FD=0.8), 0.66, 0.72, 0.05, 30, rasteja), True, 0.72)


def dispara(t):
    a = onda(t, 1, 0.05)
    pose = rasteja(t)
    pose.move = vec(0.02 * a, 0.02 + 0.02 * onda(t, 2, 0.2), 0)
    return com(pose, corpo=(-3, 0, 4 * a), peito=(-3, 17 * a, 0), quadril=(2, -17 * a, 0), cabeca=(-4, -9 * a, 0), mandibula=(16, 0, 0), cauda1=(8, 12 * onda(t, 1, -0.1), 0))


f.clip('correr', 1.5 / 5.5, marcha(20, dict(TE=0.0, FE=0.45, TD=0.5, FD=0.95), 0.4, 1.5, 0.08, 40, dispara), True, 1.5)
solto = Pose((0, deep, 0), dict(pescoco=(3, 0, 0), cabeca=(-2, 0, 0), cauda1=(4, 0, 0)))


def comer(t):
    bite, toss = onda(t, 5), max(0, onda(t, 1, -0.05))
    return Pose((0, deep + 0.01, 0), {**rabo(t, 0.6, 4), 'pescoco': (-14 * toss + 4, 20 * onda(t, 3) * (1 - toss), 0), 'cabeca': (-22 * toss + 5, 12 * onda(t, 3, 0.1), 14 * onda(t, 3) * (1 - toss)), 'mandibula': (12 + 11 * bite, 0, 0), **f.pisca(0.3)})


f.clip('comer', 2.4, f.deita([comer(i / 48) for i in range(48)]), True)
flat_ = dict(FE=(-0.03, 0, 0.05), FD=(0.03, 0, -0.03), TE=(-0.03, 0, -0.06), TD=(0.03, 0, 0.03))


def descansar(t):
    b = onda(t, 2)
    k = ease(min(1, max(0, (t - 0.12) / 0.1))) - ease(min(1, max(0, (t - 0.86) / 0.025)))
    return Pose((0, -0.11, 0), {**rabo(t, 0.15, 7), 'pescoco': (2, 0, 0), 'cabeca': (-2 - 17 * k, 0, 0), 'mandibula': (17 * k + 0.8 * b * k, 0, 0), **f.pisca(0.75)}, flat_)


f.clip('descansar', 8.0, f.deita([descansar(i / 80) for i in range(80)]), True)


def solto_na_agua(t, k, legs=1.0):
    fold = dict(pernaFE=(0, 46, -34), pernaFD=(0, -46, 34), canelaFE=(54, 0, 0), canelaFD=(54, 0, 0), pernaTE=(0, 40, -30), pernaTD=(0, -40, 30), canelaTE=(56, 0, 0), canelaTD=(56, 0, 0), pataFE=(30, 0, 0), pataFD=(30, 0, 0), pataTE=(30, 0, 0), pataTD=(30, 0, 0))
    return fold


def boia(t):
    b = onda(t)
    return Pose((0, 0.006 * onda(t, 2), 0), {**solto_na_agua(t, 1), **rabo(t, 0.8, -12), 'corpo': (1.5, 0, 0.8 * b), 'pescoco': (-3, 4 * b, 0), 'cabeca': (1, 4 * onda(t, 1, 0.1), 0), **piscada(f, t, (0.3, 0.8), 0.02, 0.1)}, limp=1.0)


f.clip('boia', 6.0, [boia(i / 48) for i in range(48)], True)


def nadar(t):
    a = onda(t)
    return Pose((0.02 * a, 0, 0), {**solto_na_agua(t, 1), 'corpo': (1, -3 * a, 2 * a), 'peito': (0, 6 * a, 0), 'quadril': (0, 9 * onda(t, 1, -0.1), 0), 'pescoco': (-3, -5 * a, 0), 'cabeca': (1, -4 * a, 0), 'cauda1': (-5, 15 * onda(t, 1, -0.2), 0), 'cauda2': (0, 21 * onda(t, 1, -0.32), 0), 'cauda3': (0, 25 * onda(t, 1, -0.45), 0), 'cauda4': (0, 28 * onda(t, 1, -0.58), 0)}, limp=1.0)


f.clip('nadar', 1.3, [nadar(i / 30) for i in range(30)], True, 1.3)
arma = Pose((0, deep - 0.015, -0.12), dict(corpo=(0, 0, 0), peito=(0, -9, 0), pescoco=(0, -9, 0), cabeca=(-20, -4, 0), mandibula=(17, 0, 0), cauda1=(6, 16, 0), cauda2=(0, 20, 0), cauda3=(0, 22, 0)))
bote = Pose((0, 0.04, 0.42), dict(corpo=(-7, 0, 0), peito=(-4, 4, 0), pescoco=(-6, 4, 0), cabeca=(-30, 0, 0), mandibula=(44, 0, 0), cauda1=(-2, -12, 0), cauda2=(0, -20, 0), cauda3=(0, -24, 0)), dict(FE=(0, 0.12, 0.36), FD=(0, 0.1, 0.3), TE=(0, 0, 0.06), TD=(0, 0, 0.1)), pitch=dict(TE=30, TD=30))
fecha = Pose((0, -0.02, 0.5), dict(corpo=(2, 0, 0), pescoco=(4, 0, 0), cabeca=(3, 0, 0), mandibula=(0, 0, 0), cauda1=(4, 10, 0), cauda2=(0, 14, 0)), dict(FE=(0, 0, 0.42), FD=(0, 0, 0.36), TE=(0, 0.02, 0.3), TD=(0, 0, 0.26)))
sacode = com(fecha, pescoco=(0, 22, 0), cabeca=(-4, 16, 26))
sacode2 = com(fecha, pescoco=(0, -22, 0), cabeca=(-4, -16, -26))
f.clip('atacar', 1.5, keyed([(0, solto), (0.34, arma, quick), (0.44, arma), (0.6, bote, quick), (0.68, fecha, heavy), (0.8, sacode), (0.94, sacode2), (1.06, sacode), (1.5, solto)], 1.5, 44))


def avisar(t):
    b = onda(t, 9)
    return Pose((0, deep + 0.05, -0.04), {**rabo(t, 1.6, 12), 'corpo': (-5, 0, 0.4 * b), 'pescoco': (-5, 0, 0), 'cabeca': (-26 + 0.6 * b, 0, 0), 'mandibula': (36 + 1.2 * b, 0, 0)})


f.clip('avisar', 1.6, [avisar(i / 48) for i in range(48)], True)
barriga = dict(pescoco=(-4, 8, 0), cabeca=(-8, 0, 6), mandibula=(20, 0, 0), pernaFE=(0, 0, 20), pernaFD=(0, 0, -20), pernaTE=(0, 0, 16), pernaTD=(0, 0, -20), cauda1=(4, 10, 0), cauda2=(0, 16, 0), cauda3=(0, 16, 0), **f.pisca(1))
costas = lambda roll: f.chao(Pose((0, 0.1, 0), barriga, None, (0, 0, roll), limp=1.0), 0.02)
f.clip('morrer', 1.7, keyed([(0, solto), (0.3, com(solto, cabeca=(-20, 10, 0), mandibula=(30, 0, 0)), quick), (0.8, costas(174), heavy), (1.0, costas(186)), (1.2, costas(179)), (1.7, costas(179))], 1.7, 40))

if __name__ == '__main__': f.fim(head, 0.42, water=dict(nadar=0.262, boia=0.262))
