from AUDIO_sons_web_gruta import *
from AUDIO_sons_web_laminas import swoop, clash

thumps = (0.07, 1.68, 1.95, 3.12, 4.52, 4.83, 5.1, 5.68, 7.0, 7.2, 8.82)


def plated(k, pitch=1.0, length=0.3):
    return high(hit('fsd_121678', thumps[k % 11], length, pitch), 110)


def pans(k, pitch=0.8):
    key, a, b = (('fsd_80132', 2.7, 3.5), ('fsd_80135', 4.86, 5.6), ('fsd_80135', 0.46, 1.4), ('fsd_80128', 0.18, 1.0), ('fsd_80132', 2.02, 2.6))[k % 5]
    return high(web(key, a, b, pitch, 0, 0.2), 160)


@sound('HollowStep')
def hollow_step():
    out = []
    for k in range(6):
        x = blank(0.55)
        p = (1.0, 0.93, 1.06, 0.97, 1.1, 0.9)[k]
        put(x, plated((k * 3 + 1) % 5, 0.95 * p, 0.14), 0, 0.8)
        put(x, high(clang(k, 1.35 * p, 0.25), 600), 0.002, 0.4)
        put(x, high(clash(k, 0.16, 0.9 * p), 900), 0.03, 0.16)
        put(x, unit(take('StepHard', k)), 0.004, 0.5)
        put(x, mail(k * 2, 1.0, 0.26), 0.02, 0.55)
        put(x, high(clang(k + 3, 1.8 * p, 0.12), 900), 0.1 + 0.008 * k, 0.2)
        out.append(x)
    save('HollowStep', out, level=0.2, fade=0.15)


@sound('HollowSwing')
def hollow_swing():
    out = []
    for k in range(4):
        x = blank(0.75)
        put(x, swoop(k, 0.5, (0.85, 0.78, 0.9, 0.74)[k], 0.42, 170), 0, 1.0)
        put(x, rises(high(web('fsd_267547', 1.0, 2.0, (0.8, 0.9, 0.75, 0.85)[k]), 1000)[:n(0.7)], (0, 0), (0.25, 1), (1, 0)), 0.05, 0.16)
        put(x, plated(k * 2, 1.2, 0.16), 0.02, 0.22)
        put(x, mail(k * 3 + 1, 1.0, 0.25), 0.04, 0.28)
        out.append(x)
    save('HollowSwing', out, level=0.23, fade=0.2)


@sound('HollowShield')
def hollow_shield():
    out = []
    for k in range(4):
        x = blank(1.0)
        put(x, clang(k + 2, (0.85, 0.78, 0.9, 0.82)[k], 0.7), 0, 0.8)
        put(x, clash(k + 1, 0.4, 0.8), 0, 0.55)
        put(x, hit('fsd_369094', 0.06, 0.6, (0.75, 0.7, 0.8, 0.72)[k]), 0, 0.5)
        put(x, thud(0.25, (120, 112, 128, 116)[k], 0.045), 0, 0.7)
        put(x, mail(k * 4, 1.0, 0.25), 0.06, 0.2)
        out.append(drive(unit(x), 1.6))
    save('HollowShield', out, level=0.28, fade=0.35)


@sound('HollowFall')
def hollow_fall():
    out = []
    for k in range(3):
        x = blank(2.6)
        breath = low(high(web('fsd_389998', 0.4, 1.7, 0.75, 0.4), 250), 3200)
        put(x, rises(hollow(breath, 0.8)[:n(1.4)], (0, 0), (0.15, 1), (1, 0)), 0, 0.3)
        put(x, rises(reverse(glass(1.1, 1.3)) * np.linspace(1, 0.1, n(1.1)), (0, 0), (0.1, 1), (1, 0)), 0, 0.14)
        at = 0.12
        for i in range(10):
            piece = (pans, plated, lambda j, p: clang(j, p, 0.5))[(i + k) % 3]
            put(x, piece(i * 2 + k, A.rng.uniform(0.75, 1.05) if i else 0.7), at, (1.0 if i < 3 else 0.75) * np.exp(-max(0, at - 0.45) / 0.8) * A.rng.uniform(0.6, 1))
            at += A.rng.uniform(0.05, 0.13) + 0.028 * i
        put(x, thud(0.35, 78, 0.07), 0.18, 0.7)
        put(x, mail(k, 0.7, 0.5), 0.3, 0.4)
        for i in range(6): put(x, high(hit('fsd_340533', drums[i * 2 + k % 2], 0.12, 2.2 + 0.1 * i), 700), 1.25 + 0.42 * (1 - 0.72 ** i), 0.2 * 0.8 ** i)
        out.append(drive(unit(x), 1.5))
    save('HollowFall', out, level=0.27, fade=0.6)


@sound('HollowCall')
def hollow_call():
    out = []
    for k in range(2):
        length = 3.0
        x = blank(length)
        note = web(('fsd_374259', 'fsd_374256')[k], 0.0, 4.2, (1.12, 0.84)[k], 0, 0.3)
        note = tight(note, 0.12, 0.01)
        first = trim(note, 0.75, 0.12)
        put(x, drive(first, 3.0), 0.0, 0.75)
        rise = trim(tight(web(('fsd_374259', 'fsd_374256')[k], 0.0, 4.2, (1.12, 0.84)[k] * 1.4983, 0, 0.3), 0.12, 0.01), 2.0, 0.9)
        put(x, drive(rise, 3.4), 0.72, 1.0)
        put(x, rises(hollow(high(rise, 200), 0.7)[:n(2.1)], (0, 0), (0.1, 1), (1, 0)), 0.74, 0.35)
        put(x, rises(low(high(web('fsd_395397', 1.0, 3.4, 0.9), 400), 5000)[:n(2.4)], (0, 0), (0.3, 1), (1, 0)), 0.3, 0.1)
        put(x, mail(k, 0.8, 0.4), 0.0, 0.12)
        out.append(vast(unit(x), 2.6, 0.32, 2200, 0.33, 0.24)[:n(5.0)])
    save('HollowCall', out, level=0.29, fade=1.4)


creaks = ((0.65, 0.78), (1.3, 1.46), (1.76, 1.92), (2.72, 2.88), (3.54, 3.7), (4.26, 4.42), (4.55, 4.7), (4.8, 4.96), (5.36, 5.5))


@sound('BowDraw')
def bow_draw():
    out = []
    for k in range(3):
        x = blank(0.95)
        for i in range(5):
            a, b = creaks[(i + k * 2) % 9]
            put(x, rises(low(high(web('fsd_127555', a, b, 0.52 + 0.05 * i), 160), 2600), (0, 0), (0.3, 1), (1, 0)), 0.04 + 0.13 * i + 0.02 * (i % 2), 0.14 + 0.05 * i)
        put(x, rises(high(web('fsd_145034', (3.45, 3.95, 0.4)[k], (4.05, 4.45, 0.92)[k], 0.7), 250)[:n(0.85)], (0, 0), (0.7, 1), (1, 0)), 0.04, 1.0)
        put(x, squeak(k, 0.7)[:n(0.5)], 0.3, 0.35)
        for i in range(3): put(x, high(hit('fsd_352181', (0.38, 1.18, 0.46)[i], 0.06, 1.1), 250), 0.12 + 0.24 * i, 0.3)
        out.append(x)
    save('BowDraw', out, level=0.16, fade=0.12)


flies = ((0.88, 1.12), (1.22, 1.5), (1.48, 1.74), (2.0, 2.24), (2.24, 2.5))


@sound('BowShot')
def bow_shot():
    out = []
    for k in range(4):
        x = blank(0.75)
        put(x, tight(unit(take('ShootBow', k)), 0.3, 0.002), 0, 0.9)
        put(x, shape(tight(web('fsd_72208', 1.0, 1.5, (0.95, 1.05, 0.9, 1.0)[k]), 0.3, 0.001), ((0, 1), (0.3, 0.4), (1, 0))), 0, 0.4)
        a, b = flies[k]
        put(x, rises(web('fsd_394004', a, b, (0.75, 0.8, 0.7, 0.78)[k], 0.4), (0, 0.3), (0.35, 1), (1, 0)), 0.02, 0.6)
        put(x, thud(0.12, 170, 0.02), 0, 0.35)
        out.append(drive(unit(x), 1.4))
    save('BowShot', out, level=0.26, fade=0.2)


@sound('DrawbridgeMove')
def drawbridge_move():
    x = blank(8.0)
    start = web('fsd_197436', 0.28, 4.3, 0.9, 0, 0.5)
    ending = web('fsd_197436', 7.3, 11.6, 0.9, 0, 0.5)
    k = n(0.4)
    ending[:k] *= np.linspace(0, 1, k)
    put(x, start, 0, 0.9)
    put(x, ending, 3.95, 1.0)
    put(x, rises(links(4.6, 24, (0.45, 0.65), 2), (0, 0.4), (0.1, 1), (0.9, 1), (1, 0)), 0.1, 0.3)
    for i in range(4): put(x, squeak(i, 0.36), 0.6 + 1.1 * i, 0.3)
    put(x, boom(3, 0.42, 1.4, 1400), 5.72, 1.1)
    put(x, thud(1.0, 48, 0.2), 5.72, 0.9)
    put(x, clang(2, 0.5, 0.9), 5.74, 0.4)
    save('DrawbridgeMove', room(drive(unit(x), 1.6), 1.6, 0.14, 2200)[:n(8.4)], level=0.29, fade=1.4)


@sound('CastleBell')
def castle_bell():
    out = []
    for k in range(2):
        x = blank(7.0)
        p = 0.62
        put(x, trim(web('fsd_144495', 0.0, 6.0, p), 6.6, 5.0), 0, 1.0)
        put(x, trim(web('fsd_144493', 0.0, 6.0, p * 0.8), 6.6, 5.0), 0, 0.6)
        put(x, trim(web('fsd_160689', 1.2, 5.5, p * 1.6), 5.0, 4.0), 0, (0.4, 0.25)[k])
        put(x, high(clang(k * 2 + 1, 0.9, 0.3), 500), 0, (0.12, 0.2)[k])
        out.append(vast(unit(x), 4.2, 0.45, 2600, 0.42, 0.3)[:n(8.6)])
    save('CastleBell', out, level=0.27, fade=3.0)


@sound('StalactiteFall')
def stalactite_fall():
    out = []
    for k in range(4):
        x = blank(2.8)
        put(x, thud(1.0, (44, 40, 47, 42)[k], 0.2), 0, 1.0)
        put(x, boom(k * 2, (0.42, 0.38, 0.45, 0.4)[k], 1.4, 2200), 0, 1.0)
        put(x, high(hit('fsd_93959', blocks[(k * 3 + 1) % 10], 0.6, 0.75), 200), 0.004, 0.7)
        put(x, shards(k, 0.6), 0.0, 0.4)
        put(x, high(hit('fsd_352181', (2.66, 3.58)[k % 2], 0.6, 0.55), 90), 0, 0.5)
        put(x, scatter(2.6, rubble(), 24, 0.4, (0.6, 1.3), (0.15, 0.6), 0.05, 0.5), 0, 0.85)
        put(x, scatter(2.6, grit() + [shards(i, 1.2) for i in range(6)], 40, 0.55, (0.7, 1.5), (0.08, 0.35), 0.08), 0, 0.6)
        out.append(shape(drive(unit(high(x, 28)), 3.0), ((0, 1), (0.4, 0.7), (1, 0))))
    save('StalactiteFall', out, level=0.38, fade=0.8)


@sound('LiftMotor')
def lift_motor():
    length = 9.0
    size = length + 1.2
    x = power(high(fill(web('wc_WWS_Crane', 32, 50, 0.9), size), 45))
    x += power(low(fill(web('fsd_176037', 4.0, 12.0, 0.8), size), 700)) * 0.4
    rattle = blank(size)
    step = length / 40
    for i in range(int(size / step)): put(rattle, high(web('fsd_171510', 4.0 + 0.157 * (i % 40), 4.12 + 0.157 * (i % 40), 0.75, 0, 0.03), 250), i * step, A.rng.uniform(0.6, 1))
    x += power(rattle) * 0.28
    for i in range(3): put(x, squeak(i, 0.5) * 0.9, 1.2 + 2.7 * i, 1.0)
    save('LiftMotor', seamless(drive(unit(x), 1.2), 1.2), loop=True, level=0.24)
