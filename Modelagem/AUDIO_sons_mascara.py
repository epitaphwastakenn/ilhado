import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import click, scrape, thud


def unit(x):
    return x / max(1e-9, np.abs(x).max())


def chip(freq, tau, length=0.09):
    x = ring(length, [freq, freq * 1.71, freq * 2.63, freq * 3.9], tau, [1, 0.6, 0.45, 0.2], 0.0002)
    return unit(x + band(white(length), freq * 0.8, min(16000, freq * 4)) * drop(length, tau * 0.35) * 0.8)


def fissure(length, count, first, last, bright):
    x = blank(length)
    at = 0.0
    for i in range(count):
        share = i / max(1, count - 1)
        put(x, chip(A.rng.uniform(1500, 4200) * bright, A.rng.uniform(0.002, 0.007), 0.05), at, (1 - 0.55 * share) * A.rng.uniform(0.35, 1.0))
        at += A.rng.exponential(first + (last - first) * share)
    return x


def shell(x):
    return x + 0.55 * band(x, 480, 1150) + 0.3 * low(x, 320)


@sound('MaskCrack')
def mask_crack():
    out = []
    for k in range(3):
        p = [1, 0.92, 1.1][k]
        x = blank(0.62)
        put(x, chip(2350 * p, 0.011, 0.14), 0.0, 1.0)
        put(x, thud(0.09, 330 * p, 0.012), 0.0, 0.55)
        put(x, fissure(0.4, 11 + k * 2, 0.012, 0.05, p), 0.018, 0.62)
        put(x, chip(3100 * p, 0.006), 0.21 + 0.03 * k, 0.4)
        out.append(room(shell(x), 0.08, 0.16, 2400)[:n(0.62)])
    save('MaskCrack', out, level=0.2, fade=0.08)


@sound('MaskBreak')
def mask_break():
    length = 1.9
    x = blank(length)
    put(x, fissure(0.12, 9, 0.004, 0.012, 1.0), 0.0, 0.6)
    put(x, unit(band(white(0.16), 900, 9000) * drop(0.16, 0.026)), 0.07, 1.0)
    put(x, thud(0.2, 190, 0.035), 0.07, 0.9)
    put(x, chip(1750, 0.024, 0.22), 0.072, 0.8)
    put(x, fissure(0.6, 26, 0.008, 0.05, 1.25), 0.09, 0.85)
    for i in range(15):
        at = 0.3 + A.rng.exponential(0.27)
        put(x, chip(A.rng.uniform(3200, 7200), A.rng.uniform(0.008, 0.026), 0.16), at, 0.36 * np.exp(-(at - 0.3) / 0.45) * A.rng.uniform(0.4, 1))
    hiss = band(white(1.05), 1400, 7600) * env(1.05, 0.02, 0.1, 0.9, 1.8)
    put(x, unit(hiss), 0.13, 0.34)
    put(x, scrape(0.24, 260, 1900), 0.34, 0.34)
    put(x, thud(0.16, 130, 0.03), 0.62, 0.42)
    put(x, click(1300, 0.009, 0.7, 0.1), 0.64, 0.3)
    save('MaskBreak', room(shell(x), 0.3, 0.12, 3200)[:n(2.0)], level=0.3, fade=0.4)


@sound('MaskBreathHard')
def mask_breath_hard():
    length = 7.2
    x = blank(length)
    for i in range(5):
        start = i * 1.44 + (0.0, 0.05, -0.03, 0.04, 0.0)[i]
        put(x, unit(band(white(0.55), 480, 2600) * env(0.55, 0.14, 0.14, 0.27, 1.2)), start + 0.04, 0.8)
        put(x, click(900, 0.007, 0.5, 0.06), start + 0.62, 0.24)
        put(x, unit(band(white(0.6), 210, 1250) * env(0.6, 0.08, 0.14, 0.38, 1.4)), start + 0.68, 0.9)
        put(x, click(700, 0.008, 0.5, 0.06), start + 0.67, 0.2)
    save('MaskBreathHard', x, loop=True, level=0.19)


@sound('MaskWarning')
def mask_warning():
    x = blank(1.1)
    for at in (0.0, 0.26, 0.52):
        buzz = band(saw(curve([(0, 132), (0.17, 126)], 0.17), 2), 300, 2400) * env(0.17, 0.008, 0.11, 0.05)
        put(x, unit(buzz), at, 0.7)
    save('MaskWarning', room(x, 0.1, 0.12, 2400)[:n(1.1)], level=0.17, fade=0.1)
