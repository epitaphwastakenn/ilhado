import sys
import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_mundo import unit, power, wander, snap


def pulse(length, rate_hz, depth):
    time = t(length)
    drift = 2 * np.pi * np.cumsum(rate_hz * wander(length, 0.4, 0.25, 0.4)) / rate
    return 1 - depth * (0.5 + 0.5 * np.sin(drift[:len(time)]))


def moan(length, freq, width, depth):
    bend = freq * wander(length, 0.35, depth, 0.5)
    phase = 2 * np.pi * np.cumsum(bend) / rate
    voice = np.sin(phase) + 0.42 * np.sin(phase * 2.01) + 0.2 * np.sin(phase * 3.02)
    breath = low(white(length + 1), width, 2)[n(1):][:len(voice)]
    return unit(voice * (0.35 + power(breath) * 0.65))


@sound('TornadoRoar')
def tornado_roar():
    length = 21.0
    x = power(band(brown(length), 34, 210)) * 1.0
    x += power(band(pink(length), 55, 130)) * 0.75 * pulse(length, 3.1, 0.55)
    x += power(band(pink(length), 130, 420)) * 0.62 * pulse(length, 1.35, 0.5)
    x += power(band(white(length), 420, 1500)) * 0.2 * wander(length, 0.8, 0.6, 0.2)
    x += moan(length, 74, 5, 0.12) * 0.55
    x = drive(unit(x), 2.2)
    save('TornadoRoar', seamless(high(x, 30), 2.5), loop=True, level=0.27)


@sound('TornadoHowl')
def tornado_howl():
    length = 17.5
    x = power(band(pink(length), 170, 900)) * 0.8 * pulse(length, 1.9, 0.45)
    x += power(band(white(length), 900, 4200)) * 0.34 * wander(length, 1.6, 0.7, 0.15)
    x += power(band(brown(length), 34, 160)) * 0.8 * pulse(length, 4.2, 0.5)
    x += moan(length, 236, 7, 0.2) * 0.42
    x += moan(length, 391, 9, 0.24) * 0.24
    x = unit(x)
    at = 0.1
    k = 0
    names = ['BuildBreak', 'ImpactStone', 'ChopWood', 'ImpactMetal', 'TreeFall']
    while at < length - 1.2:
        piece = speed(take(names[k % 5], k), A.rng.uniform(0.55, 1.1))[:n(1.0)]
        fade = np.linspace(1, 0, len(piece)) ** 1.5
        put(x, unit(low(piece, 3800)) * fade, at, A.rng.uniform(0.12, 0.4))
        at += A.rng.exponential(0.32) + 0.05
        k += 1
    x = drive(unit(x), 1.9)
    save('TornadoHowl', seamless(x, 2.2), loop=True, level=0.27)


@sound('TornadoAlarm')
def tornado_alarm():
    length = 13.0
    time = t(length)
    rise = np.clip(time / 3.6, 0, 1) ** 0.7
    fall = 1 - np.clip((time - 8.4) / 4.6, 0, 1) ** 1.4 * 0.62
    freq = (118 + 330 * rise) * fall
    x = saw(freq, 3, 0.006) * 0.55 + saw(freq * 1.498, 2, 0.005) * 0.34
    x = band(x, 190, 2300)
    x *= curve([(0, 0), (0.8, 0.5), (3.4, 1), (8.4, 1), (12.4, 0.06), (13, 0)], length)
    x = room(unit(x), 2.6, 0.55, 1500)
    save('TornadoAlarm', x[:n(length)], level=0.22, fade=1.5)


if __name__ == '__main__':
    for name in sys.argv[1:] or list(('TornadoRoar', 'TornadoHowl', 'TornadoAlarm')):
        recipes[name]()
