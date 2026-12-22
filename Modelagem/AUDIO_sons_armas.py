import AUDIO_sons as A
from AUDIO_sons import *


def unit(x):
    return x / max(1e-9, np.abs(x).max())


def click(freq=2600, tau=0.006, body=0.5, length=0.09):
    x = ring(length, [freq, freq * 1.52, freq * 2.31, freq * 3.7], tau, [1, 0.7, 0.5, 0.3])
    x += band(white(length), 1500, 9000) * drop(length, 0.0022) * 0.9
    x += body * np.sin(2 * np.pi * 210 * t(length)) * drop(length, 0.014)
    return x / np.abs(x).max()


def scrape(length, a, b, shape=None, grain=70):
    x = band(white(length), a, b)
    ticks = np.repeat(A.rng.random(int(length * grain * 8) + 2), n(1 / (grain * 8)) + 1)[:n(length)]
    e = env(length, length * 0.25, length * 0.25, length * 0.5, 1.4) if shape is None else shape
    x = x * (0.45 + 0.55 * ticks) * e
    return x / np.abs(x).max()


def thud(length=0.16, freq=140, tau=0.035):
    time = t(length)
    x = sweep(freq * (0.75 + 0.6 * np.exp(-time / 0.012))) * np.exp(-time / tau)
    x += low(white(length), 1300) * drop(length, 0.012) * 0.6
    return x / np.abs(x).max()


@sound('MagOut')
def mag_out():
    out = []
    for k in range(3):
        p = [1, 0.94, 1.06][k]
        x = blank(0.46)
        put(x, click(3000 * p, 0.005, 0.3), 0.01, 0.75)
        put(x, scrape(0.17, 900 * p, 5200 * p), 0.05, 0.42)
        put(x, speed(take('ReloadStart', k), 1.05 * p), 0.03, 0.55)
        put(x, thud(0.12, 230 * p, 0.022), 0.19, 0.38)
        out.append(room(x, 0.12, 0.10))
    save('MagOut', out, level=0.2)


@sound('MagIn')
def mag_in():
    out = []
    for k in range(3):
        p = [1, 0.95, 1.05][k]
        x = blank(0.42)
        put(x, scrape(0.10, 800 * p, 4200 * p), 0.0, 0.36)
        put(x, thud(0.16, 165 * p, 0.03), 0.10, 0.85)
        put(x, click(2100 * p, 0.007, 0.7), 0.102, 0.8)
        put(x, click(3400 * p, 0.004, 0.2), 0.128, 0.5)
        put(x, speed(take('ReloadEnd', k), 0.95 * p), 0.085, 0.45)
        out.append(room(x, 0.12, 0.12))
    save('MagIn', out, level=0.23)


@sound('SlideRack')
def slide_rack():
    out = []
    for k in range(3):
        p = [1, 0.95, 1.04][k]
        gap = [0.17, 0.19, 0.16][k]
        x = blank(0.52)
        put(x, take('BoltOpen', k)[:n(0.2)], 0.0, 0.7)
        put(x, scrape(0.10, 1300 * p, 7000 * p), 0.03, 0.4)
        put(x, click(2500 * p, 0.007, 0.4), 0.10, 0.5)
        put(x, scrape(0.05, 1500 * p, 8000 * p), gap, 0.35)
        put(x, click(1800 * p, 0.010, 0.9, 0.14), gap + 0.045, 1.0)
        put(x, thud(0.12, 190 * p, 0.02), gap + 0.045, 0.6)
        out.append(room(x, 0.14, 0.13))
    save('SlideRack', out, level=0.24)


@sound('ShellInsert')
def shell_insert():
    out = []
    for k in range(4):
        p = [1, 0.93, 1.07, 0.97][k]
        x = blank(0.26)
        put(x, click(1500 * p, 0.008, 0.6), 0.005, 0.5)
        put(x, scrape(0.09, 700 * p, 3600 * p), 0.02, 0.45)
        put(x, thud(0.10, 250 * p, 0.018), 0.10, 0.8)
        put(x, click(2900 * p, 0.005, 0.2), 0.115, 0.7)
        out.append(room(x, 0.1, 0.1))
    save('ShellInsert', out, level=0.2)


@sound('CylinderOpen')
def cylinder_open():
    out = []
    for k in range(2):
        p = [1, 0.95][k]
        x = blank(0.5)
        put(x, click(2700 * p, 0.006, 0.5), 0.0, 0.8)
        put(x, click(1500 * p, 0.012, 0.6, 0.14), 0.055, 0.7)
        at = 0.10
        for i in range(6):
            put(x, click(3300 * p * (1 - 0.02 * i), 0.004, 0.1, 0.05), at, 0.42 * 0.86 ** i)
            at += 0.032 + 0.009 * i
        out.append(room(x, 0.12, 0.1))
    save('CylinderOpen', out, level=0.2)


@sound('CylinderClose')
def cylinder_close():
    out = []
    for k in range(2):
        p = [1, 0.96][k]
        x = blank(0.38)
        for i in range(3):
            put(x, click(3200 * p, 0.004, 0.1, 0.05), 0.0 + i * 0.028, 0.35)
        put(x, click(1600 * p, 0.011, 1.0, 0.14), 0.095, 1.0)
        put(x, thud(0.14, 200 * p, 0.024), 0.095, 0.7)
        put(x, click(3600 * p, 0.004, 0.1), 0.118, 0.4)
        out.append(room(x, 0.12, 0.12))
    save('CylinderClose', out, level=0.23)


def plate(length, scale, tau):
    return ring(length, [310 * scale, 487 * scale, 742 * scale, 1130 * scale, 1690 * scale, 2470 * scale, 3520 * scale], tau, [0.8, 1, 0.8, 0.7, 0.5, 0.4, 0.3])


@sound('CoverOpen')
def cover_open():
    out = []
    for k in range(2):
        p = [1, 1.05][k]
        x = blank(0.62)
        put(x, click(2200 * p, 0.007, 0.5), 0.0, 0.8)
        squeal = band(saw(curve([(0, 520), (0.12, 690), (0.2, 640)], 0.2) * p, 2), 600, 4200) * env(0.2, 0.03, 0.08, 0.09)
        put(x, squeal / np.abs(squeal).max(), 0.06, 0.10)
        put(x, scrape(0.16, 900, 5200), 0.06, 0.3)
        put(x, plate(0.3, p, 0.06), 0.25, 0.32)
        put(x, thud(0.14, 170, 0.025), 0.25, 0.7)
        out.append(room(x, 0.16, 0.13))
    save('CoverOpen', out, level=0.22)


@sound('CoverClose')
def cover_close():
    out = []
    for k in range(2):
        p = [0.95, 1][k]
        x = blank(0.5)
        put(x, scrape(0.08, 800, 4000), 0.0, 0.25)
        put(x, plate(0.36, p, 0.075), 0.08, 0.42)
        put(x, thud(0.2, 130, 0.04), 0.08, 1.0)
        put(x, click(1700 * p, 0.010, 0.8, 0.12), 0.08, 0.8)
        put(x, click(2900 * p, 0.005, 0.3), 0.16, 0.6)
        out.append(room(x, 0.16, 0.14))
    save('CoverClose', out, level=0.25)


@sound('BeltPull')
def belt_pull():
    out = []
    for k in range(2):
        x = blank(0.62)
        at = 0.0
        for i in range(11):
            f = A.rng.uniform(2600, 4300)
            put(x, ring(0.09, [f, f * 1.38, f * 2.1], 0.016), at, A.rng.uniform(0.35, 0.8) * (0.5 + 0.5 * np.sin(np.pi * i / 10)))
            put(x, click(f * 0.6, 0.004, 0.3, 0.05), at + 0.006, 0.4)
            at += A.rng.uniform(0.03, 0.052)
        put(x, thud(0.12, 210, 0.02), 0.44, 0.6)
        put(x, click(2000, 0.008, 0.6), 0.44, 0.7)
        out.append(room(x, 0.12, 0.1))
    save('BeltPull', out, level=0.21)


@sound('RocketLoad')
def rocket_load():
    out = []
    for k in range(2):
        p = [1, 0.94][k]
        x = blank(0.72)
        slide = band(white(0.34), 300 * p, 1900 * p) * env(0.34, 0.1, 0.12, 0.12)
        hollow = band(white(0.34), 330 * p, 420 * p) * env(0.34, 0.1, 0.14, 0.1)
        put(x, slide / np.abs(slide).max(), 0.0, 0.4)
        put(x, hollow / np.abs(hollow).max(), 0.02, 0.35)
        put(x, thud(0.28, 95 * p, 0.06), 0.33, 1.0)
        put(x, ring(0.3, [240 * p, 395 * p, 610 * p, 1050 * p], 0.07), 0.33, 0.35)
        put(x, click(1500 * p, 0.012, 0.7, 0.14), 0.46, 0.8)
        out.append(room(x, 0.2, 0.18))
    save('RocketLoad', out, level=0.24)


@sound('GunFoley')
def gun_foley():
    out = []
    for k in range(3):
        x = blank(0.34)
        cloth = band(white(0.3), 500, 3800) * env(0.3, 0.07, 0.05, 0.18)
        put(x, cloth / np.abs(cloth).max(), 0.0, 0.55)
        for i in range(3):
            put(x, click(A.rng.uniform(2200, 3800), 0.004, 0.2, 0.05), A.rng.uniform(0.02, 0.2), A.rng.uniform(0.15, 0.35))
        out.append(x)
    save('GunFoley', out, level=0.14)


@sound('RailCharge')
def rail_charge():
    length = 1.0
    time = t(length)
    f = curve([(0, 90), (0.5, 330), (0.85, 980), (1, 1240)], length)
    x = saw(f, 3, 0.006) * 0.4
    x = low(x, 3800)
    x += np.sin(2 * np.pi * np.cumsum(f * 3.01) / rate) * 0.18 * (time / length) ** 2
    x *= 0.55 + 0.45 * np.sin(2 * np.pi * np.cumsum(curve([(0, 9), (1, 46)], length)) / rate)
    sub = np.sin(2 * np.pi * np.cumsum(curve([(0, 45), (1, 82)], length)) / rate)
    x += sub * 0.4
    for i in range(26):
        at = length * A.rng.random() ** 0.6
        c = high(white(0.02), 2500) * drop(0.02, 0.003)
        put(x, c, at, 0.10 + 0.22 * at)
    save('RailCharge', x * (0.12 + 0.88 * (time / length) ** 1.5), level=0.24, fade=0.02)


@sound('RailShot')
def rail_shot():
    out = []
    for k in range(3):
        length = 2.1
        p = [1, 0.96, 1.04][k]
        time = t(length)
        x = blank(length)
        crack = high(white(0.05), 1200) * drop(0.05, 0.006)
        put(x, crack / np.abs(crack).max(), 0, 1.0)
        put(x, take('GunFiftyClose', k), 0, 0.85)
        zap = sweep(4200 * p * np.exp(-t(0.4) / 0.05) + 130) * drop(0.4, 0.075)
        put(x, drive(zap, 2.4), 0.0, 0.62)
        boom = sweep(95 * np.exp(-time / 0.35) + 34) * np.exp(-time / 0.34)
        x += drive(boom, 1.8) * 0.72
        arcs = band(white(length), 1800, 9000) * np.exp(-time / 0.22) * (A.rng.random(len(time)) > 0.985).astype(float)
        x += fftconvolve(arcs, drop(0.01, 0.0016))[:len(x)] * 0.22
        x += ring(length, [618 * p, 927 * p, 1482 * p, 2211 * p], 0.42) * 0.09
        out.append(room(drive(x, 2.6), 1.6, 0.22, 2600)[:n(2.6)])
    save('RailShot', out, level=0.5, fade=0.5)


@sound('FlamerStart')
def flamer_start():
    length = 0.7
    x = band(brown(length), 90, 2600) * env(length, 0.09, 0.1, 0.5)
    x = drive(x / np.abs(x).max(), 2) * 0.8
    put(x, high(white(0.16), 3000) * env(0.16, 0.01, 0.05, 0.1) * 0.22, 0)
    put(x, click(3000, 0.004, 0.2), 0.0, 0.5)
    put(x, thud(0.3, 85, 0.09), 0.06, 0.6)
    save('FlamerStart', x, level=0.28)


def roar(length, top=3000):
    base = band(brown(length), 60, 1100)
    base /= np.sqrt((base ** 2).mean())
    jet = band(pink(length), 500, top)
    jet /= np.sqrt((jet ** 2).mean())
    hiss = high(white(length), 4500)
    flutter = low(white(length), 17, 1)
    flutter = 1 + 0.42 * flutter / np.abs(flutter).max()
    slow = low(white(length), 3, 1)
    slow = 1 + 0.25 * slow / np.abs(slow).max()
    return drive((base * flutter * 0.8 + jet * slow * 0.42 + hiss * 0.05 * slow) * 0.55, 1.6)


@sound('FlamerLoop')
def flamer_loop():
    save('FlamerLoop', seamless(roar(4.6), 0.6), loop=True, level=0.24)


@sound('FlamerStop')
def flamer_stop():
    length = 0.9
    x = roar(length) * env(length, 0.005, 0.02, 0.4, 2)
    hiss = high(white(length), 2500) * env(length, 0.05, 0.05, 0.6, 2) * 0.10
    x = x + hiss
    for i in range(5):
        put(x, low(brown(0.06), 900) * drop(0.06, 0.012) * 0.25, 0.32 + i * 0.09 + A.rng.random() * 0.04, 0.5)
    save('FlamerStop', x, level=0.22)


def motor(freq, length):
    x = low(saw(freq, 2, 0.003), 2600) * 0.45
    x += np.sin(2 * np.pi * np.cumsum(freq * 6.02) / rate) * 0.16
    x += np.sin(2 * np.pi * np.cumsum(freq * 9.07) / rate) * 0.07
    ticks = (np.cumsum(freq) / rate * 1.0) % 1
    x += band(white(length), 1800, 7000) * np.exp(-ticks * 9) * 0.28
    return x


@sound('MinigunSpinUp')
def spin_up():
    length = 0.75
    f = curve([(0, 14), (0.3, 62), (0.75, 118)], length)
    x = motor(f, length) * curve([(0, 0.2), (0.3, 0.75), (0.75, 1)], length)
    put(x, click(1700, 0.01, 0.7, 0.12), 0, 0.9)
    save('MinigunSpinUp', x, level=0.2, fade=0.03)


@sound('MinigunSpinLoop')
def spin_loop():
    length = 2.4
    x = motor(np.full(n(length), 118.0), length)
    save('MinigunSpinLoop', seamless(x, 0.35593, True), loop=True, level=0.18)


@sound('MinigunSpinDown')
def spin_down():
    length = 1.35
    f = curve([(0, 118), (0.4, 66), (1, 22), (1.35, 9)], length)
    x = motor(f, length) * curve([(0, 1), (0.6, 0.55), (1.35, 0.08)], length)
    save('MinigunSpinDown', x, level=0.18, fade=0.1)


def burst_round(k, pitch=1.0):
    x = speed(take('GunLmgClose', k), 1.12 * pitch)[:n(0.12)].copy()
    x *= drop(len(x) / rate, 0.045)[:len(x)]
    put(x, thud(0.1, 120, 0.02), 0, 0.5)
    put(x, high(white(0.03), 2500) * drop(0.03, 0.004), 0, 0.22)
    return x


@sound('MinigunShot')
def minigun_shot():
    save('MinigunShot', [room(drive(unit(burst_round(k, [1, 0.96, 1.04, 1.0][k])), 3), 0.3, 0.12, 2600)[:n(0.32)] for k in range(4)], level=0.36, fade=0.12)


@sound('MinigunFireLoop')
def minigun_loop():
    size = n(2.0)
    x = np.zeros(size + n(0.2))
    step = 2.0 / 90
    for i in range(90):
        put(x, burst_round(i, A.rng.uniform(0.96, 1.04)), i * step, A.rng.uniform(0.82, 1.0))
    x[:n(0.2)] += x[size:size + n(0.2)]
    x = drive(x[:size] / np.abs(x).max(), 2.2)
    save('MinigunFireLoop', x + motor(np.full(size, 117.0), 2.0) * 0.12, loop=True, level=0.34)


@sound('RocketLaunch')
def rocket_launch():
    out = []
    for k in range(2):
        length = 1.7
        p = [1, 0.95][k]
        x = blank(length)
        put(x, take('Explosion', k)[:n(0.5)] * drop(0.5, 0.1)[:n(0.5)], 0, 0.75)
        put(x, thud(0.4, 72 * p, 0.12), 0, 0.9)
        jet = roar(length, 5200) * curve([(0, 0), (0.03, 1), (0.25, 0.85), (1.7, 0)], length)
        whoosh = band(white(length), 700, 5000) * curve([(0, 0), (0.04, 1), (0.5, 0.35), (1.7, 0)], length)
        x += jet * 0.8 + whoosh / np.abs(whoosh).max() * 0.4
        out.append(room(x, 0.8, 0.14, 2500)[:n(2.1)])
    save('RocketLaunch', out, level=0.38, fade=0.4)


@sound('RocketFly')
def rocket_fly():
    length = 2.7
    x = roar(length, 6500) + band(white(length), 1800, 6000) * 0.12
    x += np.sin(2 * np.pi * 212 * t(length)) * 0.05
    save('RocketFly', seamless(x, 0.4), loop=True, level=0.22)


def beam(length):
    time = t(length)
    x = np.zeros(len(time))
    for f, g in ((55, 0.7), (82.41, 0.45), (110, 0.55), (164.81, 0.35), (220, 0.25), (329.63, 0.16)):
        x += saw(np.full(len(time), f), 3, 0.005) * g
    x = low(x, 1500) * (0.86 + 0.14 * np.sin(2 * np.pi * 7 * time))
    for f, r in ((880, 3), (1318.5, 5), (1760, 4), (2637, 6)):
        x += np.sin(2 * np.pi * f * time) * 0.10 * (0.5 + 0.5 * np.sin(2 * np.pi * r * time + f)) ** 2
    air = band(white(length), 2500, 9000)
    x += air / np.abs(air).max() * 0.22
    fizz = low(white(length), 40, 1)
    x *= 1 + 0.10 * fizz / np.abs(fizz).max()
    return drive(x * 0.5, 1.5)


@sound('BeamLoop')
def beam_loop():
    save('BeamLoop', seamless(beam(4.5), 0.5), loop=True, level=0.24)


@sound('BeamStart')
def beam_start():
    length = 0.8
    x = beam(length) * curve([(0, 0), (0.12, 0.5), (0.22, 1), (0.8, 0)], length)
    rise = sweep(curve([(0, 180), (0.16, 1500), (0.8, 900)], length)) * curve([(0, 0), (0.15, 0.7), (0.4, 0)], length)
    x += rise * 0.4
    put(x, thud(0.4, 78, 0.12), 0.15, 0.9)
    put(x, high(white(0.1), 2500) * drop(0.1, 0.015), 0.15, 0.3)
    save('BeamStart', x, level=0.3, fade=0.2)


@sound('BeamStop')
def beam_stop():
    length = 1.0
    x = beam(length) * curve([(0, 0.8), (0.08, 0.4), (0.5, 0)], length)
    x += sweep(curve([(0, 900), (0.5, 160), (1, 70)], length)) * curve([(0, 0.7), (0.3, 0.35), (1, 0)], length) * 0.55
    save('BeamStop', room(x, 0.8, 0.2)[:n(1.4)], level=0.24, fade=0.4)


@sound('BeamHit')
def beam_hit():
    length = 2.5
    x = band(white(length), 900, 8000) * 0.25
    pops = (A.rng.random(n(length)) > 0.9985) * A.rng.uniform(0.3, 1, n(length))
    x += fftconvolve(pops, band(white(0.03), 700, 6000) * drop(0.03, 0.006))[:n(length)] * 0.7
    base = band(brown(length), 60, 500)
    x += base / np.abs(base).max() * 0.5
    save('BeamHit', seamless(x, 0.35), loop=True, level=0.2)


@sound('OrbitalAlarm')
def orbital_alarm():
    length = 1.6
    time = t(length)
    f = np.where((time % 0.8) < 0.4, 660.0, 495.0)
    x = drive(saw(f, 2, 0.004) + 0.5 * saw(f / 2, 1), 1.4)
    x = band(x, 320, 3200) * np.minimum(1, (0.4 - (time % 0.4)) / 0.02) * np.minimum(1, (time % 0.4) / 0.01)
    save('OrbitalAlarm', room(x, 1.4, 0.3, 2400)[:n(2.5)], level=0.25, fade=0.7)


@sound('OrbitalCharge')
def orbital_charge():
    length = 6.0
    time = t(length)
    rise = (time / length)
    f = 34 * 2 ** (rise * 1.6)
    x = drive(saw(f, 4, 0.01), 1.3) * 0.4
    x = low(x, 900) + np.sin(2 * np.pi * np.cumsum(f) / rate) * 0.5
    for k, m in enumerate((8, 12, 16.02, 24)):
        x += np.sin(2 * np.pi * np.cumsum(f * m) / rate) * 0.07 * rise ** 2 * (0.6 + 0.4 * np.sin(2 * np.pi * np.cumsum(3 + 20 * rise + k) / rate))
    air = band(white(length), 600, 7000)
    x += air / np.abs(air).max() * 0.5 * rise ** 3
    x *= 0.10 + 0.90 * rise ** 1.4
    tremor = band(brown(length), 25, 140)
    x += tremor / np.abs(tremor).max() * 0.45 * rise
    save('OrbitalCharge', x, level=0.36, fade=0.03)


@sound('OrbitalBeam')
def orbital_beam():
    length = 5.2
    time = t(length)
    core = drive(saw(np.full(len(time), 41.2), 5, 0.012) * 0.8 + saw(np.full(len(time), 61.8), 3, 0.01) * 0.5, 3)
    core = low(core, 700)
    gust = band(brown(length), 30, 900)
    gust /= np.sqrt((gust ** 2).mean())
    shake = low(white(length), 14, 1)
    shake = 1 + 0.5 * shake / np.abs(shake).max()
    sizzle = band(white(length), 2200, 11000)
    sizzle /= np.sqrt((sizzle ** 2).mean())
    crackle = (A.rng.random(len(time)) > 0.9992) * A.rng.uniform(0.4, 1, len(time))
    crackle = fftconvolve(crackle, band(white(0.08), 200, 5000) * drop(0.08, 0.018))[:len(time)]
    choir = sum(np.sin(2 * np.pi * f * time + f) * g for f, g in ((329.6, 0.10), (493.9, 0.08), (659.3, 0.06), (987.8, 0.04)))
    x = core * 0.55 + gust * shake * 0.36 + sizzle * shake * 0.05 + crackle * 0.55 + choir * (0.7 + 0.3 * np.sin(2 * np.pi * 5 * time))
    save('OrbitalBeam', seamless(drive(x, 1.5), 0.6), loop=True, level=0.36)


@sound('OrbitalImpact')
def orbital_impact():
    length = 7.5
    time = t(length)
    x = blank(length)
    crack = white(0.12) * drop(0.12, 0.02)
    put(x, crack / np.abs(crack).max(), 0, 0.8)
    put(x, speed(take('Explosion', 0), 0.52), 0.0, 1.0)
    put(x, speed(take('Explosion', 2), 0.7), 0.09, 0.7)
    put(x, speed(take('ExplosionFar', 1), 0.62), 0.25, 0.9)
    x += drive(sweep(120 * np.exp(-time / 0.5) + 27) * np.exp(-time / 1.1), 2.2) * 0.95
    roll = band(brown(length), 28, 420)
    swell = low(white(length), 5, 1)
    x += roll / np.abs(roll).max() * (1 + 0.6 * swell / np.abs(swell).max()) * np.exp(-time / 2.4) * 0.7
    for i in range(46):
        at = 0.5 + A.rng.exponential(1.2)
        f = A.rng.uniform(300, 1700)
        put(x, band(white(0.09), f, f * 2.6) * drop(0.09, 0.02), at, 0.16 * np.exp(-at / 2.4))
    save('OrbitalImpact', drive(x, 2.4), level=0.5, fade=2.0)
