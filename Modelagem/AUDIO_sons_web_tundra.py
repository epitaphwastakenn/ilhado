from AUDIO_sons_web import *

grizzly = 'GrizzlyBearVocalizations20160520Android1'
grizzlies = 'grizzlyC20160626SM303143'
bison = 'MM8K2005918Bison'


def chest(x, amount=0.5, reach=170):
    sub = speed(x, 0.5)[:len(x)]
    sub = np.pad(sub, (0, len(x) - len(sub))) * swell(x, 8)
    return unit(x) + unit(low(sub, reach)) * amount


@sound('BearRoar')
def bear_roar():
    out = []
    for a, b, p, c in ((66.15, 69.6, 0.9, 84.0), (16.3, 19.95, 0.92, 88.95), (42.6, 46.6, 1.0, 64.55)):
        x = even(web(grizzly, a, b, p, 0.18, 0.5), 0.5)
        huff = web(grizzly, c, c + 0.95, 0.72)
        x = tight(x, 0.4)
        y = stack((drive(chest(x, 0.7), 2.2), 0, 1.0), (unit(high(huff, 120)), 0, 0.4))
        out.append(shape(y, ((0, 0.8), (0.06, 1), (0.75, 0.9), (1, 0.1))))
    save('BearRoar', out, level=0.4, fade=0.5)


@sound('BearHuff')
def bear_huff():
    out = []
    for a, b, p in ((26.05, 28.0, 1.12), (64.5, 66.1, 0.95), (54.45, 56.3, 1.05), (81.0, 82.3, 0.85)):
        out.append(chest(even(high(web(grizzly, a, b, p, 0, 0.3), 55), 0.35), 0.3))
    save('BearHuff', out, level=0.28, fade=0.3)


@sound('TwinHowl')
def twin_howl():
    m = 'YELLWolves20160111T20ms2'
    out = []
    for (a, b), (c, d) in (((65.6, 71.0), (75.3, 80.0)), ((75.2, 80.9), (31.5, 36.6))):
        x = high(tidy(m, a, b, (59.5, 62.5), 0.93, pitch=1.0, bend=0.1, fade=1.2), 170)
        y = high(tidy(m, c, d, (59.5, 62.5), 0.93, pitch=0.84, fade=1.2), 150)
        out.append(shape(stack((unit(x), 0, 1.0), (unit(y), 0.55, 0.42)), ((0, 0), (0.07, 1), (1, 1))))
    save('TwinHowl', out, level=0.25, fade=1.2)


@sound('ElkBellow')
def elk_bellow():
    out = []
    for key, a, b, quiet, c, d in (('ElkBullandCows', 118.35, 121.25, (124.0, 127.0), 6.15, 7.4), ('ElkChorus', 72.85, 75.85, (79.0, 81.5), 9.55, 10.8)):
        x = tidy(key, a, b, quiet, 0.92, pitch=0.8, fade=0.2)
        under = tidy(key, a, b, quiet, 0.92, pitch=0.5, fade=0.4)[:len(x)]
        under[-n(0.35):] *= np.linspace(1, 0, n(0.35))
        groan = web(bison, c, d, 0.75, 0.3, 0.4)
        y = stack((unit(high(x, 150)), 0, 1.0), (unit(under), 0, 0.5), (unit(groan), 0.05, 0.75))
        out.append(room(drive(unit(y), 1.4), 1.2, 0.14, 2600)[:len(y) + n(0.5)])
    save('ElkBellow', out, level=0.32, fade=0.6)


teeth = (3.62, 4.12, 4.85, 5.33, 6.1)


@sound('TwinGrowl')
def twin_growl():
    out = []
    for a, b, p, c, d, q in ((3.55, 4.85, 0.82, 14.75, 15.7, 0.95), (6.35, 7.35, 0.78, 16.15, 17.2, 1.05), (8.9, 10.2, 0.86, 8.0, 9.4, 1.0)):
        x = even(high(web('fsd_121565', a, b, p, 0.1, 0.2), 60), 0.4)
        y = high(web('fsd_262520', c, d, q, 0, 0.2), 130)
        out.append(shape(stack((drive(chest(x, 0.4), 1.6), 0, 1.0), (unit(y), 0.09, 0.55)), ((0, 0.4), (0.12, 1), (0.8, 0.9), (1, 0)))[:n(1.45)])
    save('TwinGrowl', out, level=0.25, fade=0.2)


@sound('TwinBite')
def twin_bite():
    out = []
    for k, (key, a, p) in enumerate((('fsd_332173', 7.57, 0.82), ('fsd_157322', 2.05, 0.85), ('fsd_332173', 12.12, 0.76))):
        x = blank(0.48)
        put(x, high(hit(key, a, 0.17, p, 0.2), 90), 0, 1.0)
        put(x, high(web('fsd_262520', (2.2, 11.3, 23.0)[k], (2.5, 11.6, 23.3)[k], 0.9), 120), 0, 0.5)
        put(x, high(hit(grizzly, teeth[k + 1], 0.12, 1.1, 0.4), 400), 0.2, 1.3)
        out.append(drive(unit(x), 1.6))
    save('TwinBite', out, level=0.27, fade=0.08)


@sound('TwinYelp')
def twin_yelp():
    out = []
    for key, a, b, p in (('fsd_163280', 0.08, 0.52, 0.78), ('fsd_72579', 2.84, 3.12, 0.8), ('fsd_160474', 7.15, 7.5, 0.85)):
        x = high(web(key, a, b, p, 0.35, 0.08), 250)
        out.append(tight(shape(unit(x), ((0, 0.6), (0.1, 1), (0.6, 0.9), (1, 0))), 0.15))
    save('TwinYelp', out, level=0.22, fade=0.1)


@sound('ElkSnort')
def elk_snort():
    out = []
    for key, a, b, p in (('fsd_32043', 1.15, 1.85, 0.74), ('fsd_397236', 0.4, 0.86, 0.6), ('fsd_392307', 0.93, 1.5, 0.66)):
        x = high(web(key, a, b, p, 0, 0.15), 70)
        out.append(tight(drive(unit(x) + 0.5 * unit(low(x, 420)), 1.5), 0.35))
    save('ElkSnort', out, level=0.26, fade=0.15)


@sound('BearStep')
def bear_step():
    out = []
    for k in range(4):
        x = blank(0.6)
        put(x, low(hit('fsd_93959', (1.06, 4.82, 8.12, 12.7)[k], 0.5, 0.42), 420), 0, 1.0)
        put(x, low(hit('fsd_369981', (0.45, 7.02, 13.08, 18.72)[k], 0.3, 0.6), 1600), 0, 0.4)
        put(x, thud(0.35, (48, 44, 52, 46)[k], 0.08), 0, 0.7)
        put(x, shape(high(web('fsd_164747', (15.5, 19.1, 20.6, 23.1)[k], (15.75, 19.35, 20.85, 23.35)[k], 0.8), 900), ((0, 0), (0.2, 1), (1, 0))), 0.05, 0.16)
        out.append(x)
    save('BearStep', out, level=0.32, fade=0.15)


calls = (('fsd_219599', 3.5, 0.3, (8.0, 9.5), 0.86), ('fsd_328846', 11.35, 0.36, (17.5, 19.0), 0.9), ('fsd_241754', 7.05, 0.4, (10.2, 11.8), 0.95), ('fsd_219599', 14.05, 0.3, (8.0, 9.5), 0.78), ('fsd_328846', 13.3, 0.36, (17.5, 19.0), 0.8), ('fsd_241754', 1.5, 0.45, (10.2, 11.8), 0.84))


def caw(k, pitch=1.0):
    key, a, length, quiet, p = calls[k % len(calls)]
    x = high(tidy(key, a, a + length, quiet, 0.92, pitch=p * pitch, fade=0.06), 350)
    return tight(drive(unit(x), 1.7), 0.3, 0.004)


@sound('CrowCaw')
def crow_caw():
    out = []
    for i, order in enumerate(((0,), (1, 4), (2, 5), (3, 0, 3), (5,))):
        x = blank(0.4 * len(order) + 0.12)
        for j, k in enumerate(order): put(x, caw(k, 1 - 0.03 * j), 0.38 * j, 1 - 0.12 * j)
        out.append(x)
    save('CrowCaw', out, level=0.24, fade=0.12)


@sound('CrowFlurry')
def crow_flurry():
    out = []
    beats = [hit('fsd_330585', a, 0.22, 1.1, 0.15) for a in (0.12, 1.24, 2.38, 3.48, 4.48)]
    for i in range(3):
        x = blank(1.75)
        put(x, shape(high(web('fsd_388973', (4.97, 0.72, 5.3)[i], (6.6, 2.2, 6.9)[i], (1.05, 0.95, 1.2)[i], 0, 0.5), 90), ((0, 0.7), (0.1, 1), (0.6, 0.7), (1, 0))), 0, 1.0)
        for j in range(20): put(x, beats[A.rng.integers(5)], A.rng.random() ** 1.3 * 1.3, A.rng.uniform(0.15, 0.5))
        for j in range(4): put(x, caw(A.rng.integers(6), A.rng.uniform(0.95, 1.2)), A.rng.random() * 1.0, A.rng.uniform(0.2, 0.42))
        out.append(x)
    save('CrowFlurry', out, level=0.25, fade=0.4)


gurgles = (0.55, 1.4, 2.8, 3.3, 4.45, 5.95, 7.9, 8.65, 9.35, 10.75)


@sound('SuitBreath')
def suit_breath():
    out = []
    for i in range(4):
        x = blank(2.0)
        a, c = ((0.27, 1.62), (3.1, 4.35), (5.85, 7.05), (0.27, 4.35))[i]
        p = (0.95, 0.88, 1.0, 0.82)[i]
        put(x, shape(high(web('fsd_426229', a, a + 0.85, p, 0, 0.15), 160), ((0, 0.2), (0.3, 1), (1, 0.2))), 0, 1.0)
        put(x, shape(web('fsd_49729', 0.05, 0.9, 0.85), ((0, 0), (0.2, 1), (1, 0))), 0, 0.8)
        put(x, hit('fsd_249159', 5.15, 0.05, 0.8), 0.93, 0.18)
        put(x, shape(web('fsd_426229', c, c + 0.95, p * 0.85, 0, 0.2), ((0, 0.3), (0.2, 1), (1, 0))), 0.98, 1.0)
        put(x, shape(low(web('fsd_171396', (1.55, 4.3, 7.4, 11.0)[i], (1.75, 4.45, 7.65, 11.2)[i], 0.6), 900), ((0, 0), (0.3, 1), (1, 0))), 1.05, 0.35)
        for j in range(4): put(x, low(hit('fsd_162892', gurgles[(i * 3 + j * 2) % 10], 0.13, 0.8), 1500), 1.02 + 0.17 * j + A.rng.uniform(0, 0.06), 0.22)
        out.append(unit(low(x, 4200)) + 0.4 * unit(band(x, 380, 900)))
    save('SuitBreath', out, level=0.2, fade=0.25)


@sound('TankHiss')
def tank_hiss():
    out = []
    for key, a, b, p in (('fsd_155516', 10.75, 12.1, 0.95), ('fsd_406089', 0.48, 1.9, 0.9)):
        x = web(key, a, b, p, 0, 0.7)
        y = high(unit(x), 300)[:n(1.4)]
        y = shape(y, ((0, 0.8), (0.04, 1), (0.5, 0.65), (1, 0)))
        put(y, hit('fsd_172364', 6.45, 0.2, 0.9), 0, 0.5)
        out.append(y)
    save('TankHiss', out, level=0.21, fade=0.35)


@sound('TankSpray')
def tank_spray():
    out = []
    for k in range(2):
        length = 2.0
        jet = power(high(web('Waterintakepumpingstation', 20 + 9 * k, 23 + 9 * k, 1.35), 250))[:n(length)]
        air = power(web('fsd_155516', 0.75, 2.95, 0.8))[:n(length)]
        drops = pieces('fsd_162892', gurgles, 0.14, 1.1, 150) + pieces('fsd_50623', (0.15, 5.4, 8.7, 10.0), 0.12, 0.9, 150)
        x = (jet * 0.8 + air * 0.5) * wander(length, 14, 0.4, 0.4)
        for i in range(46): put(x, drops[A.rng.integers(len(drops))], A.rng.uniform(0, 1.85), A.rng.uniform(0.6, 2.4))
        put(x, hit('fsd_172364', 6.45, 0.2, 0.7), 0, 3.0)
        out.append(shape(drive(unit(x), 1.6), ((0, 0.7), (0.03, 1), (0.8, 0.95), (1, 0))))
    save('TankSpray', out, level=0.24, fade=0.25)


@sound('TankRupture')
def tank_rupture():
    length = 3.45
    x = blank(length)
    put(x, hit('fsd_274846', 1.38, 0.8, 0.55), 0, 0.8)
    put(x, hit('fsd_400832', 0.9, 1.2, 1.0), 0, 0.9)
    rise = np.linspace(0, 1, n(length))
    jet = power(high(ramped(web('fsd_390188', 5.75, 8.8), ((0, 0.75), (1, 1.5)), length), 350))
    thin = power(ramped(web('fsd_406089', 0.6, 2.8), ((0, 0.7), (1, 1.6)), length))
    x += (jet * 0.1 + thin * 0.07) * (0.5 + 0.7 * rise) * np.minimum(1, rise * 40)
    at, step = 0.35, 0.42
    while at < length - 0.1:
        put(x, shape(web('fsd_110133', 0.12, 0.3, 0.72)[:n(0.075)], ((0, 0), (0.05, 1), (0.9, 1), (1, 0))), at, 0.95)
        at += step
        step = max(0.095, step * 0.87)
    save('TankRupture', drive(unit(x), 1.4), level=0.28, fade=0.12)


@sound('TankBurst')
def tank_burst():
    out = []
    scraps = pieces('fsd_340493', (0.8, 2.57, 3.68, 5.82), 0.35, 0.9) + pieces('fsd_274846', (0.2, 2.7), 0.4, 0.8)
    for k in range(2):
        x = blank(2.8)
        put(x, unit(tight(web('fsd_108641', 0.08, 1.8, (1.15, 1.05)[k], 0, 1.2), 0.3, 0.001)), 0, 0.9)
        put(x, hit('fsd_400832', 0.9, 1.5, (0.8, 0.7)[k]), 0, 0.9)
        put(x, thud(0.6, 60, 0.12), 0, 0.7)
        put(x, unit(high(web('fsd_223968', (0.05, 7.2)[k], (1.6, 8.7)[k], 0.85, 0, 0.6), 100)), 0.03, 0.8)
        put(x, unit(take('SplashBig', k)), 0.05, 0.8)
        put(x, shape(web('fsd_390188', 5.7, 7.4), ((0, 0.6), (0.1, 1), (1, 0))), 0.06, 0.35)
        x += scatter(2.8, scraps, 9, 0.45, (0.8, 1.4), (0.15, 0.45), 0.4)
        x += scatter(2.8, pieces('fsd_162892', gurgles, 0.14, 1.1, 150), 24, 0.6, (0.8, 1.4), (0.1, 0.3), 0.35)
        out.append(shape(drive(unit(x), 2.0), ((0, 1), (0.5, 0.6), (1, 0))))
    save('TankBurst', out, level=0.42, fade=0.6)
