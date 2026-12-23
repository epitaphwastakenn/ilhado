import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import AUDIO_sons
from AUDIO_sons import *
from AUDIO_sons_mundo import unit, thud, click, power, exhaust, engine, mechanics


def fresh(name): AUDIO_sons.rng = np.random.default_rng(sum(map(ord, name)))


def noise(seconds): return AUDIO_sons.rng.standard_normal(n(seconds))


def whine(freq, sharp=5):
    phase = np.cumsum(freq) / rate
    return sum(np.sin(2 * np.pi * phase * k + k) / k ** 1.15 for k in range(1, sharp + 1))


def blades():
    fresh('HarvesterBlades')
    length, over = 2.0, 0.25
    total = length + over
    x = blank(total)
    beats, chatter = 9, 13
    for i in range(int(total * beats) + 1):
        at = i / beats
        shing = band(noise(0.09), 2300, 7800) * np.exp(-t(0.09) / 0.020)
        put(x, unit(shing) * (1.0 if i % 2 else 0.8), at, 0.34)
        put(x, thud(0.12, 104 if i % 2 else 92, 0.034), at, 0.62)
        put(x, unit(band(noise(0.1), 260, 1100) * np.exp(-t(0.1) / 0.03)), at + 0.004, 0.22)
    for i in range(int(total * chatter * 2) + 1):
        at = i / (chatter * 2)
        put(x, ring(0.05, [2140, 3350, 5230], 0.011, [1, 0.6, 0.4]), at, 0.13 if i % 2 else 0.085)
    time = t(total)
    sway = 1 + 0.32 * np.sin(2 * np.pi * beats * time)
    x += unit(band(whine(np.full(len(time), 311.0)) + 0.7 * whine(np.full(len(time), 467.0)), 240, 3600)) * 0.20 * sway
    x += unit(whine(1240 * (1 + 0.004 * np.sin(2 * np.pi * 5 * time)), 3)) * 0.055 * sway
    x += unit(low(power(noise(total)), 1500)) * 0.12 + unit(band(noise(total), 120, 420)) * 0.16
    save('HarvesterBlades', seamless(drive(x * 0.8, 1.3), over, True), loop=True, level=0.27)


def grind():
    fresh('HarvesterGrind')
    out = []
    for k, p in enumerate((1.0, 0.9, 1.1)):
        length = 1.15
        x = blank(length)
        time = t(length)
        growl = drive(low(noise(length), 620) * (0.45 + 0.55 * np.sign(np.sin(2 * np.pi * 27 * p * time))), 2.2)
        put(x, unit(growl) * curve([(0, 0), (0.03, 1), (0.5, 0.75), (1.0, 0.0), (1.15, 0)], length), 0, 0.42)
        at = 0.0
        for i in range(11):
            crack = band(noise(0.05), 700 * p, 5200) * np.exp(-t(0.05) / 0.007)
            put(x, unit(crack), at, 0.62 * (1 - i * 0.055))
            put(x, thud(0.12, (150 - i * 5) * p, 0.022), at, 0.55 * (1 - i * 0.05))
            if i % 3 == 0: put(x, speed(take('ImpactFlesh', k + i), (0.78 + 0.05 * i) * p), at, 0.55)
            at += 0.036 + 0.007 * i + 0.01 * AUDIO_sons.rng.random()
        put(x, speed(take('BoneBreak', k), 0.92 * p), 0.02, 0.6)
        wet = low(noise(0.5), 1500) * env(0.5, 0.02, 0.06, 0.42)
        put(x, unit(wet), 0.05, 0.34)
        dip = whine(300 * p * (0.62 + 0.38 * np.clip((time - 0.15) / 0.8, 0, 1)), 5)
        put(x, unit(band(dip, 220, 3400)) * curve([(0, 0.9), (0.7, 0.55), (1.15, 0)], length), 0, 0.17)
        out.append(x)
    save('HarvesterGrind', out, level=0.29, fade=0.2)


def start():
    fresh('HarvesterStart')
    length = 1.75
    x = blank(length)
    put(x, thud(0.35, 74, 0.07), 0.0, 0.85)
    put(x, ring(0.4, [412, 655, 1180, 1930], 0.07, [1, 0.7, 0.45, 0.3]), 0.0, 0.42)
    for at in (0.08, 0.40):
        beep = drive(sweep(np.full(n(0.2), 868.0)) + 0.5 * sweep(np.full(n(0.2), 1302.0)), 2.4) * env(0.2, 0.006, 0.15, 0.04, 1)
        put(x, unit(beep), at, 0.30)
    time = t(length)
    rise = np.clip(time / 1.45, 0, 1)
    put(x, unit(band(whine(60 + 251 * rise ** 1.3), 90, 3600)) * rise ** 0.7, 0, 0.30)
    at, gap = 0.15, 0.30
    while at < length - 0.1:
        put(x, unit(band(noise(0.08), 2300, 7600) * np.exp(-t(0.08) / 0.018)), at, 0.32)
        put(x, thud(0.12, 98, 0.034), at, 0.5)
        at += gap
        gap = max(1 / 9, gap * 0.82)
    save('HarvesterStart', x * curve([(0, 1), (1.45, 1), (1.75, 0)], length), level=0.27, fade=0.25)


def tractor():
    fresh('TractorIdle')
    rpm, cylinders = 560, 3
    period = 120 / rpm
    length, over = period * 12, period * 2
    x = exhaust(engine(rpm, length + over, 0.7, cylinders, 11), 2.1)
    x = low(x, 1900) + mechanics(rpm, length + over, 0.05)
    beat = np.cumsum(np.full(len(x), rpm / 120 * cylinders)) / rate
    puff = np.exp(-((beat % 1) * 5.5))
    x += unit(band(noise(length + over), 90, 700)[:len(x)] * puff) * 0.17
    save('TractorIdle', seamless(x, over, True), loop=True, level=0.25)
    fresh('TractorDrive')
    rpm = 1650
    period = 120 / rpm
    length, over = period * 36, period * 5
    x = exhaust(engine(rpm, length + over, 1.0, cylinders, 12), 2.6)
    x = low(x, 2700) + mechanics(rpm, length + over, 0.05)
    whistle = np.sin(2 * np.pi * np.cumsum(np.full(len(x), 1820.0)) / rate) * 0.012
    x = x + whistle + power(band(noise(length + over), 180, 1200))[:len(x)] * 0.08
    save('TractorDrive', seamless(x, over, True), loop=True, level=0.26)


if __name__ == '__main__':
    makers = {'blades': blades, 'grind': grind, 'start': start, 'tractor': tractor}
    for name in sys.argv[1:] or makers: makers[name]()
