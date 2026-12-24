from AUDIO_sons_web import *
from AUDIO_sons_web_toupeira import steels
from AUDIO_sons_web_maquinas import cyclic

carbine = 'fsd_198952'
pump = 'fsd_145209'
inserts = (1.24, 1.79, 2.32, 2.85, 3.38, 3.91, 4.45)
snaps = (1.38, 2.6, 3.5, 4.46, 11.95)


def metal(a, length=0.12, pitch=1.0, floor=180):
    return high(hit(carbine, a, length, pitch, 0.25), floor)


def slide_(a, b, pitch=1.0, floor=250):
    return shape(high(web(pump, a, b, pitch, 0, 0.02), floor), ((0, 0.3), (0.5, 1), (1, 0.3)))


@sound('ShellInsert')
def shell_insert():
    out = []
    for k in range(4):
        x = blank(0.36)
        put(x, slide_(inserts[k] - 0.12, inserts[k] - 0.02, 1.0), 0.0, 0.3)
        put(x, high(hit(pump, inserts[k], 0.14, (1.0, 0.94, 1.06, 0.97)[k], 0.3), 120), 0.108, 1.0)
        out.append(x)
    save('ShellInsert', out, level=0.264, fade=0.08)


@sound('CylinderOpen')
def cylinder_open():
    out = []
    for k in range(2):
        x = blank(0.6)
        put(x, metal(snaps[k], 0.06, 1.25), 0, 0.8)
        put(x, metal(snaps[k + 1], 0.09, 0.95), 0.055, 0.7)
        at = 0.10
        for i in range(6):
            put(x, high(hit('fsd_171510', 5.0 + 0.0 * i, 0.04, 1.5 * (1 - 0.02 * i)), 900), at, 0.4 * 0.86 ** i)
            at += 0.032 + 0.009 * i
        out.append(x)
    save('CylinderOpen', out, level=0.2, fade=0.1)


@sound('CylinderClose')
def cylinder_close():
    out = []
    for k in range(2):
        x = blank(0.48)
        for i in range(3): put(x, high(hit('fsd_171510', 5.0, 0.03, 1.6), 900), i * 0.028, 0.3)
        put(x, metal(snaps[k + 2], 0.055, 0.92, 120), 0.095, 1.0)
        put(x, high(hit('fsd_340493', steels[k], 0.12, 1.3), 300), 0.095, 0.4)
        put(x, thud(0.12, 200, 0.022), 0.095, 0.4)
        out.append(x)
    save('CylinderClose', out, level=0.23, fade=0.1)


@sound('CoverOpen')
def cover_open():
    out = []
    for k in range(2):
        x = blank(0.76)
        put(x, metal(snaps[k + 1], 0.08, 1.1), 0, 0.7)
        put(x, slide_((6.68, 10.55)[k], (6.86, 10.73)[k], 0.9), 0.05, 0.5)
        put(x, high(hit('fsd_340493', steels[k + 2], 0.3, 0.95), 160), 0.25, 0.6)
        put(x, metal((8.62, 6.72)[k], 0.2, 0.85, 110), 0.25, 0.9)
        out.append(x)
    save('CoverOpen', out, level=0.22, fade=0.15)


@sound('CoverClose')
def cover_close():
    out = []
    for k in range(2):
        x = blank(0.66)
        put(x, slide_((6.68, 10.55)[k], (6.76, 10.63)[k], 1.0), 0, 0.4)
        put(x, hit('fsd_340493', steels[k + 4], 0.35, 0.72), 0.08, 0.8)
        put(x, metal((6.72, 8.62)[k], 0.22, 0.8, 90), 0.08, 1.0)
        put(x, thud(0.16, 135, 0.035), 0.08, 0.5)
        put(x, metal(snaps[k], 0.06, 1.2), 0.17, 0.5)
        out.append(x)
    save('CoverClose', out, level=0.25, fade=0.12)


@sound('BeltPull')
def belt_pull():
    out = []
    for k in range(2):
        x = blank(0.72)
        put(x, shape(high(web('fsd_263619', (4.55, 7.3)[k], (5.05, 7.75)[k], 1.15), 500), ((0, 0.4), (0.5, 1), (1, 0.3))), 0, 0.6)
        at = 0.0
        for i in range(11):
            put(x, high(hit('fsd_171510', 5.0 + 0.316 * (i % 5), 0.05, A.rng.uniform(1.1, 1.6)), 900), at, A.rng.uniform(0.25, 0.55))
            at += A.rng.uniform(0.03, 0.05)
        put(x, metal(snaps[k + 2], 0.16, 0.9, 110), 0.44, 1.0)
        out.append(x)
    save('BeltPull', out, level=0.21, fade=0.12)


@sound('RocketLoad')
def rocket_load():
    out = []
    for k in range(2):
        x = blank(0.92)
        put(x, slide_((10.55, 6.68)[k], (10.85, 6.98)[k], 0.75, 140), 0.0, 0.6)
        put(x, low(hit('fsd_378558', 0.1, 0.5, 1.6), 1400), 0.33, 0.8)
        put(x, metal((8.62, 6.72)[k], 0.25, 0.6, 70), 0.33, 0.9)
        put(x, thud(0.22, 100, 0.05), 0.33, 0.6)
        put(x, metal(snaps[k + 1], 0.12, 0.8), 0.46, 0.8)
        out.append(x)
    save('RocketLoad', out, level=0.24, fade=0.2)


@sound('LauncherLoad')
def launcher_load():
    out = []
    for k in range(2):
        x = blank(1.1)
        put(x, metal(snaps[k], 0.08, 1.0), 0, 0.7)
        put(x, slide_((6.68, 10.55)[k], (6.86, 10.73)[k], 0.9), 0.02, 0.5)
        put(x, high(hit(pump, inserts[k + 1], 0.16, 0.8, 0.3), 90), 0.42, 0.9)
        put(x, slide_((7.1, 10.95)[k], (7.25, 11.1)[k], 0.9), 0.66, 0.5)
        put(x, metal((6.72, 8.62)[k], 0.2, 0.8, 90), 0.78, 1.0)
        out.append(x)
    save('LauncherLoad', out, level=0.187, fade=0.15)


@sound('GunFoley')
def gun_foley():
    out = []
    for k in range(3):
        x = blank(0.34)
        put(x, shape(low(high(web('fsd_174627', (7.1, 14.18, 19.6)[k], (7.1, 14.18, 19.6)[k] + 0.2, 0.62), 250), 3500), ((0, 0), (0.35, 1), (1, 0))), 0, 0.4)
        put(x, high(web('fsd_405043', rattles[k], rattles[k] + 0.3, 1.0), 400), 0.02, 0.5)
        out.append(x)
    save('GunFoley', out, level=0.14, fade=0.1)


rattles = (4.42, 5.15, 5.95)


@sound('AttachOn')
def attach_on():
    out = []
    for k in range(3):
        x = blank(0.74)
        put(x, slide_((6.68, 10.55, 7.1)[k], (6.79, 10.66, 7.21)[k], 1.15), 0, 0.4)
        put(x, metal(snaps[k], 0.1, 1.05), 0.11, 0.9)
        for i in range(4): put(x, high(hit('fsd_171510', 5.0, 0.035, 1.5 + 0.08 * i), 900), 0.2 + i * 0.043, 0.34)
        put(x, metal(snaps[k + 1], 0.08, 1.2), 0.39, 0.6)
        out.append(x)
    save('AttachOn', out, level=0.21, fade=0.12)


@sound('AttachOff')
def attach_off():
    out = []
    for k in range(3):
        x = blank(0.6)
        put(x, metal(snaps[k + 1], 0.07, 1.2), 0, 0.7)
        for i in range(3): put(x, high(hit('fsd_171510', 5.0, 0.035, 1.6 - 0.08 * i), 900), 0.05 + i * 0.045, 0.34)
        put(x, slide_((7.1, 6.68, 10.95)[k], (7.22, 6.8, 11.07)[k], 1.1), 0.18, 0.5)
        put(x, metal(snaps[k], 0.12, 0.95), 0.27, 0.6)
        out.append(x)
    save('AttachOff', out, level=0.19, fade=0.12)


@sound('ShellLoad')
def shell_load():
    out = []
    for k in range(3):
        x = blank(1.5)
        put(x, slide_((10.55, 6.68, 10.55)[k], (10.8, 6.93, 10.8)[k], 0.72, 120), 0.0, 0.6)
        put(x, low(hit('fsd_378558', 0.1, 0.6, (1.3, 1.2, 1.4)[k]), 1200), 0.32, 0.7)
        put(x, metal((8.62, 6.72, 8.62)[k], 0.25, 0.55, 70), 0.33, 0.8)
        put(x, slide_((7.1, 10.95, 7.1)[k], (7.25, 11.1, 7.25)[k], 0.8, 120), 0.55, 0.5)
        put(x, hit('fsd_400832', 0.9, 0.9, (0.9, 0.85, 0.95)[k]), 0.72, 0.9)
        put(x, hit('fsd_340493', steels[k + 2], 0.4, 0.5), 0.725, 0.7)
        put(x, thud(0.24, 95, 0.05), 0.72, 0.8)
        out.append(x)
    save('ShellLoad', out, level=0.26, fade=0.3)


@sound('TrackLoop')
def track_loop():
    links, gap = 26, 0.105
    size = n(links * gap)
    x = np.zeros(size + n(0.4))
    for i in range(links):
        k = (i * 5) % 9
        at = i * gap + (A.rng.normal(0, 0.004) if i else 0)
        put(x, low(hit('fsd_340493', steels[k], 0.22, 0.62 + 0.02 * (i % 4)), 3200), max(0, at), 0.55)
        put(x, low(hit('fsd_93959', (1.06, 4.82, 8.12, 12.7)[i % 4], 0.12, 0.8), 500), max(0, at), 0.5)
        put(x, high(hit('fsd_263619', 0.52, 0.06, 1.0 + 0.05 * (i % 3)), 400), at + gap * 0.48, 0.2)
    x[:n(0.4)] += x[size:]
    bed_ = power(high(web('fsd_187676', 0.5, 0.5 + links * gap + 0.4, 1.0, 0, 0.004), 90))
    save('TrackLoop', low(power(x[:size]) + 0.4 * seamless(bed_, 0.4)[:size], 5200), loop=True, level=0.24)


@sound('TurretLoop')
def turret_loop():
    servo = power(web('Hydraulic_lift_pushing_up', 6.0, 8.6, 1.15, 0, 0.004))
    motor = power(high(web('fsd_104817', 5.0, 7.4, 0.5, 0, 0.004)[:len(servo)], 120))
    size = min(len(servo), len(motor))
    save('TurretLoop', cyclic(unit(low(servo[:size] * 0.8 + motor[:size] * 0.6, 4200)), 1.8), loop=True, level=0.16)


@sound('TireSkid')
def tire_skid():
    x = power(high(web('fsd_71739', 5.0, 9.2, 0.92, 0, 0.004), 250))
    y = power(high(web('fsd_71739', 10.5, 14.2, 0.8, 0, 0.004), 200))
    size = min(len(x), len(y))
    save('TireSkid', seamless(x[:size] + 0.5 * y[:size], 0.5), loop=True, level=0.2)


@sound('FuelPour')
def fuel_pour():
    pour = high(web('fsd_162894', 9.0, 11.6, 0.85, 0, 0.3), 120)[:n(2.6)]
    glug = high(web('fsd_162892', 3.0, 5.6, 0.7, 0, 0.3), 100)[:n(2.6)]
    x = power(np.clip(unit(pour) * 3, -1, 1)) + 0.7 * power(np.clip(unit(glug) * 3, -1, 1))
    x += 0.35 * band(x, 380, 520)
    put(x, hit('fsd_340493', steels[1], 0.3, 1.0), 0, 0.6)
    save('FuelPour', shape(x, ((0, 0.2), (0.06, 1), (0.85, 1), (1, 0))), level=0.19, fade=0.25)


@sound('LampSwitch')
def lamp_switch():
    out = []
    for k in range(2):
        x = blank(0.16)
        put(x, high(hit('fsd_206007', (0.1, 4.02)[k], 0.03, 1.1), 250), 0, 0.45)
        put(x, high(hit('fsd_206007', (4.38, 2.18)[k], 0.1, (1.0, 0.9)[k]), 200), 0.03, 0.9)
        out.append(x)
    save('LampSwitch', out, level=0.18, fade=0.04)


@sound('TorchLight')
def torch_light():
    out = []
    for k in range(2):
        x = blank(1.05)
        put(x, high(hit(('fsd_390339', 'fsd_181919')[k], (3.35, 9.98)[k], 0.7, 0.9, 0.2), 150), 0, 0.6)
        put(x, shape(web(('fsd_186374', 'fsd_181578')[k], (1.3, 1.7)[k], (1.7, 2.1)[k], 0.8), ((0, 0.6), (0.2, 1), (1, 0))), 0.06, 0.8)
        put(x, shape(web('fsd_33943', 4.0 + k, 5.0 + k, 1.1), ((0, 0.2), (0.25, 1), (1, 0))), 0.05, 0.6)
        out.append(x)
    save('TorchLight', out, level=0.175, fade=0.25)


@sound('FlamerStart')
def flamer_start():
    x = blank(0.74)
    put(x, hit('fsd_172364', 6.45, 0.12, 1.1), 0, 0.4)
    put(x, hit('fsd_186374', 1.32, 0.4, 0.8, 0.2), 0.02, 0.8)
    put(x, shape(web('fsd_396890', 0.42, 1.1, 1.0), ((0, 0.3), (0.2, 1), (1, 0.8))), 0.04, 0.9)
    save('FlamerStart', drive(unit(x), 1.5), level=0.28, fade=0.12)


@sound('FlamerStop')
def flamer_stop():
    x = shape(web('fsd_396890', 10.0, 10.95, 1.0), ((0, 1), (0.3, 0.6), (1, 0)))
    y = shape(high(web('fsd_155516', 11.0, 11.6, 0.8), 800), ((0, 0.4), (0.4, 1), (1, 0)))
    save('FlamerStop', stack((unit(low(x, 3500)), 0, 1.0), (unit(y), 0.05, 0.18)), level=0.268, fade=0.3)


@sound('BombHiss')
def bomb_hiss():
    length = 1.2
    rise = np.linspace(0, 1, n(length))
    fuse = power(high(ramped(web('fsd_45650', 0.6, 7.4), ((0, 0.8), (1, 1.5)), length), 500))
    spark = power(high(ramped(web('fsd_140715', 0.2, 1.6), ((0, 0.8), (1, 1.3)), length), 1500))
    cry = power(ramped(high(web('fsd_197447', 5.05, 6.0), 250), ((0, 0.5), (1, 1.1)), length))
    x = fuse * (0.5 + 0.6 * rise) + spark * 0.5 + cry * 0.6 * rise
    save('BombHiss', shape(x, ((0, 0.2), (0.06, 0.6), (1, 1))), level=0.23, fade=0.03)


@sound('BugChitter')
def bug_chitter():
    from AUDIO_sons_web_deserto import ticks, spider, gecko
    out = []
    for k in range(4):
        x = ticks(13 + k, 0.05, 0.032, 0.62, (1.3, 1.45, 1.2, 1.55)[k])
        put(x, shape(high(web(spider, (3.42, 8.7, 13.85, 15.8)[k], (3.85, 9.15, 14.3, 16.25)[k], 1.2), 500)[:n(0.5)], ((0, 0.2), (0.4, 1), (1, 0))), 0.05, 0.55)
        put(x, high(hit(gecko, (1.15, 3.8, 6.42, 1.15)[k], 0.1, 1.5), 600), 0.3, 0.3)
        out.append(x[:n(0.62)])
    save('BugChitter', out, level=0.18, fade=0.1)


@sound('IceCrack')
def ice_crack():
    out = []
    small = pieces('fsd_135446', (0.95, 3.1, 8.65, 12.85, 15.9), 0.3, 1.1, 300) + pieces('fsd_28658', (0.62, 2.62, 11.62, 13.5), 0.15, 1.1, 300)
    for k in range(3):
        x = blank(1.2)
        put(x, hit('fsd_70111', (4.45, 6.45, 8.98)[k], 0.5, 0.8), 0, 1.0)
        put(x, hit('fsd_28658', (13.5, 2.62, 11.62)[k], 0.3, 0.6), 0, 0.9)
        put(x, high(web('fsd_70112', 0.4, 0.82, 0.9), 200), 0.05, 0.5)
        x += scatter(1.2, small, 9, 0.28, (0.8, 1.4), (0.12, 0.5), 0.1)
        put(x, thud(0.2, 120, 0.035), 0, 0.4)
        out.append(drive(unit(high(x, 60)), 3.2))
    save('IceCrack', out, level=0.236, fade=0.25)


@sound('JarBreak')
def jar_break():
    out = []
    for k in range(3):
        x = blank(1.05)
        put(x, hit(('fsd_194683', 'fsd_194684', 'fsd_194683')[k], (0.19, 0.34, 0.19)[k], 1.2, (1.0, 1.0, 1.18)[k]), 0, 1.0)
        put(x, high(hit('fsd_344269', 0.25, 0.7, 0.9), 500), 0.01, 0.3)
        out.append(x[:n(1.05)])
    save('JarBreak', out, level=0.24, fade=0.25)


@sound('WireSnag')
def wire_snag():
    out = []
    for k in range(3):
        x = blank(0.62)
        put(x, high(web('fsd_147589', (0.25, 1.0, 1.85)[k], (0.6, 1.35, 2.2)[k], (0.9, 0.8, 1.0)[k]), 600), 0, 0.8)
        put(x, high(web('fsd_174627', (7.1, 14.18, 19.6)[k], (7.1, 14.18, 19.6)[k] + 0.18, 0.95), 500), 0.015, 0.6)
        put(x, high(hit('fsd_326802', 0.0, 0.3, 1.1), 1200), 0.01, 0.35)
        out.append(x)
    save('WireSnag', out, level=0.22, fade=0.2)


def gusty(size, plan):
    x = np.zeros(n(size))
    for key, a, b, pitch, lo, hi, gain, pace in plan: x += power(low(high(fill(web(key, a, b, pitch, 0, 0.004), size), lo), hi)) * gain * wander(size, pace, 0.7, 0.2)
    return power(x)


@sound('StormWind')
def storm_wind():
    left = gusty(24.0, (('fsd_213037', 0.6, 25.6, 1.0, 45, 5000, 1.0, 0.3), ('fsd_256862', 2, 22.5, 0.95, 60, 3500, 0.7, 0.4), ('fsd_69509', 0.3, 9.6, 0.9, 80, 3500, 0.4, 0.5)))
    right = gusty(24.0, (('fsd_213037', 10.0, 25.6, 0.94, 45, 5000, 1.0, 0.3), ('fsd_256862', 9, 22.5, 1.02, 60, 3500, 0.7, 0.4), ('fsd_344887', 0.3, 19.4, 0.9, 80, 2500, 0.35, 0.5)))
    save('StormWind', seamless(np.stack([left, right], 1), 2.5), loop=True, level=0.2)


@sound('SandstormLoop')
def sandstorm_loop():
    def side(shift):
        size = 22.0
        x = gusty(size, (('fsd_344887', 0.3 + shift, 19.4, 0.95, 60, 4000, 0.8, 0.3), ('fsd_213037', 1 + 4 * shift, 25.6, 1.05, 60, 5000, 0.9, 0.35)))
        grit_ = power(high(fill(web('fsd_415287', 0.8 + shift, 5.9, 0.9, 0, 0.004), size), 3200)) * wander(size, 1.1, 0.9, 0.08) ** 2 * 0.3
        pebbles = power(high(fill(web('fsd_164764', 4 + shift, 18, 1.4, 0, 0.004), size), 2800)) * wander(size, 1.1, 0.8, 0.1) * 0.2
        return x + grit_ + pebbles
    save('SandstormLoop', seamless(np.stack([side(0.0), side(1.0)], 1), 2.2), loop=True, level=0.2)


@sound('ParachuteWind')
def parachute_wind():
    size = 7.0
    air = power(low(high(fill(web('fsd_162415', 0.2, 7.7, 0.7), size), 120), 2600))
    cloth = power(high(fill(web('fsd_78966', 0.3, 6.5, 1.0), size), 70))
    gust_ = power(high(fill(web('fsd_213037', 3, 11, 1.1), size), 90))
    save('ParachuteWind', seamless(air * 0.6 + cloth * 0.7 + gust_ * 0.6, 1.0), loop=True, level=0.22)
