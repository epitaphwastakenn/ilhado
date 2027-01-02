from FAUNA_kit import *

f = Bicho('tucano', 768)
for name, spot, parent in (('corpo', (0, 0.2, 0), None), ('peito', (0, 0.205, 0.045), 'corpo'), ('pescoco', (0, 0.215, 0.09), 'peito'), ('cabeca', (0, 0.235, 0.13), 'pescoco'), ('mandibula', (0, 0.226, 0.17), 'cabeca'), ('cauda1', (0, 0.198, -0.095), 'corpo')): f.bone(name, spot, parent)
f.bone('asa1E', (-0.056, 0.2, 0.065), 'peito', True).bone('asa2E', (-0.115, 0.206, 0.06), 'asa1E', True).bone('asa3E', (-0.19, 0.206, 0.045), 'asa2E', True)
f.bone('pernaTE', (-0.028, 0.165, -0.02), 'corpo', True).bone('canelaTE', (-0.03, 0.115, 0.01), 'pernaTE', True).bone('pataTE', (-0.03, 0.035, -0.02), 'canelaTE', True)
for s, e in lados: f.leg('T' + e, 'pernaT' + e, 'canelaT' + e, 'pataT' + e, (s * 0.03, 0, -0.01))
black, white, flame, sky = (28, 26, 34), (250, 244, 226), (255, 140, 26), (36, 110, 214)
head = (0, 0.235, 0.21)
zoom = [((0, 0.24, 0.16), 0.9, 0.1)]
bill = [(0, 0.24, 0.16), (0, 0.25, 0.205), (0, 0.247, 0.26), (0, 0.232, 0.315), (0, 0.212, 0.348)]


def make(f):
    m = f.massa(0.0042, 0.016)
    m.ball((0, 0.2, 0.0), (0.063, 0.06, 0.095), 'corpo', 0.03)
    m.ball((0, 0.203, 0.05), (0.058, 0.057, 0.065), 'peito', 0.03)
    m.cone((0, 0.2, -0.05), (0, 0.197, -0.115), 0.046, 0.024, 'corpo', 0.03)
    m.cone((0, 0.21, 0.07), (0, 0.235, 0.13), 0.05, 0.041, 'pescoco', 0.03)
    m.ball((0, 0.24, 0.138), (0.042, 0.042, 0.046), 'cabeca', 0.02)
    m.ball((0.028, 0.244, 0.15), (0.0165, 0.018, 0.019), 'cabeca', 0.01, None, True)
    m.ball((0.046, 0.246, 0.153), (0.0115, 0.0115, 0.0115), 'cabeca', 0.005, None, True, True)
    m.cone((0.028, 0.165, -0.02), (0.03, 0.118, 0.006), 0.026, 0.014, 'pernaTD', 0.02, True)
    m.chain([(0.04, 0.201, 0.06), (0.115, 0.207, 0.062), (0.19, 0.207, 0.048), (0.25, 0.206, 0.02)], [0.02, 0.0125, 0.009, 0.005], ['asa1D', 'asa2D', 'asa3D'], 0.02, True)
    body = f.malha(m, 2700, zoom)

    def tone(p, n):
        x, y, z = p.T
        out = flat(p, black)
        out = tinge(out, (54, 60, 96), ramp(0.3, 1, n[:, 1]) * 0.35)
        bib = ramp(0.006, -0.006, np.linalg.norm((p - vec(0, 0.2, 0.125)) / (1.0, 0.85, 1.05), axis=1) - 0.058) * (z > 0.05) * ramp(0.256, 0.246, y - np.maximum(0, 0.15 - z) * -0.4)
        out = tinge(out, white, bib)
        out = tinge(out, (255, 208, 90), bib * ramp(0.19, 0.172, y) * 0.8)
        out = tinge(out, (196, 36, 30), bib * ramp(0.095, 0.08, z) * (y < 0.19) + ramp(-0.05, -0.065, z) * ramp(-0.1, -0.4, n[:, 1]) * (np.abs(x) < 0.06))
        out = tinge(out, white, ramp(-0.05, -0.06, z) * ramp(0.3, 0.6, n[:, 1]) * (np.abs(x) < 0.06))
        eye = np.hypot((z - 0.153) * 0.95, y - 0.246) + (np.abs(x) < 0.02)
        out = tinge(out, (255, 150, 40), ramp(0.026, 0.0225, eye) * (np.abs(x) < 0.1))
        out = tinge(out, sky, ramp(0.0168, 0.0145, eye) * (np.abs(x) < 0.1))
        leg = (y < 0.135) * (np.abs(x) < 0.07)
        out = tinge(out, (40, 38, 46), leg)
        fluff = 0.5 * fios(p, 260, 2) + 0.5 * fios(p, 520, 4)
        return out * (0.8 + 0.4 * fluff)[:, None]
    f.layer(body, tone, 1.0, 1.0, zoom)
    top = f.massa(0.0036, 0.02)
    radii = [(0.0235, 0.03), (0.0225, 0.03), (0.0195, 0.0255), (0.0145, 0.018), (0.006, 0.0085)]
    for i in range(20):
        u = i / 19 * 3.999
        k = int(u)
        c, (w, h) = mix(bill[k], bill[k + 1], u - k), mix(radii[k], radii[k + 1], u - k)
        top.ball(c, (w, h, 0.02 if i < 18 else 0.01), 'cabeca', 0.01)
    top.box((0, 0.2, 0.25), (0.06, 0.0295, 0.13), 'cabeca', 0.003, euler(0), 0.002, cut=True)
    top.cone((0, 0.213, 0.27), (0, 0.168, 0.37), 0.019, 0.02, 'cabeca', 0.004, cut=True)

    def beak(p, n):
        y, z = p[:, 1], p[:, 2]
        out = tinge(flat(p, flame), (255, 206, 60), ramp(0.24, 0.272, y) * 0.9)
        out = tinge(out, (226, 64, 22), ramp(0.235, 0.215, y) * 0.75 + ramp(0.24, 0.31, z) * 0.35)
        out = tinge(out, (22, 18, 24), np.maximum(ramp(0.181, 0.176, z), ramp(0.004, -0.004, np.hypot((z - 0.345) * 0.8, (y - 0.208) * 0.95) - 0.034)))
        out = tinge(out, (40, 24, 20), ramp(-0.6, -0.9, n[:, 1]) * 0.6)
        return out * (0.94 + 0.12 * grain(p * (1, 1, 0.15), 260, 3))[:, None]
    f.layer(f.malha(top, 620), beak, 1.5, 0.6)
    low = f.massa(0.0034, 0.02)
    for i in range(14):
        u = i / 13
        low.ball((0, 0.2265 - 0.019 * u * u, 0.165 + 0.158 * u), (0.0205 * (1 - 0.68 * u), 0.0165 * (1 - 0.6 * u), 0.018 if i < 12 else 0.009), 'mandibula', 0.01)
    low.ball((0, 0.24, 0.245), (0.014, 0.0135, 0.07), 'mandibula', 0.004, cut=True)

    def under(p, n):
        z = p[:, 2]
        out = tinge(flat(p, (250, 120, 26)), (226, 64, 22), ramp(0.2, 0.3, z) * 0.7)
        out = tinge(out, (120, 30, 26), ramp(0.5, 0.8, n[:, 1]) * 0.8)
        return tinge(out, (22, 18, 24), np.maximum(ramp(0.18, 0.175, z), ramp(0.3, 0.308, z)))
    f.layer(f.malha(low, 320), under, 1.5, 0.6)
    tongue = Pile().sphere((0, 0.228, 0.225), (0.006, 0.003, 0.05), 'White', 'mandibula', euler(5), 4, 7)
    f.layer(tongue, lambda p, n: flat(p, (206, 90, 80)), 1)
    wing = Pile()
    spans = np.linspace(0.03, 0.315, 25)

    def span_skin(points):
        ax = np.abs(points[:, 0])
        side = 'D' if points[:, 0].mean() > 0 else 'E'
        b, c = ramp(0.095, 0.135, ax), ramp(0.17, 0.21, ax)
        return {'asa1' + side: 1 - b, 'asa2' + side: b * (1 - c), 'asa3' + side: b * c}
    for s in (1, -1):
        rows = []
        for i, x in enumerate(spans):
            u = (x - 0.03) / 0.285
            lead = 0.072 - 0.05 * max(0, u - 0.55) ** 1.3 * 2.2
            chord = (0.096 + 0.03 * math.sin(math.pi * min(1, u * 1.3))) * (1 - max(0, u - 0.72) ** 2 * 7.5)
            notch = (0.013 if i % 2 else 0.0) * max(0.0, u - 0.45) * 1.1
            fan = 0.05 * max(0, u - 0.5)
            row = [(s * (x + fan * v * 0.5), 0.207 + 0.014 * math.sin(math.pi * min(1, v * 1.15)) - 0.006 * v, lead - (chord - notch * (v > 0.9)) * v) for v in (0, 0.2, 0.55, 1.0)]
            rows.append(row if s > 0 else row[::-1])
        wing.sheet(rows, 'White', span_skin, 0.006, 50)

    def plume(p, n):
        ax, z = np.abs(p[:, 0]), p[:, 2]
        out = tinge(flat(p, (30, 28, 38)), (64, 72, 116), ramp(0.3, 0.9, n[:, 1]) * 0.45)
        u = (ax - 0.03) / 0.285 * 12
        shaft = line(u - np.round(u), 0.07)
        gap = ramp(0.38, 0.5, np.abs(u - np.round(u)))
        back = ramp(0.015, -0.01, z)
        out = tinge(out, (10, 10, 14), gap * back * 0.9)
        out = tinge(out, (96, 96, 120), shaft * back * 0.5)
        scal = np.abs(np.sin(ax * 150 + np.round(z * 62) * 1.57))
        out = tinge(out, (12, 12, 18), ramp(0.4, 0.15, scal) * (1 - back) * 0.6)
        return out * (0.86 + 0.28 * grain(p * (1, 1, 0.2), 300, 4))[:, None]
    f.layer(wing, plume)
    tail = Pile()
    rows = []
    for i, a in enumerate(np.linspace(-1, 1, 11)):
        rows.append([(a * (0.017 + 0.03 * v), 0.2 - 0.006 * a * a - 0.004 * v, -0.085 - (0.155 - 0.018 * a * a - (0.01 if i % 2 else 0) * (v > 0.9)) * v) for v in (0, 0.5, 1.0)])
    tail.sheet(rows[::-1], 'White', 'cauda1', 0.008, 50)
    f.layer(tail, lambda p, n: tinge(flat(p, (26, 25, 34)), (8, 8, 12), ramp(0.36, 0.5, np.abs(p[:, 0] / (0.0034 - 0.06 * (p[:, 2] + 0.085) * 0.32) * 0.5 - np.round(p[:, 0] / (0.0034 - 0.06 * (p[:, 2] + 0.085) * 0.32) * 0.5))) * 0.7))
    feet = Pile()
    for s, e in lados:
        feet.tube([(s * 0.03, 0.125, 0.008), (s * 0.03, 0.08, -0.004), (s * 0.03, 0.035, -0.02)], [0.0078, 0.0062, 0.0062], 'White', 'canelaT' + e, 6)
        for x, z in ((0.012, 0.052), (-0.012, 0.052), (0.013, -0.045), (-0.012, -0.045)):
            feet.tube([(s * 0.03, 0.038, -0.02), (s * (0.03 + x * 0.5), 0.009, -0.016 + z * 0.35), (s * (0.03 + x), 0.0062, -0.014 + z * 0.8), (s * (0.03 + x * 1.2), 0.0012, -0.014 + z)], [0.0058, 0.0066, 0.0055, 0.0014], 'White', 'pataT' + e, 5)
    f.layer(feet, lambda p, n: tinge(flat(p, (104, 136, 170)), (52, 70, 96), np.maximum(line(np.sin(p[:, 1] * 600), 0.3) * (p[:, 1] > 0.02), ramp(0.005, 0.003, p[:, 1])) * 0.6), 1.3, 0.4)
    f.olho((0.0385, 0.246, 0.153), 0.0112, (1, 0.06, 0.35), ((70, 40, 24), (24, 16, 12)), 0.55, (20, 50, 120), (60, 134, 226), open_=125, share=0.8, shine=0.26)


f.esculpe(make)
tuck = np.stack([unit(vec(-0.13, -0.03, -1)), unit(vec(0.62, 0.78, 0)), vec(0, 0, 0)], axis=1)
tuck[:, 1] = unit(tuck[:, 1] - tuck[:, 0] * (tuck[:, 0] @ tuck[:, 1]))
tuck[:, 2] = np.cross(tuck[:, 0], tuck[:, 1])
fold = angles(tuck)


def asas(one, two=(0, 0, 0), three=(0, 0, 0)):
    out = {}
    for name, e in (('asa1', one), ('asa2', two), ('asa3', three)): out[name + 'D'], out[name + 'E'] = tuple(e), (e[0], -e[1], -e[2])
    return out


closed = asas(fold, (0, 6, 0), (0, 8, 0))
perch = {**closed, 'corpo': (-42, 0, 0), 'pescoco': (14, 0, 0), 'cabeca': (30, 0, 0), 'cauda1': (-16, 0, 0)}
stand = Pose((0, -0.02, 0.0), perch, dict(TE=(0, 0, 0.02), TD=(0, 0, 0.02)))


def olha(t, spots):
    yaw = 0.0
    for start, value in spots: yaw += (value - yaw) * ease(min(1.0, max(0.0, (t - start) / 0.03)))
    return yaw


def parado(t):
    b, yaw = onda(t, 3), olha(t, ((0.1, 52), (0.28, 30), (0.42, -48), (0.66, -20), (0.8, 0)))
    roll = olha(t, ((0.28, 26), (0.42, 0), (0.66, -24), (0.8, 0)))
    return com(Pose((0, -0.02 + 0.001 * b, 0), perch, stand.feet), corpo=(-42 - b, 0, 0), pescoco=(14, yaw * 0.4, 0), cabeca=(30, yaw * 0.6, roll), cauda1=(-16 + 14 * max(0, onda(t, 4)) * (t > 0.78), 0, 0), **piscada(f, t, (0.12, 0.45, 0.82), 0.018))


f.clip('parado', 4.5, [parado(i / 72) for i in range(72)], True)


def salta(stride, count, high, lean, seconds):
    out = []
    for i in range(count):
        t = i / count
        shift, roll = passo(t, 0.5, stride, 0.03 + high, 30)
        air = max(0, math.sin(math.pi * (t - 0.5) * 2)) if t > 0.5 else 0
        dip = math.sin(math.pi * t * 2) if t < 0.5 else 0
        pose = com(Pose((0, -0.02 + high * air - 0.014 * dip, 0), perch, dict(TE=shift + (0, 0, 0.02), TD=shift + (0, 0, 0.02)), pitch=dict(TE=roll, TD=roll)), corpo=(-42 + lean + 6 * air, 0, 0), pescoco=(14 - 5 * air, 0, 0), cabeca=(30 - lean * 0.9, 0, 0), cauda1=(-16 + 14 * air, 0, 0))
        out.append(pose)
    return out


f.clip('andar', 0.2 / 0.6, salta(0.2, 20, 0.03, 4, 0.33), True, 0.2)
f.clip('correr', 0.55 / 2.2, salta(0.55, 18, 0.06, 18, 0.25), True, 0.55)


def comer(t):
    peck = max(0, 1 - abs(t - 0.2) / 0.14)
    toss = max(0, 1 - abs(t - 0.52) / 0.16)
    gulp = onda(t, 9) * (0.42 < t < 0.68)
    peck, toss = ease(peck), ease(toss)
    return com(Pose((0, -0.02 - 0.02 * peck, 0), perch, stand.feet), corpo=(-42 + 52 * peck - 4 * toss, 0, 0), pescoco=(14 + 26 * peck - 26 * toss, 0, 0), cabeca=(30 + 22 * peck - 52 * toss, 0, 0), mandibula=(14 * peck + toss * (13 + 11 * gulp), 0, 0), cauda1=(-16 + 20 * peck, 0, 0), **piscada(f, t, (0.55,), 0.05))


f.clip('comer', 2.0, f.deita([comer(i / 50) for i in range(50)]), True)


def descansar(t):
    b = onda(t, 2)
    return com(Pose((0, -0.062 + 0.002 * b, 0.0), perch, stand.feet), corpo=(-30 - b, 0, 0), pescoco=(8, 74, 0), cabeca=(14, 82, 0), cauda1=(-22, 0, 0), **f.pisca(0.97))


f.clip('descansar', 5.0, f.deita([descansar(i / 36) for i in range(36)]), True)
legs_up = dict(pernaTE=(84, 0, 0), canelaTE=(-20, 0, 0), pataTE=(70, 0, 0), pernaTD=(84, 0, 0), canelaTD=(-20, 0, 0), pataTD=(70, 0, 0))


def voar(t):
    beat = min(1.0, t / 0.68)
    w = beat * 4
    power = 1.0 if t < 0.6 else max(0.0, 1 - (t - 0.6) / 0.1)
    a, late = math.cos(math.tau * w) * power, math.cos(math.tau * (w - 0.14)) * power
    glide = 1 - power
    wings = asas((-8 * math.sin(math.tau * w) * power, 4, 46 * a + 6 + 2 * glide), (0, 6 * max(0, a) * 2, 16 * late + 2), (0, 8, 24 * late - 2 * glide))
    return Pose((0, -0.022 * a, 0), {**wings, **legs_up, 'corpo': (-5 + 3 * a, 0, 0), 'pescoco': (2 - 2 * a, 0, 0), 'cabeca': (4 - a, 0, 0), 'cauda1': (4 * a, 0, 0)}, limp=1.0)


f.clip('voar', 1.15, [voar(i / 64) for i in range(64)], True, 9.2)
plana = Pose((0, 0.05, -0.02), {**asas((0, 4, 14), (0, 0, 6), (0, 4, 4)), **legs_up, 'corpo': (-12, 0, 0)}, limp=1.0)
freia = Pose((0, 0.05, -0.02), {**asas((-34, -18, 36), (0, -6, 8), (0, -4, 8)), 'corpo': (-62, 0, 0), 'pescoco': (18, 0, 0), 'cabeca': (40, 0, 0), 'cauda1': (-34, 0, 0), 'pernaTE': (-10, 0, 0), 'pernaTD': (-10, 0, 0)}, limp=1.0)
bate = com(freia, **asas((-20, 20, -30), (0, 0, -10), (0, 0, -16)))
toca = Pose((0, -0.05, 0), {**asas((-10, 10, 42), (0, 10, 0), (0, 14, 0)), 'corpo': (-34, 0, 0), 'pescoco': (14, 0, 0), 'cabeca': (24, 0, 0), 'cauda1': (-4, 0, 0)}, stand.feet)
f.clip('pousar', 1.0, keyed([(0, plana), (0.2, freia, quick), (0.34, bate), (0.46, freia), (0.58, bate), (0.7, toca), (1.0, stand)], 1.0, 40))


def avisar(t):
    k = (t * 3) % 1
    up = ease(min(1, k / 0.25)) - ease(max(0, (k - 0.6) / 0.4))
    clack = onda(t, 15) * up
    return com(Pose((0, -0.02, 0), perch, stand.feet), corpo=(-42 - 8 * up, 0, 0), pescoco=(14 - 22 * up, 0, 0), cabeca=(30 - 46 * up, 10 * onda(t), 0), mandibula=(up * (16 + 12 * clack), 0, 0), cauda1=(-16 + 24 * up, 0, 0), **f.pisca(0.4 * up))


f.clip('avisar', 2.1, [avisar(i / 63) for i in range(63)], True)
solta_ = dict(pernaTE=(20, 0, 10), pernaTD=(-14, 0, -8), canelaTE=(30, 0, 0), canelaTD=(50, 0, 0), pataTE=(40, 0, 0), pataTD=(30, 0, 0), pescoco=(-14, 20, 0), cabeca=(-20, 30, 0), mandibula=(12, 0, 0), **f.pisca(1))
costas = f.chao(Pose((0, 0.05, 0), {**asas((0, 10, 8), (0, 10, -6), (0, 10, -8)), **solta_}, None, (0, 0, 176), limp=1.0), 0.004)
tomba = Pose((0, 0.0, 0), {**asas((-20, 20, 40), (0, 0, 10), (0, 0, 10)), **solta_}, None, (-30, 0, 60), limp=1.0)
f.clip('morrer', 1.1, keyed([(0, stand), (0.3, tomba, quick), (0.55, costas, heavy), (0.66, f.chao(com(costas, **asas((0, 10, 20), (0, 10, 4), (0, 10, 6))), 0.004)), (0.82, costas), (1.1, costas)], 1.1, 30))

if __name__ == '__main__': f.fim((0, 0.29, 0.13), 0.17, gap=0.5)
