import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import thud, click
from AUDIO_sons_mundo import unit, wander
from AUDIO_sons_vozes import cut, throat, beast, wetness, layered

m, k = 'Monster_growls', 'Monster_growls_2'


def dupla(a, b, gap=0.05, second=0.75):
    out = blank(max(len(a), len(b) + n(gap)) / rate + 0.02)
    put(out, unit(a), 0, 1.0)
    put(out, unit(b), gap, second)
    return out


@sound('TwinGrowl')
def twin_growl():
    out = [dupla(throat(cut(m, 3.6, 4.79, 1.0), 0.3, 0.4, 2), throat(cut(m, 16.1, 17.3, 1.46), 0.45, 0.5, 2)), dupla(throat(cut(m, 40.31, 41.5, 1.05), 0.3, 0.4, 2), throat(cut(k, 0.42, 1.5, 1.4), 0.45, 0.5, 2), 0.09), dupla(throat(cut(k, 16.81, 18.0, 0.98), 0.3, 0.4, 2), throat(cut(m, 30.85, 31.9, 1.5), 0.45, 0.5, 2), 0.03)]
    save('TwinGrowl', out, level=0.25, fade=0.15)


@sound('TwinBite')
def twin_bite():
    out = []
    for i, (a, b, p) in enumerate(((27.18, 27.52, 1.3), (6.81, 7.2, 1.42), (9.58, 9.98, 1.25))):
        x = np.pad(tight(throat(cut(m, a, b, p, 0.4), 0.4, 0.6, 3)), (0, n(0.16)))
        put(x, click(1500 - 160 * i, 0.007, 0.8, 0.08), 0.15, 0.9)
        put(x, click(980 + 90 * i, 0.012, 0.6, 0.1), 0.153, 0.7)
        put(x, take('EnemyAttack', i), 0.13, 0.45)
        out.append(x)
    save('TwinBite', out, level=0.27, fade=0.05)


@sound('TwinHowl')
def twin_howl():
    out = []
    for (a, b), p in (((0.18, 6.0), 1.05), ((7.89, 13.9), 1.12)):
        x = cut('Man_howls_like_wolf', a, b, p)
        x = band(x, 180, 5200)
        y = cut('Man_howls_like_wolf', 16.9, 16.9 + (b - a) * 0.8, p * 1.24, -0.12)
        z = np.zeros(max(len(x), len(y) + n(0.7)))
        put(z, unit(x), 0, 1.0)
        put(z, unit(band(y, 260, 4200)), 0.7, 0.5)
        out.append(room(z, 2.2, 0.32, 1900)[:n(5.6)])
    save('TwinHowl', out, level=0.25, fade=1.2)


@sound('TwinYelp')
def twin_yelp():
    out = []
    for i, p in enumerate((1.0, 1.12, 0.92)):
        length = 0.42
        f = curve([(0, 520), (0.05, 1180), (0.16, 860), (0.42, 430)], length) * p * wander(length, 30, 0.12, 0.88)
        x = sum(np.sin(2 * np.pi * np.cumsum(f * h) / rate) * g for h, g in ((1, 1), (2, 0.55), (3, 0.3), (4, 0.16)))
        x = x * curve([(0, 0), (0.02, 1), (0.2, 0.6), (0.42, 0)], length)
        x = drive(unit(x + band(white(length), 700, 4200) * 0.16 * np.abs(x)), 1.8)
        put(x, unit(throat(cut(m, 6.85, 7.1, 1.7, 0.5), 0.5, 0.5, 2)), 0.02, 0.45)
        out.append(x)
    save('TwinYelp', out, level=0.22, fade=0.1)


def bramido(length, base, bend, rasp, seed):
    f = curve([(0, base * 0.72), (length * 0.14, base), (length * 0.55, base * bend), (length, base * 0.6)], length) * wander(length, 9, 0.05, 0.975)
    x = saw(f, 2, 0.006)
    formed = band(x, 260, 620) * 1.0 + band(x, 780, 1350) * 0.7 + band(x, 1900, 2900) * 0.3
    e = curve([(0, 0), (0.09, 1), (length * 0.6, 0.85), (length, 0)], length)
    air = band(white(length), 700, 4200) * rasp
    return (unit(formed) + air * (0.6 + 0.4 * unit(formed))) * e


@sound('ElkBellow')
def elk_bellow():
    out = []
    for i, (base, bend, length) in enumerate(((150, 1.32, 2.1), (138, 1.45, 2.4))):
        x = bramido(length, base, bend, 0.13, i)
        low_ = bramido(length, base * 0.5, bend, 0.05, i)
        whine = curve([(0, 0), (length * 0.4, 0), (length * 0.55, 0.3), (length * 0.9, 0.22), (length, 0)], length)
        g = curve([(0, 620), (length * 0.55, 700), (length * 0.8, 1180), (length, 900)], length) * wander(length, 14, 0.03, 0.985)
        x = drive(unit(x) + unit(low_) * 0.6 + np.sin(2 * np.pi * np.cumsum(g) / rate) * whine, 1.6)
        out.append(room(x, 2.0, 0.3, 2000)[:n(length + 1.2)])
    save('ElkBellow', out, level=0.32, fade=0.8)


@sound('ElkSnort')
def elk_snort():
    out = []
    spots = ((13.71, 14.07, 0.62), (18.69, 19.32, 0.66), (0.33, 0.99, 0.6))
    for i, (a, b, p) in enumerate(spots):
        x = cut('Man_grunts_like_pig', a, b, p)
        y = unit(x) * 0.7 + 0
        length = len(y) / rate
        flutter = 0.55 + 0.45 * np.sign(np.sin(2 * np.pi * (24 + 4 * i) * t(length)[:len(y)]))
        puff = band(white(length)[:len(y)], 260, 3200) * env(length, 0.02, length * 0.35, length * 0.55)[:len(y)] * low(flutter, 160)
        out.append(drive(y + unit(puff) * 0.8, 1.5))
    save('ElkSnort', out, level=0.26, fade=0.1)


def grasnado(length, base, tone):
    f = base * curve([(0, 0.86), (0.03, 1.06), (length * 0.6, 1.0), (length, 0.78)], length) * wander(length, 60, 0.12, 0.94)
    x = saw(f, 3, 0.03)
    rough = 0.6 + 0.4 * np.sin(2 * np.pi * 74 * t(length) + 1.2 * np.sin(2 * np.pi * 31 * t(length)))
    x = band(x, 900 * tone, 1700 * tone) + 0.55 * band(x, 2300 * tone, 3400 * tone) + 0.35 * band(white(length), 1200, 5200)
    return unit(x * rough * curve([(0, 0), (0.018, 1), (length * 0.7, 0.8), (length, 0)], length))


@sound('CrowCaw')
def crow_caw():
    out = []
    for i, (count, base, tone) in enumerate(((1, 330, 1.0), (2, 300, 0.94), (3, 350, 1.08), (2, 280, 0.86), (1, 250, 0.8))):
        x = blank(0.34 * count + 0.12)
        for j in range(count): put(x, grasnado(0.27 + 0.03 * (j == count - 1), base * (1 - 0.03 * j), tone), 0.33 * j, 1 - 0.12 * j)
        out.append(room(drive(x, 1.8), 0.5, 0.1, 3600)[:n(0.34 * count + 0.35)])
    save('CrowCaw', out, level=0.24, fade=0.12)


@sound('CrowFlurry')
def crow_flurry():
    out = []
    for i in range(3):
        length = 1.5
        x = blank(length)
        for j in range(46):
            at = A.rng.random() ** 1.3 * 1.15
            d = A.rng.uniform(0.05, 0.1)
            flap = band(white(d), 180 * A.rng.uniform(0.8, 1.6), 2600) * env(d, 0.012, 0.005, d - 0.02)
            put(x, unit(flap), at, A.rng.uniform(0.25, 0.8) * np.exp(-at * 0.9))
        for j in range(5): put(x, grasnado(A.rng.uniform(0.16, 0.26), A.rng.uniform(290, 420), A.rng.uniform(0.9, 1.15)), A.rng.random() * 0.8, A.rng.uniform(0.25, 0.5))
        out.append(room(x, 0.6, 0.1, 3200)[:n(1.7)])
    save('CrowFlurry', out, level=0.25, fade=0.35)


@sound('SuitBreath')
def suit_breath():
    out = []
    for i in range(4):
        p = [1, 0.92, 1.08, 0.96][i]
        length = 1.9
        x = blank(length)
        inhale = band(white(0.62), 500 * p, 2600) + 0.8 * band(white(0.62), 900 * p, 1250 * p, 3)
        put(x, unit(inhale) * env(0.62, 0.2, 0.2, 0.22, 1.4), 0.0, 0.62)
        put(x, click(620 * p, 0.012, 0.6, 0.09), 0.64, 0.45)
        exhale = band(white(1.0), 160, 1100 * p) + 0.6 * band(white(1.0), 330 * p, 470 * p, 3)
        rattle = low(np.abs(white(1.0)), 34) * 1.6
        put(x, unit(exhale * (0.4 + rattle)) * env(1.0, 0.1, 0.25, 0.65, 1.6), 0.74, 0.9)
        voice = throat(cut(m, 5.42, 6.13, 0.72, 0.1), 0.2, 0.2, 1.4)
        put(x, unit(low(voice, 700)), 0.82, 0.55)
        put(x, wetness(0.8, 7, 0.4), 0.85, 0.5)
        out.append(x)
    save('SuitBreath', out, level=0.2, fade=0.2)


def chiado(length, low_, high_, pressure):
    x = band(white(length), low_, high_) + 0.5 * band(white(length), low_ * 1.9, low_ * 2.4, 3)
    return unit(x) * (0.86 + 0.14 * np.sin(2 * np.pi * pressure * t(length)))


@sound('TankHiss')
def tank_hiss():
    out = []
    for p in (1.0, 1.1):
        x = chiado(1.3, 1700 * p, 9500, 11) * curve([(0, 0), (0.05, 1), (0.8, 0.7), (1.3, 0)], 1.3)
        put(x, click(520 * p, 0.02, 0.6, 0.12), 0, 0.7)
        put(x, ring(0.5, [740 * p, 1130 * p, 1790 * p], 0.12), 0, 0.25)
        out.append(x)
    save('TankHiss', out, level=0.21, fade=0.25)


@sound('TankSpray')
def tank_spray():
    out = []
    for p in (1.0, 0.94):
        length = 2.0
        x = chiado(length, 700 * p, 7200, 17) * curve([(0, 0), (0.06, 1), (1.6, 0.92), (2.0, 0)], length)
        x += unit(band(brown(length), 90, 700)) * curve([(0, 0), (0.08, 0.5), (1.6, 0.45), (2.0, 0)], length)
        x += wetness(length, 80, 0.35) * curve([(0, 0.2), (0.3, 1), (1.7, 1), (2.0, 0)], length)
        put(x, click(430 * p, 0.02, 0.6, 0.12), 0, 0.8)
        out.append(x)
    save('TankSpray', out, level=0.24, fade=0.3)


@sound('TankRupture')
def tank_rupture():
    length = 3.4
    x = blank(length)
    put(x, take('ImpactMetal', 0), 0, 1.0)
    put(x, ring(0.9, [310, 517, 893, 1480], 0.3), 0, 0.8)
    rise = curve([(0, 1300), (3.2, 3100), (3.4, 3200)], length)
    jet = chiado(length, 1500, 10500, 23) * curve([(0, 0), (0.04, 1), (2.9, 0.8), (3.4, 0)], length)
    x += jet * 0.8
    x += np.sin(2 * np.pi * np.cumsum(rise * wander(length, 20, 0.03, 0.985)) / rate) * curve([(0, 0), (0.3, 0.06), (3.0, 0.2), (3.4, 0)], length)
    at, step = 0.35, 0.42
    while at < 3.2:
        beep = np.sin(2 * np.pi * 1860 * t(0.07)) + 0.4 * np.sin(2 * np.pi * 3720 * t(0.07))
        put(x, beep * env(0.07, 0.004, 0.045, 0.02), at, 0.5)
        at += step
        step = max(0.09, step * 0.87)
    save('TankRupture', x, level=0.28, fade=0.2)


@sound('TankBurst')
def tank_burst():
    out = []
    for i in range(2):
        x = blank(2.6)
        put(x, take('Explosion', i), 0, 0.9)
        put(x, thud(0.9, 52, 0.2), 0, 0.9)
        put(x, take('SplashBig', i), 0.05, 0.9)
        put(x, ring(1.1, [226, 391, 702, 1240], 0.4), 0.01, 0.35)
        put(x, chiado(1.6, 900, 8000, 9) * curve([(0, 0), (0.05, 1), (1.6, 0)], 1.6), 0.06, 0.45)
        for j in range(7): put(x, speed(take('ImpactMetal', j), A.rng.uniform(0.8, 1.5)), 0.4 + A.rng.exponential(0.3), 0.25)
        out.append(drive(unit(x), 1.8))
    save('TankBurst', out, level=0.42, fade=0.5)


@sound('BearRoar')
def bear_roar():
    out = []
    for a, b, p, bend in ((19.8, 22.52, 0.72, -0.2), (12.18, 15.4, 0.78, 0.25), (24.0, 27.2, 0.7, 0.2)):
        x = beast(cut(k, a, b, p, bend), 0.75, 0.2)
        size = len(x)
        rumble = unit(band(brown(size / rate + 0.01)[:size], 30, 120)) * np.linspace(1, 0.1, size)
        out.append(drive(unit(x) + rumble * 0.35, 1.5))
    save('BearRoar', out, level=0.4, fade=0.6)


@sound('BearHuff')
def bear_huff():
    out = []
    for i, (a, b, p) in enumerate(((3.6, 4.5, 0.62), (16.1, 17.0, 0.66), (40.31, 41.2, 0.64), (30.85, 31.7, 0.6))):
        x = throat(cut(m, a, b, p), 0.4, 0.25, 1.8)
        length = len(x) / rate
        puff = band(white(length + 0.01)[:len(x)], 150, 1500) * env(length + 0.01, 0.06, 0.1, length - 0.18, 1.6)[:len(x)]
        out.append(room(unit(x) + unit(puff) * 0.55, 0.5, 0.1, 1800)[:len(x) + n(0.2)])
    save('BearHuff', out, level=0.28, fade=0.25)


@sound('BearStep')
def bear_step():
    out = []
    for i in range(4):
        p = [1, 0.92, 1.07, 0.96][i]
        x = blank(0.6)
        put(x, thud(0.5, 48 * p, 0.09), 0, 1.0)
        put(x, unit(low(speed(take('ImpactDirt', i), 0.6), 900)), 0.0, 0.5)
        put(x, click(1900 * p, 0.004, 0.5, 0.05), 0.05, 0.12)
        put(x, click(2300 * p, 0.004, 0.5, 0.05), 0.07, 0.1)
        out.append(x)
    save('BearStep', out, level=0.32, fade=0.15)
