import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import unit, click, scrape, thud


@sound('TrackLoop')
def track_loop():
    links = 26
    gap = 0.105
    overlap = gap * 4
    length = links * gap
    x = blank(length + overlap)
    for i in range(links + 4):
        k = i % links
        local = np.random.default_rng(900 + k)
        p = 1 + 0.08 * local.standard_normal()
        at = i * gap + (0.006 * local.standard_normal() if 0 < k else 0)
        put(x, thud(0.12, 120 * p, 0.022), max(0, at), 0.75)
        put(x, unit(ring(0.10, [640 * p, 1130 * p, 1870 * p, 2750 * p], 0.016, [1, 0.8, 0.5, 0.3])), max(0, at + 0.004), 0.42)
        put(x, unit(ring(0.09, [980 * p, 1640 * p, 2480 * p], 0.012, [1, 0.6, 0.4])), max(0, at + gap * 0.48), 0.24)
    size = len(x)
    grind = band(white(size / rate + 0.01)[:size], 160, 900) * (0.6 + 0.4 * np.sin(2 * np.pi * np.arange(size) / rate / gap) ** 2)
    x += unit(grind) * 0.3
    squeal = sweep(1480 + 120 * np.sin(2 * np.pi * np.arange(size) / rate / length)) * (0.5 + 0.5 * np.sin(2 * np.pi * np.arange(size) / rate * 3 / length)) ** 4
    x += squeal * 0.035
    save('TrackLoop', seamless(low(x, 5200), overlap, True), loop=True, level=0.24)


@sound('TankShot')
def tank_shot():
    out = []
    for k in range(3):
        p = [1, 0.95, 1.04][k]
        length = 2.6
        time = t(length)
        x = blank(length)
        crack = band(white(length), 700, 9000) * np.exp(-time / 0.02)
        x += unit(crack) * 1.0
        boom = sweep((190 * np.exp(-time / 0.045) + 40) * p) * np.exp(-time / 0.2)
        x += drive(boom, 3.2) * 0.42
        body = band(white(length), 140, 700) * np.exp(-time / 0.2) * np.clip(time / 0.002, 0, 1)
        x += unit(body) * 0.95
        blast = band(white(length), 500, 2600) * np.exp(-time / 0.13) * np.clip(time / 0.002, 0, 1)
        x += unit(blast) * 0.8
        put(x, speed(take('GunFiftyClose', k), 0.72 * p)[:n(1.2)], 0.0, 0.7)
        rumble = band(white(length), 70, 420) * np.exp(-time / 0.6) * np.clip(time / 0.05, 0, 1)
        x += unit(rumble) * 0.4
        put(x, unit(ring(0.6, [330 * p, 512 * p, 845 * p], 0.12, [1, 0.6, 0.4])), 0.03, 0.12)
        out.append(room(drive(x, 1.4), 2.2, 0.24, 2600))
    save('TankShot', out, level=0.36, fade=0.6)


@sound('AutocannonShot')
def autocannon_shot():
    out = []
    for k in range(5):
        p = [1, 0.96, 1.05, 0.98, 1.02][k]
        length = 0.62
        time = t(length)
        x = blank(length)
        x += unit(band(white(length), 900, 9500) * np.exp(-time / 0.012)) * 0.95
        x += drive(sweep((260 * np.exp(-time / 0.022) + 58) * p) * np.exp(-time / 0.07), 2.6) * 0.42
        x += unit(band(white(length), 180, 1600) * np.exp(-time / 0.06)) * 0.85
        put(x, speed(take('GunFiftyClose', k), 0.9 * p)[:n(0.5)], 0.0, 0.7)
        put(x, click(1500 * p, 0.009, 0.8, 0.12), 0.075, 0.22)
        put(x, thud(0.1, 170 * p, 0.02), 0.085, 0.2)
        out.append(room(x, 0.7, 0.16, 2200))
    save('AutocannonShot', out, level=0.32, fade=0.2)


@sound('TurretLoop')
def turret_loop():
    length, overlap = 1.8, 0.3
    size = n(length + overlap)
    time = np.arange(size) / rate
    whine = sum(g * np.sin(2 * np.pi * f * time + 0.03 * np.sin(2 * np.pi * 7 * time)) for f, g in ((210, 0.6), (420, 1.0), (633, 0.45), (1266, 0.18)))
    gear = np.exp(-((time * 38) % 1) * 5) * band(white(length + overlap)[:size], 900, 3800)
    x = whine * 0.5 + unit(gear) * 0.32 + unit(band(white(length + overlap)[:size], 200, 1200)) * 0.12
    save('TurretLoop', seamless(low(x, 4200), overlap), loop=True, level=0.16)


@sound('ShellLoad')
def shell_load():
    out = []
    for k in range(3):
        p = [1, 0.95, 1.05][k]
        x = blank(1.25)
        put(x, scrape(0.34, 420 * p, 2600 * p), 0.0, 0.5)
        put(x, thud(0.2, 150 * p, 0.04), 0.32, 0.9)
        put(x, click(1300 * p, 0.014, 1.0, 0.16), 0.33, 0.7)
        put(x, scrape(0.16, 600 * p, 3400 * p), 0.55, 0.45)
        put(x, thud(0.24, 105 * p, 0.05), 0.72, 1.0)
        put(x, click(980 * p, 0.02, 1.0, 0.2), 0.725, 0.9)
        put(x, unit(ring(0.4, [520 * p, 870 * p, 1390 * p], 0.06, [1, 0.5, 0.3])), 0.73, 0.3)
        out.append(room(x, 0.3, 0.16, 2600))
    save('ShellLoad', out, level=0.26, fade=0.1)


@sound('MissileRise')
def missile_rise():
    length, overlap = 2.2, 0.35
    size = n(length + overlap)
    time = np.arange(size) / rate
    pump = low(saw(np.full(size, 96.0), 3, 0.006), 900) * (0.75 + 0.25 * np.sin(2 * np.pi * 11 * time))
    hiss = band(white(length + overlap)[:size], 1400, 6000) * 0.5
    groan = np.sin(2 * np.pi * (188 + 9 * np.sin(2 * np.pi * 0.9 * time)) * time)
    x = unit(pump) * 0.7 + unit(hiss) * 0.16 + groan * 0.12
    save('MissileRise', seamless(x, overlap), loop=True, level=0.22)


@sound('MissileLaunch')
def missile_launch():
    length = 5.6
    time = t(length)
    x = blank(length)
    x += unit(band(white(length), 300, 8000) * np.exp(-time / 0.05)) * 0.7
    x += drive(sweep(150 * np.exp(-time / 0.09) + 40) * np.exp(-time / 0.35), 2.8) * 0.55
    roar = (unit(band(white(length), 90, 1100)) + 0.75 * unit(band(white(length), 38, 130))) * curve([(0, 0.2), (0.12, 1), (1.6, 0.9), (3.6, 0.42), (5.6, 0)], length)
    crackle = band(white(length), 600, 5200) * (np.abs(low(white(length), 38)) ** 2)
    x += unit(roar) * 0.95
    x += unit(crackle) * 0.8 * curve([(0, 0.4), (0.2, 1), (1.8, 0.8), (4.2, 0.2), (5.6, 0)], length)
    x += unit(band(white(length), 1200, 9000)) * 0.12 * curve([(0, 1), (1.5, 0.6), (4, 0.1), (5.6, 0)], length)
    save('MissileLaunch', room(drive(x, 1.3), 1.8, 0.16, 2800), level=0.36, fade=1.2)


@sound('MissileAlarm')
def missile_alarm():
    x = blank(2.0)
    for i in range(4):
        size = 0.36
        time = t(size)
        tone = np.sign(np.sin(2 * np.pi * (760 if i % 2 == 0 else 980) * time)) * 0.5 + np.sin(2 * np.pi * (760 if i % 2 == 0 else 980) * time)
        put(x, low(tone, 3800) * env(size, 0.008, 0.28, 0.06), i * 0.42, 0.8)
    save('MissileAlarm', room(x, 0.7, 0.2, 2600), level=0.24, fade=0.3)
