import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import thud, click, scrape
from AUDIO_sons_mundo import unit, power, snap, wander, embers
from AUDIO_sons_vozes import cut, source, throat, wetness


def stretch(x, factor, grain=0.09):
    size = n(grain)
    hop = size // 4
    out = np.zeros(int(len(x) * factor) + size * 2)
    window = np.hanning(size)
    at = 0
    while at < len(x) * factor:
        spot = int(at / factor + A.rng.integers(-size // 6, size // 6 + 1))
        spot = max(0, min(len(x) - size, spot))
        out[at:at + size] += x[spot:spot + size] * window
        at += hop
    return out[:int(len(x) * factor)]


@sound('GhostWail')
def ghost_wail():
    m = 'Male_pain_grunts'
    out = []
    for p, bend in ((0.74, 0.35), (0.86, -0.3), (0.66, 0.25)):
        x = unit(stretch(high(cut(m, 9.95, 11.28, p, bend), 90), 1.45))
        a = unit(low(x, 2100))
        b = speed(a, 1.012)
        y = blank(3.4)
        put(y, a * env(len(a) / rate, 0.45, 0.2, max(0.1, len(a) / rate - 0.7), 1.2), 0, 0.8)
        put(y, b * env(len(b) / rate, 0.6, 0.2, max(0.1, len(b) / rate - 0.85), 1.2), 0.09, 0.6)
        put(y, speed(a, 1.498)[:n(1.5)] * env(min(1.5, len(speed(a, 1.498)) / rate), 0.5, 0.1, 0.7, 1.4)[:len(speed(a, 1.498)[:n(1.5)])], 0.25, 0.22)
        breath = unit(band(white(2.6), 500, 2400) * env(2.6, 0.8, 0.3, 1.4))
        put(y, breath, 0, 0.16)
        out.append(room(y, 2.6, 0.75, 2600)[:n(4.6)])
    save('GhostWail', out, level=0.24, fade=1.4)


@sound('WarHorn')
def war_horn():
    out = []
    for p in (1.0, 0.94):
        length = 2.3
        f = curve([(0, 104), (0.1, 116), (0.55, 117), (0.62, 173), (1.9, 175), (2.3, 164)], length) * p
        f *= 1 + 0.006 * np.sin(2 * np.pi * 5 * t(length)) * curve([(0, 0), (1, 1), (2.3, 1)], length)
        phase = 2 * np.pi * np.cumsum(f) / rate
        loudness = curve([(0, 0), (0.12, 0.8), (0.5, 0.9), (0.6, 0.6), (0.75, 1), (1.8, 1), (2.3, 0)], length)
        x = sum(np.sin(phase * h) * loudness ** (1 + 0.16 * h) / h ** 0.62 for h in range(1, 19))
        x = low(x, 2600) + unit(band(white(length), 300, 1800)) * 0.12 * loudness
        out.append(room(drive(unit(x), 1.8), 2.2, 0.35, 1700)[:n(3.6)])
    save('WarHorn', out, level=0.3, fade=1.1)


@sound('BugChitter')
def bug_chitter():
    out = []
    for k in range(4):
        length = 0.62
        x = blank(length)
        at = 0.0
        gap = A.rng.uniform(0.017, 0.024)
        while at < length - 0.08:
            swell = np.sin(np.pi * min(1, at / (length - 0.08))) ** 0.6
            f = A.rng.uniform(2300, 3300) * (1 + 0.25 * at)
            put(x, snap(f, 0.003, 0.02), at, 0.75 * swell)
            put(x, ring(0.02, [f * 0.52, f * 1.31], 0.003), at, 0.4 * swell)
            at += gap * A.rng.uniform(0.75, 1.25)
        hiss = unit(band(white(length), 2800, 8500) * env(length, 0.06, 0.2, 0.34))
        low_part = unit(band(brown(length), 90, 420) * wander(length, 34, 0.9, 0.05) * env(length, 0.05, 0.2, 0.36))
        out.append(x + hiss * 0.16 + low_part * 0.3)
    save('BugChitter', out, level=0.22, fade=0.08)


@sound('BatScreech')
def bat_screech():
    out = []
    for k in range(3):
        x = blank(0.62)
        at = 0.0
        for i in range(A.rng.integers(3, 5)):
            d = A.rng.uniform(0.09, 0.17)
            top = A.rng.uniform(3300, 4600)
            f = curve([(0, top * 0.72), (d * 0.25, top), (d, top * 0.55)], d) * (1 + 0.05 * np.sin(2 * np.pi * 95 * t(d)))
            call = drive(np.sin(2 * np.pi * np.cumsum(f) / rate) + 0.5 * np.sin(2 * np.pi * np.cumsum(f * 0.5) / rate), 2)
            call += unit(band(white(d), 2500, 9000)) * 0.35
            put(x, call * env(d, 0.008, d * 0.4, d * 0.55), at, 1 - 0.15 * i)
            at += d + A.rng.uniform(0.01, 0.05)
        out.append(room(low(x, 9500), 0.5, 0.15, 5000)[:n(0.95)])
    save('BatScreech', out, level=0.2, fade=0.25)


@sound('BoneBreak')
def bone_break():
    out = []
    for k in range(2):
        x = blank(0.55)
        for at, g in ((0, 1), (0.022, 0.8), (0.05, 0.9), (0.085, 0.45)):
            put(x, snap(A.rng.uniform(900, 2100), 0.006), at, g)
            put(x, ring(0.05, [A.rng.uniform(700, 1300), A.rng.uniform(1700, 2600)], 0.007), at, 0.5 * g)
        put(x, thud(0.35, 92, 0.07), 0.0, 0.8)
        put(x, take('ImpactFlesh', k), 0.01, 0.6)
        out.append(x)
    save('BoneBreak', out, level=0.28, fade=0.12)


@sound('Ricochet')
def ricochet():
    out = []
    for k in range(4):
        length = 0.75
        top = A.rng.uniform(2700, 4300)
        f = curve([(0, top), (0.12, top * 0.93), (length, top * A.rng.uniform(0.38, 0.55))], length)
        f *= 1 + 0.018 * np.sin(2 * np.pi * A.rng.uniform(28, 46) * t(length))
        x = (np.sin(2 * np.pi * np.cumsum(f) / rate) + 0.35 * np.sin(2 * np.pi * np.cumsum(f * 1.503) / rate)) * drop(length, 0.17) * 0.5
        x += unit(band(white(length), 2000, 7000)) * drop(length, 0.12) * 0.28
        put(x, take('ImpactMetal', k), 0, 0.7)
        out.append(room(x, 0.6, 0.14, 5000)[:n(1.05)])
    save('Ricochet', out, level=0.2, fade=0.3)


@sound('JarBreak')
def jar_break():
    out = []
    for k in range(3):
        x = blank(1.0)
        put(x, unit(band(white(0.12), 600, 8000) * drop(0.12, 0.018)), 0, 0.9)
        put(x, thud(0.14, 210, 0.025), 0, 0.6)
        at = 0.0
        for i in range(24):
            f = A.rng.uniform(1300, 5200)
            put(x, ring(0.16, [f, f * 1.47, f * 2.31], A.rng.uniform(0.008, 0.028)), at, A.rng.uniform(0.15, 0.7) * np.exp(-at / 0.26))
            at += A.rng.exponential(0.024)
        out.append(x)
    save('JarBreak', out, level=0.24, fade=0.2)


@sound('BombHiss')
def bomb_hiss():
    length = 1.2
    x = unit(high(white(length), 2400)) * 0.35 * curve([(0, 0), (0.05, 0.7), (1.2, 1)], length) * wander(length, 45, 0.6, 0.2)
    x += embers(length, 60)[:n(length)] * 0.55
    x += low(saw(curve([(0, 140), (1.2, 430)], length), 2, 0.01), 1500) * curve([(0, 0), (1.2, 0.35)], length)
    save('BombHiss', x, level=0.23, fade=0.03)


@sound('ShootBow')
def shoot_bow():
    out = []
    for k in range(3):
        p = [1, 0.95, 1.05][k]
        x = blank(0.55)
        time = t(0.4)
        string = sum(np.sin(2 * np.pi * 118 * p * h * time * (1 + 0.02 * np.exp(-time / 0.03))) * np.exp(-time / (0.10 / h ** 0.6)) / h ** 0.8 for h in range(1, 12))
        put(x, unit(string), 0, 0.55)
        put(x, thud(0.2, 135, 0.03), 0, 0.6)
        put(x, snap(1500 * p, 0.005), 0, 0.5)
        put(x, unit(band(white(0.3), 900, 5200) * env(0.3, 0.02, 0.02, 0.24)), 0.01, 0.35)
        out.append(x)
    save('ShootBow', out, level=0.24, fade=0.12)


@sound('Eat')
def eat():
    out = []
    for k in range(4):
        x = blank(0.95)
        for bite, start in enumerate((0.0, 0.27, 0.52)):
            at = start
            for i in range(13):
                put(x, snap(A.rng.uniform(500, 2600), A.rng.uniform(0.002, 0.008), 0.05), at, A.rng.uniform(0.2, 0.8) * (0.95 - 0.22 * bite))
                at += A.rng.exponential(0.009)
            mush = unit(band(white(0.16), 250, 1500) * env(0.16, 0.03, 0.02, 0.1))
            put(x, mush, start + 0.05, 0.4)
        x = low(x, 4200) + wetness(0.95, 7, 0.08)
        out.append(x)
    save('Eat', out, level=0.21, fade=0.1)


@sound('Slide')
def slide():
    out = []
    for k in range(3):
        length = 0.95
        x = unit(band(white(length), 320, 2800) * wander(length, 38, 0.55, 0.2) * curve([(0, 0), (0.05, 1), (0.35, 0.7), (0.95, 0)], length))
        x += unit(band(brown(length), 70, 400) * curve([(0, 0.3), (0.05, 1), (0.95, 0)], length)) * 0.5
        put(x, thud(0.2, 95, 0.04), 0, 0.4)
        for i in range(9):
            put(x, speed(take('StepGravel', i), A.rng.uniform(0.8, 1.3)), A.rng.random() * 0.55, 0.22)
        out.append(x)
    save('Slide', out, level=0.22, fade=0.25)
