import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_mundo import power, wander


def swell(length, rate_, depth=0.4):
    time = t(length)
    return 1 - depth + depth * np.sin(2 * np.pi * rate_ * time + A.rng.random() * 6.28)


@sound('AuroraReactor')
def aurora_reactor():
    length = 32.0
    time = t(length)
    x = power(low(brown(length), 120)) * 0.35 * wander(length, 0.6, 1.0, 0.06)
    for f, g, r in ((50, 0.3, 0.05), (100, 0.2, 0.07), (150, 0.09, 0.11), (300, 0.035, 0.09), (601, 0.012, 0.13)): x += np.sin(2 * np.pi * f * time) * g * swell(length, r, 0.3)
    at = 1.5
    while at < length - 1:
        put(x, ring(0.4, [820 * A.rng.uniform(0.8, 1.2), 1730, 2610], 0.05, [1, 0.5, 0.3], 0.0006), at, A.rng.uniform(0.04, 0.12))
        at += A.rng.exponential(3.2)
    save('AuroraReactor', seamless(x, 3.0), loop=True, level=0.22)


@sound('RoofWind')
def roof_wind():
    length = 46.0
    force = wander(length, 0.3, 1.0, 0.08)
    x = power(band(pink(length), 90, 620)) * 0.5 * force
    x += power(band(white(length), 640, 800)) * 0.07 * force ** 3
    at = 4.0
    while at < length - 2:
        put(x, ring(0.7, [148, 263, 431, 702], 0.12, [1, 0.7, 0.4, 0.25], 0.002), at, A.rng.uniform(0.08, 0.22))
        at += A.rng.uniform(5, 12)
    save('RoofWind', seamless(x, 3.0), loop=True, level=0.2)


@sound('PoolEcho')
def pool_echo():
    length = 34.0
    time = t(length)
    x = power(low(brown(length), 200)) * 0.12
    for f, g in ((212, 0.02), (424, 0.012)): x += np.sin(2 * np.pi * f * time) * g * swell(length, 0.05, 0.5)
    at = 0.8
    while at < length - 1:
        f = A.rng.uniform(900, 1700)
        put(x, ring(0.16, [f, f * 1.51], 0.03, [1, 0.35], 0.0005), at, A.rng.uniform(0.2, 0.5))
        at += A.rng.exponential(1.9) + 0.25
    save('PoolEcho', seamless(room(x, 3.2, 0.7, 3200)[:n(length)], 3.0), loop=True, level=0.18)


@sound('TowerWind')
def tower_wind():
    length = 44.0
    force = wander(length, 0.35, 1.0, 0.06)
    x = power(band(brown(length), 40, 260)) * 0.6 * force
    for f in (58, 87, 131): x += power(band(white(length), f * 0.97, f * 1.03)) * 0.1 * swell(length, 0.05 + f * 0.0004, 0.6)
    save('TowerWind', seamless(room(x, 2.6, 0.5, 900)[:n(length)], 3.0), loop=True, level=0.22)


@sound('OldPump')
def old_pump():
    length = 27.0
    time = t(length)
    x = power(band(pink(length), 200, 1500)) * 0.1 * swell(length, 0.08, 0.4)
    for f, g in ((24.5, 0.2), (49, 0.16), (98, 0.06)): x += np.sin(2 * np.pi * f * time) * g
    beat = 0.62
    for k in range(int(length / beat) - 1): put(x, low(white(0.12), 420) * drop(0.12, 0.04), k * beat + A.rng.normal(0.02, 0.008), A.rng.uniform(0.3, 0.45))
    save('OldPump', seamless(low(x, 1400), 2.0), loop=True, level=0.2)


@sound('ContourModel')
def contour_model():
    length = 24.0
    time = t(length)
    x = np.zeros(n(length))
    for f, g, r in ((200, 0.12, 0.06), (400.4, 0.09, 0.1), (800, 0.05, 0.14), (1201, 0.03, 0.09), (1602, 0.016, 0.17)): x += np.sin(2 * np.pi * f * time) * g * swell(length, r, 0.45)
    save('ContourModel', seamless(room(x, 1.4, 0.35, 5000)[:n(length)], 3.0), loop=True, level=0.16)


@sound('SteelCreak')
def steel_creak():
    length = 72.0
    x = power(low(brown(length), 110)) * 0.1
    for at, kind in ((5.0, 0), (17.0, 1), (29.5, 0), (44.0, 1), (60.5, 0)):
        if kind == 0:
            for k in range(2): put(x, ring(1.4, [118 + 9 * k, 247, 391, 640], 0.3, [1, 0.6, 0.35, 0.2], 0.002), at + k * A.rng.uniform(0.3, 0.9), 0.5 - 0.15 * k)
            continue
        f = curve([(0, 130), (1.0, 190), (2.1, 165), (3.2, 110)], 3.2)
        groan = band(saw(f, 3, 0.008) * (0.6 + 0.4 * np.sign(np.sin(2 * np.pi * 17 * t(3.2)))), 140, 1300) * curve([(0, 0), (0.6, 1), (2.3, 0.7), (3.2, 0)], 3.2)
        put(x, groan, at, 0.24)
    save('SteelCreak', seamless(room(x, 2.8, 0.6, 1900)[:n(length)], 3.0), loop=True, level=0.17)
