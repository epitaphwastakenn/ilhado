from AUDIO_sons_web import *

mask = 'fsd_256519'
rubber = 'fsd_49729'


def muffled(x):
    return drive(unit(low(high(x, 95), 5200) + 0.35 * band(x, 500, 1400)), 1.3)


def puff(a, b, pitch, length, gain):
    x = web(mask, a, b, pitch, 0, 0.12)[:n(length)]
    k = min(n(0.4), len(x) // 2)
    x[-k:] *= np.linspace(1, 0, k) ** 1.3
    return shape(x, ((0, 0), (0.18, 0.95), (0.4, 1), (1, 0.8))) * gain


def valve(gain):
    return hit('fsd_249159', 5.15, 0.05, 1.3) * gain


@sound('MaskBreath')
def mask_breath():
    x = blank(13.0)
    at = 0.35
    for a, c, p, rest in ((3.3, 4.68, 1.06, 1.05), (6.9, 8.25, 1.02, 0.7), (10.1, 11.4, 1.08, 1.25), (3.3, 4.68, 1.0, 0.9)):
        put(x, puff(a, a + 1.25, p, 1.2, 0.85), at)
        put(x, valve(0.16), at + 1.2)
        put(x, puff(c, c + 1.0, p * 0.94, 1.05, 1.0), at + 1.3)
        put(x, shape(web(rubber, 2.4, 3.5, 1.0), ((0, 0), (0.15, 1), (1, 0))), at + 0.05, 0.3)
        at += 1.3 + 0.95 + rest
    save('MaskBreath', muffled(x[:n(at)]), loop=True, level=0.13)


@sound('MaskBreathHard')
def mask_breath_hard():
    x = blank(10.0)
    at = 0.12
    for k, (a, c, p) in enumerate(((3.3, 4.68, 1.3), (6.9, 8.25, 1.38), (10.1, 11.4, 1.25), (3.3, 4.68, 1.42), (6.9, 8.25, 1.32), (10.1, 11.4, 1.4), (6.9, 8.25, 1.28))):
        put(x, puff(a, a + 0.85, p, 0.52, 0.9), at)
        put(x, shape(web(rubber, 0.05, 0.75, 1.35), ((0, 0), (0.15, 1), (1, 0))), at, 0.4)
        put(x, valve(0.3), at + 0.5)
        put(x, puff(c, c + 0.75, p * 0.95, 0.5, 1.0), at + 0.55)
        at += 1.08 + (0.06, 0.12, 0.03, 0.1, 0.05, 0.16, 0.08)[k]
    save('MaskBreathHard', muffled(x[:n(at)]), loop=True, level=0.16)


def crackle(count, spread, length):
    x = blank(length)
    chips = pieces('fsd_28658', (0.62, 2.62, 11.62, 12.5), 0.06, 1.5, 700) + pieces('fsd_350700', (1.56, 1.78, 2.1), 0.05, 1.2, 700)
    at = 0.0
    for i in range(count):
        at += A.rng.uniform(0.4, 1.4) * spread
        put(x, chips[A.rng.integers(len(chips))], at, A.rng.uniform(0.2, 0.5) * (1 - 0.5 * i / count))
    return x


@sound('MaskCrack')
def mask_crack():
    out = []
    for k in range(4):
        x = blank(0.6)
        put(x, hit('fsd_28658', (0.62, 2.62, 11.62, 13.5)[k], 0.12, (0.95, 0.85, 1.0, 0.9)[k]), 0, 1.0)
        put(x, hit('fsd_257642', (0.35, 2.08, 4.78, 6.48)[k], 0.05, 0.8), 0, 0.5)
        x += np.pad(crackle(3 + k % 2, 0.085, 0.55), (0, n(0.05)))[:len(x)]
        out.append(high(x, 140))
    save('MaskCrack', out, level=0.2, fade=0.1)


@sound('MaskWarning')
def mask_warning():
    x = blank(1.25)
    knock = hit('fsd_171510', 5.0, 0.09, 1.25)
    ting = hit('fsd_274846', 1.38, 0.3, 1.5)
    for burst in (0.0, 0.42, 0.84):
        for i in range(8): put(x, knock, burst + i * 0.034, 0.7 + 0.3 * (i % 2))
        put(x, ting, burst, 0.35)
        put(x, ting, burst + 0.14, 0.25)
    save('MaskWarning', band(x, 260, 6500), level=0.17, fade=0.1)


@sound('MaskBreak')
def mask_break():
    out = []
    for k in range(2):
        x = blank(2.1)
        put(x, hit('fsd_28658', (11.62, 2.62)[k], 0.2, 0.7), 0, 0.9)
        put(x, hit(('fsd_344272', 'fsd_344269')[k], (0.55, 0.25)[k], 1.3, 0.95), 0.02, 1.0)
        put(x, shape(unit(high(web('fsd_320128', (7.3, 11.7)[k], (8.8, 13.2)[k]), 500)), ((0, 1), (0.4, 0.5), (1, 0))), 0.08, 0.5)
        put(x, thud(0.16, 190, 0.03), 0.02, 0.5)
        put(x, shape(web('fsd_155516', 3.4, 3.85, 0.8), ((0, 0), (0.2, 1), (1, 0))), 0.12, 0.3)
        put(x, unit(web('fsd_234197', (1.03, 6.4)[k], (1.28, 6.7)[k], 0.8)), 0.55, 0.4)
        put(x, shape(web('fsd_389998', 0.35, 1.4, 1.2), ((0, 0), (0.1, 1), (1, 0))), 0.75, 0.22)
        out.append(x)
    save('MaskBreak', out, level=0.3, fade=0.5)


@sound('MaskOn')
def mask_on():
    out = []
    for k in range(2):
        x = blank(1.15)
        put(x, unit(web('fsd_234197', (1.03, 3.75)[k], (1.28, 4.0)[k], 0.9)), 0.0, 0.7)
        put(x, unit(web('fsd_330247', 0.45, 1.05, 1.3)), 0.1, 0.35)
        put(x, unit(web('fsd_249159', (5.1, 7.35)[k], (5.4, 7.65)[k])), 0.34, 0.55)
        put(x, unit(web('fsd_234197', 2.13, 2.27, 0.75)), 0.42, 0.6)
        put(x, shape(web(mask, 3.32, 4.1, 1.12), ((0, 0), (0.15, 1), (0.7, 0.9), (1, 0))), 0.5, 0.75)
        out.append(x)
    save('MaskOn', out, level=0.2, fade=0.15)


@sound('MaskOff')
def mask_off():
    out = []
    for k in range(2):
        x = blank(0.85)
        put(x, unit(web('fsd_249159', (7.85, 5.55)[k], (8.05, 5.75)[k])), 0.0, 0.5)
        put(x, unit(web('fsd_234197', (1.55, 5.8)[k], (1.72, 6.05)[k], 0.85)), 0.1, 0.8)
        put(x, shape(web('fsd_146769', 2.2, 2.95, 1.2), ((0, 0), (0.12, 1), (1, 0))), 0.27, 0.5)
        out.append(x)
    save('MaskOff', out, level=0.19, fade=0.2)
