from AUDIO_sons_web import *
from AUDIO_sons_web_toupeira import steels
from AUDIO_sons_web_deserto import splat, tears, wet

deere = 'JohnDeereTractor'
ursus = 'TractorUrsusC342engine'
washer = 'fsd_434660'
mower = 'fsd_431478'
chopper = 'fsd_235517'
draken = 'SaabJ35DDraken'
lift = 'fsd_162408'


def cyclic(x, length, over=0.25, slack=0.12):
    size, k, reach = n(length), n(over), n(slack)
    head = x[:k]
    best, spot = -9, size
    for i in range(size - reach, size + reach, 8):
        y = x[i:i + k]
        if len(y) < k: break
        c = np.dot(head, y) / np.sqrt(np.dot(head, head) * np.dot(y, y) + 1e-9)
        if c > best: best, spot = c, i
    out = x[:spot].copy()
    s = np.linspace(0, 1, k)
    out[:k] = head * s + x[spot:spot + k] * s[::-1]
    return out


@sound('GeneratorStart')
def generator_start():
    x = blank(2.15)
    put(x, high(web(washer, 9.62, 10.2, 1.05), 70), 0.0, 0.6)
    put(x, high(web(washer, 11.5, 11.75, 1.0), 70), 0.42, 0.5)
    run_ = high(web(washer, 17.55, 19.4, 1.1, 0, 0.3), 45)
    put(x, unit(run_), 0.52, 1.0)
    save('GeneratorStart', drive(unit(x), 1.4), level=0.24, fade=0.3)


@sound('GeneratorLoop')
def generator_loop():
    x = web(washer, 19.6, 22.4, 1.0, 0, 0.004)
    y = web('fsd_164306', 1.0, 3.8, 1.094, 0, 0.004)
    size = min(len(x), len(y))
    z = power(high(x[:size], 45)) + 0.45 * power(high(y[:size], 60))
    save('GeneratorLoop', cyclic(unit(z), 2.0), loop=True, level=0.22)


@sound('GeneratorStop')
def generator_stop():
    x = high(web(washer, 22.9, 26.0, 1.0, 0, 0.3), 45)
    y = ramped(x, ((0, 1.25), (0.5, 1.5), (1, 1.1)), 1.5)
    save('GeneratorStop', shape(even(y, 0.35), ((0, 1), (0.5, 0.6), (1, 0))), level=0.22, fade=0.3)


@sound('TractorIdle')
def tractor_idle():
    x = high(web(ursus, 4.0, 14.0, 0.84, 0, 0.004), 35)
    y = high(web('fsd_149193', 1.0, 11.0, 0.854, 0, 0.004), 40)
    size = min(len(x), len(y))
    z = power(x[:size]) + 0.75 * power(y[:size]) + 0.5 * power(low(x[:size], 130))
    save('TractorIdle', cyclic(drive(unit(z), 1.3), 4.3, 0.35, 0.2), loop=True, level=0.25)


@sound('TractorDrive')
def tractor_drive():
    x = high(web(deere, 6.35, 8.55, 1.0, 0, 0.004), 35)
    y = high(web(ursus, 6.0, 16.0, 2.45, 0, 0.004), 60)
    size = min(len(x), len(y))
    z = power(x[:size]) + 0.4 * power(y[:size]) + 0.3 * power(low(x[:size], 140))
    save('TractorDrive', cyclic(drive(unit(z), 1.4), 1.75), loop=True, level=0.26)


def reel_beat(k):
    x = blank(0.16)
    put(x, hit('fsd_340493', steels[k % len(steels)], 0.14, (0.8, 0.95)[k % 2]), 0, 0.5)
    put(x, high(hit('fsd_201228', (0.98, 1.55, 3.4, 5.35)[k % 4], 0.05, 1.1), 800), 0, 0.6)
    put(x, low(hit('fsd_93959', (1.06, 4.82)[k % 2], 0.12, 0.9), 500), 0, 0.6)
    return x


@sound('HarvesterBlades')
def harvester_blades():
    length, beats = 4.0, 36
    chain = power(high(seamless(web('Two_chainconveyor', 20, 20.0 + length + 0.6, 1.0, 0, 0.004), 0.6), 90))[:n(length)]
    head = power(high(seamless(web('Komatsu941Harvester', 58, 58 + (length + 0.5) * 1.2, 1.2, 0, 0.004), 0.5), 60))[:n(length)]
    x = chain * 0.8 + head * 0.5
    extra = np.zeros(len(x) + n(0.3))
    for i in range(beats): put(extra, reel_beat(i), i * length / beats, 3.2 if i % 2 else 2.4)
    extra[:n(0.3)] += extra[len(x):]
    save('HarvesterBlades', drive(unit(x + extra[:len(x)]), 1.6), loop=True, level=0.219)


@sound('HarvesterStart')
def harvester_start():
    length = 1.8
    x = blank(length)
    put(x, hit('fsd_400832', 0.9, 0.8, 0.9), 0, 0.9)
    put(x, hit('fsd_340493', steels[2], 0.4, 0.6), 0.01, 0.7)
    for at in (0.1, 0.42): put(x, shape(drive(web('fsd_110133', 0.12, 0.5, 0.33), 2.0)[:n(0.2)], ((0, 0), (0.04, 1), (0.9, 1), (1, 0))), at, 0.28)
    chain = ramped(web('Two_chainconveyor', 20, 26), ((0, 0.25), (0.8, 1.0), (1, 1.0)), length)
    motor = ramped(web('Komatsu941Harvester', 58, 64), ((0, 0.4), (0.8, 1.2), (1, 1.2)), length)
    rise = np.linspace(0, 1, n(length))
    x += (unit(chain) * 0.5 + unit(motor) * 0.45) * np.minimum(1, rise * 1.3)
    at, gap, i = 0.16, 0.3, 0
    while at < length - 0.12:
        put(x, reel_beat(i), at, 0.7)
        at += gap
        gap = max(1 / 9, gap * 0.82)
        i += 1
    save('HarvesterStart', drive(unit(x), 1.4), level=0.27, fade=0.25)


@sound('HarvesterGrind')
def harvester_grind():
    out = []
    for k in range(3):
        x = blank(1.2)
        for i in range(9):
            at = 0.04 * i + 0.008 * i * i * 0.5
            put(x, web(('fsd_403642', 'fsd_403643', 'fsd_403644', 'fsd_403645')[(i + k) % 4], 0.1, 0.4, 0.7 - 0.02 * i), at, 0.7 - 0.05 * i)
            if i % 3 == 0: put(x, splat(i // 3 + k, 0.35, 0.65), at, 0.8)
        put(x, shape(web('fsd_164747', 17 + 2 * k, 18.0 + 2 * k, 0.8), ((0, 0.7), (0.3, 1), (1, 0))), 0, 0.5)
        put(x, shape(high(web('Two_chainconveyor', 30 + k, 31.2 + k, 0.7), 60), ((0, 1), (0.6, 0.6), (1, 0))), 0, 0.45)
        put(x, wet((9.0, 10.0, 11.0)[k], 0.6, 0.6), 0.1, 0.5)
        out.append(drive(unit(x), 1.9)[:n(1.18)])
    save('HarvesterGrind', out, level=0.32, fade=0.25)


def spinner(points, length):
    a = power(high(ramped(web('fsd_104817', 5.0, 17.0), points, length), 180))
    b = power(high(ramped(web('fsd_128607', 14.4, 19.8), points, length), 120))
    return a * 0.8 + b * 0.45


@sound('MinigunSpinUp')
def minigun_spin_up():
    x = spinner(((0, 0.12), (0.4, 0.6), (1, 1.0)), 0.76)
    x = shape(unit(x), ((0, 0.2), (0.4, 0.75), (1, 1)))
    put(x, hit('fsd_340493', steels[1], 0.2, 1.1), 0, 0.5)
    save('MinigunSpinUp', x, level=0.2, fade=0.03)


@sound('MinigunSpinLoop')
def minigun_spin_loop():
    save('MinigunSpinLoop', cyclic(unit(spinner(((0, 1), (1, 1)), 2.6)), 2.04), loop=True, level=0.18)


@sound('MinigunSpinDown')
def minigun_spin_down():
    x = shape(unit(spinner(((0, 1.0), (0.35, 0.55), (0.75, 0.2), (1, 0.08)), 1.36)), ((0, 1), (0.45, 0.55), (1, 0.05)))
    for i, at in enumerate((0.78, 0.92, 1.08, 1.25)): put(x, high(hit('fsd_171510', 5.0, 0.05, 1.0), 400), at, 0.2 - 0.03 * i)
    save('MinigunSpinDown', x, level=0.18, fade=0.12)


shots = (('fsd_239138', 0.0, 0.0), ('fsd_239138', 1.13, 0.0), ('fsd_239138', 2.71, 0.0), ('fsd_148831', 0.19, 0.0), ('fsd_148831', 1.8, 0.0), ('fsd_148831', 2.88, 0.0))


def round_(k, length=0.12, pitch=1.0):
    key, a, _ = shots[k % len(shots)]
    x = tight(web(key, max(0, a - 0.02), a + length * pitch + 0.03, pitch, 0, 0.01), 0.35, 0.0015)[:n(length)]
    x = np.pad(x, (0, max(0, n(length) - len(x))))
    return unit(x) * drop(length, length * 0.4)[:len(x)]


@sound('MinigunShot')
def minigun_shot():
    out = []
    for k in range(4):
        x = blank(0.34)
        put(x, round_(k, 0.095, 1.1), 0, 1.0)
        put(x, unit(take('GunLmgClose', k))[:n(0.3)] * drop(0.3, 0.08)[:min(n(0.3), len(take('GunLmgClose', k)))], 0, 0.55)
        put(x, thud(0.1, 118, 0.02), 0, 0.4)
        out.append(drive(unit(x), 2.4))
    save('MinigunShot', out, level=0.36, fade=0.14)


@sound('MinigunFireLoop')
def minigun_fire_loop():
    size = n(2.0)
    x = np.zeros(size + n(0.2))
    for i in range(90):
        y = round_(int(A.rng.integers(6)), 0.092, A.rng.uniform(1.05, 1.2))
        put(x, y, i * 2.0 / 90, A.rng.uniform(0.8, 1.0))
        put(x, thud(0.09, 118, 0.018), i * 2.0 / 90, 0.35)
    x[:n(0.2)] += x[size:]
    x = drive(unit(x[:size]), 2.0)
    motor = cyclic(unit(spinner(((0, 1), (1, 1)), 2.6)), 2.0)
    x += np.resize(motor, size) * 0.08 * np.minimum(1, np.minimum(np.arange(size), size - np.arange(size)) / n(0.02))
    save('MinigunFireLoop', x, loop=True, level=0.34)


@sound('Missile')
def missile():
    out = []
    for k in range(2):
        x = blank(0.98)
        put(x, hit(('fsd_404434', 'fsd_404435')[k], (5.9, 8.75)[k], 0.45, 0.55, 0.2), 0, 0.8)
        put(x, shape(web(lift, 2 + 2 * k, 3.2 + 2 * k, 1.2), ((0, 0.5), (0.04, 1), (0.3, 0.6), (1, 0))), 0, 0.8)
        put(x, thud(0.25, 90, 0.06), 0, 0.7)
        out.append(drive(unit(x), 1.6))
    save('Missile', out, level=0.28, fade=0.25)


@sound('RocketFly')
def rocket_fly():
    size = 4.6
    jet = power(web(lift, 1.0, 1.0 + size, 1.0, 0, 0.004))
    burn = power(web('fsd_33943', 4.0, 4.0 + size, 1.0, 0, 0.004))
    x = jet + burn * 0.5 + power(high(web(draken, 12, 12 + size, 1.0, 0, 0.004), 1200)) * 0.25
    save('RocketFly', seamless(x, 0.6), loop=True, level=0.22)


@sound('MissileLaunch')
def missile_launch():
    length = 7.4
    x = blank(length)
    put(x, unit(tight(web('fsd_182797', 0.5, 3.0, 0.85, 0, 1.2), 0.3, 0.001)), 0, 0.8)
    put(x, hit('Explosions_LS100150', 0.36, 0.9, 0.6), 0, 0.6)
    put(x, thud(1.0, 42, 0.25), 0, 0.8)
    roar_ = unit(web(lift, 0.6, 9.9, 0.8, 0, 2.0)[:n(length)])
    put(x, shape(roar_, ((0, 0.4), (0.03, 1), (0.25, 0.9), (0.55, 0.4), (1, 0))), 0, 1.0)
    burn = unit(web(draken, 11.2, 17.0, 0.85, 0, 1.0))
    put(x, shape(burn, ((0, 0.3), (0.04, 1), (0.4, 0.5), (1, 0))), 0.02, 0.6)
    crackle = unit(high(web('fsd_33943', 3.4, 10.4, 0.8, 0, 2.0), 300))
    put(x, shape(crackle, ((0, 0.5), (0.1, 1), (0.6, 0.3), (1, 0)))[:n(length)], 0.05, 0.4)
    save('MissileLaunch', drive(unit(x), 2.0), level=0.289, fade=2.0)


@sound('MissileRise')
def missile_rise():
    size = 4.0
    lifts = power(web('Hydraulic_lift_pushing_up', 5.0, 5.0 + size * 1.0, 1.0, 0, 0.004))
    x = lifts + power(fill(web('fsd_118717', 0.5, 2.36, 0.62, 0, 0.004), size))[:len(lifts)] * 0.45
    save('MissileRise', seamless(x, 0.5), loop=True, level=0.22)


@sound('MissileAlarm')
def missile_alarm():
    x = blank(2.7)
    for i in range(4):
        y = web('fsd_110133', (0.1, 1.15)[i % 2] + 0.02, (0.1, 1.15)[i % 2] + 0.45, (0.3, 0.385)[i % 2])
        y = drive(unit(y), 2.2)[:n(0.36)]
        put(x, shape(low(y, 4200), ((0, 0), (0.02, 1), (0.9, 1), (1, 0))), i * 0.42, 0.8)
    save('MissileAlarm', room(x, 0.7, 0.2, 2600)[:n(2.7)], level=0.24, fade=0.3)


@sound('TornadoAlarm')
def tornado_alarm():
    x = web('fsd_46092', 0.12, 12.5, 0.95, 0, 2.0)
    x = low(high(x, 230), 4200)
    save('TornadoAlarm', shape(unit(x), ((0, 0.3), (0.2, 1), (0.75, 1), (1, 0))), level=0.22, fade=1.5)


@sound('TornadoRoar')
def tornado_roar():
    size = 21.0
    jet = power(low(fill(web(lift, 0.8, 9.6, 0.42), size), 650))
    fall = power(low(fill(web('DragonsMouth', 8, 76, 0.5), size), 300))
    gale_ = power(band(fill(web('fsd_213037', 1, 25, 0.6), size), 60, 900))
    train = power(low(fill(web('fsd_57787', 1, 17, 0.45), size), 420))
    x = jet * 0.9 * wander(size, 2.2, 0.5, 0.4) + fall * 0.8 + gale_ * 0.7 * wander(size, 1.2, 0.7, 0.2) + train * 0.45 * wander(size, 0.7, 0.8, 0.1)
    save('TornadoRoar', seamless(high(drive(unit(x), 1.7), 30), 2.5), loop=True, level=0.27)


@sound('TornadoHowl')
def tornado_howl():
    size = 17.5
    wind = power(fill(web('fsd_256862', 2, 22, 1.0), size))
    howl = power(high(fill(web('wc_Howling_wind', 30, 60, 1.05), size), 150))
    jet = power(low(fill(web(lift, 0.8, 9.6, 0.7), size), 1400))
    x = wind * 0.7 + howl * 0.8 * wander(size, 1.6, 0.7, 0.2) + jet * 0.7 * wander(size, 3.5, 0.6, 0.2)
    scraps = pieces('fsd_352181', (2.66, 3.58), 0.6, 0.8) + pieces('fsd_31236', (7.3, 7.6, 8.05), 0.8, 0.8) + pieces('fsd_93959', (1.06, 6.18), 0.5, 0.6) + pieces('fsd_78484', (0.42, 3.52), 0.7, 0.8) + pieces('fsd_400832', (0.85,), 0.9, 0.8)
    at = 0.1
    while at < size - 1.2:
        put(x, low(scraps[A.rng.integers(len(scraps))], 3800), at, A.rng.uniform(0.7, 2.4))
        at += A.rng.exponential(0.32) + 0.05
    save('TornadoHowl', seamless(drive(unit(x), 1.7), 2.2), loop=True, level=0.27)


chops = None


def blades():
    global chops
    if chops is None:
        x = web(chopper, 13.5, 17.6)
        chops = []
        e = low(x ** 2, 60, 1)
        gap = n(0.1)
        i = 0
        while i < len(x) - n(0.2):
            j = i + int(np.argmax(e[i:i + n(0.23)]))
            if e[j] > e.max() * 0.12: chops.append(unit(shape(high(x[max(0, j - n(0.03)):j + n(0.09)], 40), ((0, 0), (0.15, 1), (0.6, 0.6), (1, 0)))))
            i = j + gap
    return chops


def whirl(length, pace, loudness):
    x = blank(length + 0.3)
    grains = blades()
    phase = np.cumsum(pace) / rate
    marks = np.searchsorted(phase, np.arange(1, int(phase[-1]) + 1))
    for i, m in enumerate(marks):
        p = np.interp(pace[min(m, len(pace) - 1)], (0.7, 11.5), (0.62, 0.85))
        y = speed(grains[i % len(grains)], p)
        put(x, unit(y) + 0.9 * unit(low(y, 180)), m / rate, loudness[min(m, len(loudness) - 1)])
    return x[:n(length)]


@sound('RotorStart')
def rotor_start():
    length = 4.6
    pace = curve([(0, 0.8), (1.5, 4), (3.6, 10), (4.6, 11.5)], length)
    x = whirl(length, pace, curve([(0, 0.15), (1.5, 0.5), (3.6, 0.9), (4.6, 1)], length))
    whine = unit(high(ramped(web(draken, 40, 95), ((0, 0.3), (0.55, 0.9), (1, 1.1)), length), 500))
    air = unit(ramped(web('fsd_181071', 2, 20), ((0, 0.4), (1, 1.0)), length))
    x = unit(x) + whine * 0.3 * curve([(0, 0.1), (0.8, 0.8), (3.2, 1), (4.6, 0.6)], length) + air * 0.3 * curve([(0, 0), (4.6, 1)], length)
    save('RotorStart', drive(unit(x), 1.3), level=0.25, fade=0.35)


@sound('RotorStop')
def rotor_stop():
    length = 4.8
    pace = curve([(0, 11.5), (2, 6), (3.8, 2), (4.8, 0.7)], length)
    x = whirl(length, pace, curve([(0, 1), (2, 0.6), (4, 0.22), (4.8, 0.05)], length))
    whine = unit(high(ramped(web(draken, 40, 95), ((0, 1.1), (0.6, 0.45), (1, 0.18)), length), 300))
    air = unit(ramped(web('fsd_181071', 2, 20), ((0, 1.0), (1, 0.4)), length))
    x = unit(x) + whine * 0.28 * curve([(0, 0.7), (2, 0.6), (4.8, 0)], length) + air * 0.3 * curve([(0, 1), (3, 0.1), (4.8, 0)], length)
    save('RotorStop', drive(unit(x), 1.3), level=0.23, fade=0.5)
