import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_mundo import power, wander


def swell(length, rate_, depth=0.4):
    time = t(length)
    return 1 - depth + depth * np.sin(2 * np.pi * rate_ * time + A.rng.random() * 6.28)


@sound('GatewayRoom')
def gateway_room():
    length = 40.0
    time = t(length)
    x = power(low(brown(length), 160)) * 0.5 * wander(length, 0.4, 0.9, 0.05)
    for f, g, r in ((49.5, 0.16, 0.05), (99.4, 0.07, 0.08), (148.0, 0.03, 0.06)): x += np.sin(2 * np.pi * f * time) * g * swell(length, r, 0.5)
    x += power(band(pink(length), 300, 900)) * 0.03 * swell(length, 0.04)
    save('GatewayRoom', seamless(x, 3.0), loop=True, level=0.2)


@sound('AlienGrowth')
def alien_growth():
    length = 28.0
    x = power(band(brown(length), 50, 220)) * 0.3 * swell(length, 0.16, 0.6)
    at = 0.4
    while at < length - 1.6:
        size = A.rng.uniform(0.05, 0.22)
        f = A.rng.uniform(180, 620)
        put(x, band(white(size), f, f * 2.6) * drop(size, size * 0.3) * A.rng.uniform(0.25, 0.8), at)
        if A.rng.random() < 0.35: put(x, ring(0.12, [f * 0.6, f * 0.93], 0.03, [1, 0.4], 0.004), at + size * 0.5, 0.3)
        at += A.rng.exponential(0.42)
    save('AlienGrowth', seamless(room(x, 0.7, 0.25, 1800)[:n(length)], 2.0), loop=True, level=0.2)


@sound('ServerRoom')
def server_room():
    length = 26.0
    time = t(length)
    x = power(band(pink(length), 180, 5200)) * 0.3
    for f, g in ((118, 0.12), (121.3, 0.1), (236, 0.06), (412, 0.035), (418, 0.03), (1240, 0.01)): x += np.sin(2 * np.pi * f * time + A.rng.random() * 6) * g
    at = 0.6
    while at < length - 1.5:
        for k in range(A.rng.integers(2, 9)): put(x, high(white(0.012), 1400) * drop(0.012, 0.003) * 0.12, at + k * A.rng.uniform(0.03, 0.06))
        at += A.rng.exponential(1.6)
    save('ServerRoom', seamless(x, 2.0), loop=True, level=0.2)


@sound('OldVent')
def old_vent():
    length = 36.0
    x = power(band(pink(length), 90, 900)) * 0.4 * wander(length, 0.5, 1.0, 0.12)
    x += power(band(white(length), 380, 460)) * 0.06 * swell(length, 0.21)
    at = 0.3
    while at < length - 0.6:
        put(x, ring(0.18, [212, 388, 571], 0.035, [1, 0.5, 0.3], 0.001), at, A.rng.uniform(0.05, 0.13))
        at += 0.58 + A.rng.normal(0, 0.05) + (0.5 if A.rng.random() < 0.08 else 0)
    save('OldVent', seamless(x, 2.5), loop=True, level=0.18)


@sound('SandWind')
def sand_wind():
    length = 44.0
    force = wander(length, 0.25, 1.0, 0.09)
    x = power(band(pink(length), 120, 700)) * 0.5 * force
    x += power(band(white(length), 560, 760)) * 0.09 * force ** 2
    x += power(high(white(length), 4200)) * 0.07 * wander(length, 0.1, 1.0, 0.2)
    save('SandWind', seamless(x, 3.0), loop=True, level=0.2)
