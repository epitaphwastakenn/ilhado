from AUDIO_sons_web import *


@sound('BurnStart')
def burn_start():
    out = []
    roar = web('fsd_244926', 0.3, 2.4, 1.1, 0, 1.2)
    for a, key, p in ((1.32, 'fsd_186374', 0.85), (1.72, 'fsd_181578', 0.72), (1.7, 'fsd_181577', 0.7)):
        x = blank(1.15)
        put(x, hit(key, a, 0.5, p, 0.2), 0, 1.0)
        put(x, shape(roar[:n(1.15)], ((0, 0.4), (0.12, 1), (1, 0))), 0, 0.75)
        put(x, shape(web('fsd_331621', 1.5, 2.8, 1.15), ((0, 0.6), (0.2, 1), (1, 0))), 0.02, 0.7)
        out.append(drive(unit(x), 1.7))
    save('BurnStart', out, level=0.3, fade=0.3)


@sound('BurnLoop')
def burn_loop():
    size = 9.0
    wind = power(fill(web('fsd_33943', 3.7, 10.5), size))
    jet = power(fill(web('fsd_396890', 4.4, 10.3, 0.85), size))
    body = power(low(fill(web('fsd_244230', 0.3, 14.8, 0.6), size), 1500))
    wood = power(high(fill(web('fsd_234548', 1.0, 13.5), size), 60))
    x = wind * 0.9 + jet * 0.45 * wander(size, 5, 0.6, 0.2) + body * 0.5 * wander(size, 3, 0.6, 0.2) + np.clip(wood, -3, 3) * 0.4
    save('BurnLoop', seamless(drive(unit(x), 1.3), 1.0), loop=True, level=0.22)


@sound('BurnPulse')
def burn_pulse():
    x = blank(0.58)
    first = low(web('Heart_beats_sounds', 0.76, 1.02, 0.95, 0, 0.08), 320)
    second = low(web('Heart_beats_sounds', 1.02, 1.3, 1.0, 0, 0.08), 320)
    put(x, tight(unit(first), 0.3), 0, 1.0)
    put(x, tight(unit(second), 0.45), 0.17, 0.62)
    save('BurnPulse', low(drive(unit(high(x, 28)), 1.8), 420), level=0.3, fade=0.12)


@sound('BurnStop')
def burn_stop():
    out = []
    for k in range(2):
        x = blank(0.95)
        puff = web('fsd_33943', 4.0 + k, 4.9 + k, 0.85)
        put(x, shape(low(puff, 1800), ((0, 1), (0.25, 0.5), (0.6, 0.12), (1, 0))), 0, 1.0)
        put(x, shape(high(web('fsd_334672', 9.0 + k, 9.95 + k), 1500), ((0, 0), (0.25, 1), (1, 0))), 0, 0.22)
        put(x, hit(('fsd_186374', 'fsd_181578')[k], (1.32, 1.72)[k], 0.35, 0.55, 0.2), 0, 0.5)
        out.append(x)
    save('BurnStop', out, level=0.22, fade=0.3)


@sound('BurnWater')
def burn_water():
    out = []
    for key, a in (('fsd_170739', 0.0), ('fsd_170737', 2.68)):
        x = blank(1.45)
        put(x, shape(web(key, a, a + 1.4), ((0, 1), (0.3, 0.8), (1, 0))), 0, 1.0)
        put(x, shape(web('fsd_405756', 2.4 + a * 0.3, 3.8 + a * 0.3), ((0, 0), (0.1, 1), (1, 0))), 0, 0.5)
        put(x, unit(take('Splash', int(a > 0)))[:n(0.7)], 0, 0.3)
        out.append(x)
    save('BurnWater', out, level=0.25, fade=0.5)
