from AUDIO_sons_web import *
from AUDIO_sons_web_mortos import body

throat_ = 'fsd_220058'
glass = 'fsd_256222'
coil = 'fsd_341609'
weld = 'fsd_396240'
bell = 'fsd_330136'


def zap(k, length=0.4, pitch=1.0):
    a = (1.62, 0.76, 2.25, 3.05, 3.8)[k % 5]
    return high(web(weld, a, a + length * pitch, pitch, 0, 0.1), 180)


def buzz(points, length, floor=90):
    return unit(high(ramped(web(coil, 1.0, 7.5), points, length), floor))


def burst(k, pitch=1.0):
    return hit('fsd_179265', (0.0, 1.62, 3.25)[k % 3] + 0.02, 0.35, pitch)


@sound('SeerVoice')
def seer_voice():
    out = []
    for k, (a, p, g) in enumerate(((2.6, 0.9, 0.75), (5.0, 0.8, 0.667), (7.8, 1.0, 0.84))):
        x = low(high(web(throat_, a, a + 2.4 * p, p, 0, 0.5), 70), 3200)
        ringing = high(web(glass, 3 + 4 * k, 3 + 4 * k + 2.3 * g, g, 0, 0.6), 200)
        y = stack((shape(unit(x), ((0, 0), (0.3, 1), (0.7, 0.9), (1, 0))), 0, 1.0), (shape(unit(ringing), ((0, 0), (0.5, 1), (1, 0))), 0.1, 0.3))
        out.append(y[:n(2.45)])
    save('SeerVoice', out, level=0.18, fade=0.5)


@sound('SeerCharge')
def seer_charge():
    out = []
    length = 1.2
    rise = np.linspace(0, 1, n(length))
    for k in range(2):
        p = (1.0, 1.08)[k]
        hum = buzz(((0, 0.7 * p), (1, 3.0 * p)), length)
        ringing = unit(ramped(web(glass, 2, 20), ((0, 0.55 * p), (1, 2.3 * p)), length))
        wire = unit(ramped(high(web('fsd_341612', 0.8, 3.6), 300), ((0, 0.8 * p), (1, 2.8 * p)), length))
        x = hum * (0.35 + 0.5 * rise) + ringing * (0.25 + 0.5 * rise) + wire * 0.4 * rise
        at = 0.25
        while at < 1.12:
            put(x, zap(int(at * 9), 0.1, 1.2), at, 0.25 + 0.35 * at)
            at += 0.2 - 0.12 * at
        x *= 0.15 + 0.85 * rise ** 1.1
        out.append(drive(unit(x), 1.5)[:n(length)])
    save('SeerCharge', out, level=0.24, fade=0.012)


@sound('SeerCast')
def seer_cast():
    out = []
    for k in range(3):
        x = blank(0.92)
        put(x, burst(k, (0.8, 0.7, 0.9)[k]), 0, 1.0)
        put(x, tight(zap(k, 0.6, 0.8), 0.3, 0.002), 0, 0.8)
        put(x, shape(buzz(((0, 2.4), (0.4, 1.2), (1, 0.5)), 0.7), ((0, 1), (0.3, 0.5), (1, 0))), 0, 0.6)
        put(x, thud(0.35, (90, 82, 98)[k], 0.07), 0, 0.8)
        put(x, shape(web(bell, 0.45, 1.3, 1.2), ((0, 1), (1, 0))), 0, 0.25)
        out.append(drive(unit(x), 1.7))
    save('SeerCast', out, level=0.3, fade=0.25)


@sound('SeerBurst')
def seer_burst():
    out = []
    for k in range(3):
        x = blank(1.05)
        put(x, burst(k + 1, (0.6, 0.7, 0.55)[k]), 0, 1.0)
        put(x, unit(tight(web('fsd_108641', 0.08, 0.7, (1.2, 1.1, 1.3)[k], 0, 0.4), 0.3, 0.001)), 0, 0.6)
        put(x, thud(0.5, (72, 66, 78)[k], 0.1), 0, 0.8)
        put(x, tight(zap(k + 2, 0.8, 0.9), 0.3, 0.002), 0.0, 0.7)
        put(x, high(hit('fsd_344272', 0.55, 0.6, 1.2), 900), 0.0, 0.3)
        for i in range(6): put(x, zap(i, 0.05, 1.3), 0.15 + A.rng.exponential(0.18), 0.25)
        out.append(shape(drive(unit(x), 2.0), ((0, 1), (0.5, 0.6), (1, 0))))
    save('SeerBurst', out, level=0.32, fade=0.3)


@sound('SeerBlink')
def seer_blink():
    out = []
    for k in range(3):
        x = blank(0.92)
        air = web('fsd_33943', 4.0 + 1.5 * k, 4.6 + 1.5 * k, 1.3)[:n(0.36)]
        put(x, unit(high(air, 250)) * np.linspace(0, 1, len(air)) ** 2.2, 0, 0.8)
        ringing = web(bell, 0.45, 1.0, (1.0, 1.12, 0.9)[k])[:n(0.36)]
        put(x, shape(unit(ringing), ((0, 1), (1, 0)))[::-1], 0, 0.45)
        put(x, burst(k, 1.0), 0.355, 1.0)
        put(x, thud(0.22, 130, 0.04), 0.355, 0.6)
        put(x, zap(k + 1, 0.3, 1.1), 0.36, 0.4)
        put(x, shape(web(glass, 5 + k, 5.6 + k, 1.6), ((0, 1), (1, 0))), 0.36, 0.14)
        out.append(x)
    save('SeerBlink', out, level=0.27, fade=0.2)


@sound('SeerHurt')
def seer_hurt():
    out = []
    for k in range(3):
        x = blank(0.44)
        p = (1.0, 1.1, 0.92)[k]
        cry = high(web('fsd_197447', (6.2, 10.0, 12.3)[k], (6.65, 10.45, 12.75)[k], p, 0.4), 250)
        put(x, tight(cry, 0.25), 0, 0.8)
        put(x, shape(web(bell, 0.42, 0.85, 1.35 * p, 0.3), ((0, 1), (1, 0))), 0, 0.7)
        put(x, shape(web(throat_, 5 + k, 5.4 + k, 1.7 * p, 0.6), ((0, 1), (1, 0))), 0, 0.7)
        out.append(drive(unit(x), 1.8))
    save('SeerHurt', out, level=0.22, fade=0.12)


@sound('SeerDeath')
def seer_death():
    out = []
    for k in range(2):
        x = blank(2.6)
        wail = high(web(throat_, (2.2, 6.5)[k], (4.4, 8.7)[k], 1.6, 1.4, 0.2), 90)
        put(x, shape(unit(wail), ((0, 0.8), (0.1, 1), (0.6, 0.7), (1, 0))), 0, 0.9)
        ringing = ramped(web(glass, 2, 20), ((0, 1.6), (1, 0.4)), 1.5)
        put(x, shape(unit(ringing), ((0, 0.3), (0.6, 1), (1, 0))), 0, 0.4)
        put(x, shape(buzz(((0, 1.0), (0.9, 2.4), (1, 0.4)), 1.0), ((0, 0.1), (0.95, 1), (1, 0))), 0, 0.45)
        put(x, hit('fsd_344272', 0.55, 1.4, (0.95, 0.85)[k]), 0.96, 1.0)
        put(x, high(hit('fsd_320128', 7.3, 1.2, 1.0), 400), 0.97, 0.5)
        put(x, thud(0.4, 85, 0.08), 0.96, 0.7)
        put(x, body(k, 0.95), 2.0, 0.9)
        out.append(x)
    save('SeerDeath', out, level=0.27, fade=0.3)
