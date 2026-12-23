import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import AUDIO_sons
from AUDIO_sons import *
from AUDIO_sons_mundo import unit, thud, click, power


def fresh(name): AUDIO_sons.rng = np.random.default_rng(sum(map(ord, name)))


def noise(seconds): return AUDIO_sons.rng.standard_normal(n(seconds))


def putter(length, beat, jitter=0.0):
    x = blank(length)
    at, k = 0.0, 0
    while at < length:
        strong = 1.0 if k % 2 == 0 else 0.78
        pop = thud(0.09, 88 if k % 2 == 0 else 81, 0.02)
        put(x, pop, at, 0.8 * strong)
        put(x, unit(band(noise(0.05), 170, 900) * np.exp(-t(0.05) / 0.012)), at, 0.36 * strong)
        put(x, unit(high(noise(0.018), 2600) * np.exp(-t(0.018) / 0.004)), at + 0.011, 0.075)
        at += 1 / beat * (1 + jitter * (AUDIO_sons.rng.random() - 0.5))
        k += 1
    return x


def hum(length, base=100.0):
    time = t(length)
    return sum(np.sin(2 * np.pi * base * k * time + k * 1.3) / k ** 1.3 for k in (1, 2, 3, 4, 6))


def motor(length):
    x = putter(length, 32) + unit(hum(length)) * 0.1
    x += unit(band(noise(length), 500, 2100)) * 0.055 * (1 + 0.5 * np.sin(2 * np.pi * 16 * t(length)))
    x += unit(ring_bed(length)) * 0.045
    return drive(low(x, 5200), 1.35)


def ring_bed(length):
    time = t(length)
    return np.sin(2 * np.pi * 412 * time) * (0.6 + 0.4 * np.sin(2 * np.pi * 16 * time)) + 0.5 * np.sin(2 * np.pi * 824 * time + 1)


def loop_motor():
    fresh('GeneratorLoop')
    save('GeneratorLoop', seamless(motor(2.25), 0.25, True), loop=True, level=0.25)


def start_motor():
    fresh('GeneratorStart')
    length = 2.1
    x = blank(length)
    for i, at in enumerate((0.02, 0.5)):
        pull = band(noise(0.3), 420, 2600) * curve([(0, 0), (0.05, 0.7), (0.2, 1), (0.3, 0)], 0.3)
        put(x, unit(pull), at, 0.2)
        for k in range(5): put(x, thud(0.08, 70 + k * 4, 0.02), at + 0.04 + k * 0.045, 0.35)
    run = blank(1.25)
    at, beat = 0.0, 11.0
    while at < 1.2:
        put(run, thud(0.1, 84, 0.022), at, 0.85)
        put(run, unit(band(noise(0.05), 170, 1000) * np.exp(-t(0.05) / 0.013)), at, 0.4)
        beat = min(32, beat * 1.14)
        at += 1 / beat
    run += unit(hum(1.25)) * 0.09 * curve([(0, 0), (0.6, 0.6), (1.25, 1)], 1.25)
    put(x, run * curve([(0, 0.8), (0.9, 1), (1.25, 0)], 1.25), 0.82, 1.0)
    save('GeneratorStart', drive(low(x, 5600), 1.3), level=0.26)


def stop_motor():
    fresh('GeneratorStop')
    length = 1.15
    x = blank(length)
    at, beat, gain = 0.0, 30.0, 0.85
    while at < 0.8 and beat > 5:
        put(x, thud(0.1, 60 + beat, 0.022), at, gain)
        put(x, unit(band(noise(0.05), 160, 850) * np.exp(-t(0.05) / 0.013)), at, 0.35 * gain)
        at += 1 / beat
        beat *= 0.87
        gain *= 0.94
    put(x, click(0.03) if callable(click) else blank(0.03), 0.02, 0.3)
    put(x, thud(0.22, 48, 0.05), min(at, 0.9), 0.6)
    save('GeneratorStop', drive(low(x, 5000), 1.25), level=0.24)


def beep(freq, length, edge=0.004):
    time = t(length)
    tone = np.sin(2 * np.pi * freq * time) + 0.32 * np.sin(2 * np.pi * freq * 2 * time) + 0.16 * np.sin(2 * np.pi * freq * 3 * time)
    return tone * np.clip(time / edge, 0, 1) * np.clip((length - time) / edge, 0, 1)


def alert():
    fresh('SentryAlert')
    x = blank(0.74)
    for i, at in enumerate((0.0, 0.13, 0.26)): put(x, unit(beep(1480, 0.075)), at, 0.75)
    put(x, unit(beep(1975, 0.24)), 0.4, 0.9)
    servo = np.sin(2 * np.pi * np.cumsum(curve([(0, 180), (0.2, 420), (0.5, 380), (0.74, 210)], 0.74)) / rate)
    x += unit(servo) * 0.1 * curve([(0, 0), (0.06, 1), (0.55, 0.8), (0.74, 0)], 0.74)
    save('SentryAlert', low(x, 7000), level=0.24)


def wake():
    fresh('SentryOn')
    length = 0.85
    x = blank(length)
    put(x, thud(0.1, 130, 0.02), 0, 0.5)
    put(x, unit(band(noise(0.03), 1200, 5000) * np.exp(-t(0.03) / 0.006)), 0, 0.3)
    rise = np.sin(2 * np.pi * np.cumsum(curve([(0, 90), (0.45, 330), (0.85, 340)], length)) / rate)
    x += unit(rise + 0.4 * np.sign(rise)) * 0.14 * curve([(0, 0), (0.1, 1), (0.5, 0.8), (0.85, 0)], length)
    put(x, unit(beep(990, 0.08)), 0.42, 0.42)
    put(x, unit(beep(1320, 0.13)), 0.53, 0.46)
    save('SentryOn', low(x, 7000), level=0.22)


def snag():
    fresh('WireSnag')
    out = []
    for k, p in enumerate((1.0, 0.9, 1.12)):
        length = 0.62
        x = blank(length)
        for i in range(7):
            at = 0.012 * i + 0.03 * AUDIO_sons.rng.random() + 0.035 * i * AUDIO_sons.rng.random()
            tone = [f * p * (1 + 0.12 * AUDIO_sons.rng.random()) for f in (1850, 2930, 4410, 6120)]
            put(x, ring(0.3, tone, 0.06, [0.8, 1, 0.6, 0.3]), at, 0.3 * (1 - i * 0.09))
        rip = band(noise(0.2), 900 * p, 5200) * (0.3 + 0.7 * (AUDIO_sons.rng.random(n(0.2)) > 0.6)) * np.exp(-t(0.2) / 0.06)
        put(x, unit(rip), 0.015, 0.42)
        put(x, ring(0.55, [212 * p, 397 * p, 655 * p], 0.18, [1, 0.6, 0.35]), 0.01, 0.2)
        out.append(x)
    save('WireSnag', out, level=0.22)


if __name__ == '__main__':
    for make in (loop_motor, start_motor, stop_motor, alert, wake, snag): make()
