from AUDIO_sons_web_castelo import *

gleam = 'fsd_351408'
wand = 'fsd_211624'
tubes = 'fsd_369610'


def glint(k, length=0.9, pitch=1.0):
    a = (0.35, 5.0, 9.6, 14.1, 5.5, 0.9)[k % 6]
    return soft(high(web(wand, a, a + length * pitch, pitch, 0, 0.35), 600), 4200, 0.6)


def voice(k, length=0.5, pitch=0.8):
    return rises(low(web(('fsd_223611', 'fsd_267887', 'fsd_77691')[k % 3], (0.0, 0.05, 0.36)[k % 3], (0.4, 0.9, 1.0)[k % 3], pitch), 3000)[:n(length)], (0, 0.3), (0.12, 1), (1, 0))


def notes(length, pitches, gap=0.0, gain=0.5, k=0):
    x = blank(length)
    for i, p in enumerate(pitches): put(x, tink(k + i, p, min(1.0, length)), gap * i, gain * 0.9 ** i)
    return x


@sound('LumeCast')
def lume_cast():
    out = []
    for k in range(4):
        x = blank(0.95)
        p = (1.0, 1.06, 0.94, 1.12)[k]
        put(x, high(voice(k, 0.45, (0.9, 0.85, 0.9, 1.0)[k]), 160), 0, 0.6)
        put(x, notes(0.9, (0.5 * p, 0.75 * p, 1.0 * p), 0.018, 0.5, k), 0, 1.2)
        put(x, rises(glass(0.8, 0.75 * p), (0, 0.4), (0.1, 1), (1, 0)), 0, 0.35)
        put(x, rises(glass(0.7, 1.5 * p), (0, 0.4), (0.1, 1), (1, 0)), 0, 0.25)
        put(x, glint(k, 0.6, 0.9), 0.03, 0.2)
        put(x, thud(0.16, 190, 0.03), 0, 0.5)
        put(x, rises(web('fsd_394004', *flies[k], 0.8, 0.8), (0, 0), (0.3, 1), (1, 0)), 0.03, 0.3)
        out.append(x)
    save('LumeCast', out, level=0.24, fade=0.4)


@sound('LumeHit')
def lume_hit():
    out = []
    for k in range(4):
        x = blank(1.1)
        p = (1.0, 0.94, 1.06, 0.89)[k]
        put(x, thud(0.25, 130 * p, 0.045), 0, 0.6)
        put(x, high(low(hit('fsd_186374', 1.36, 0.2, 1.1 * p), 2600), 110), 0, 0.5)
        put(x, shards(k + 1, 1.1 * p), 0.0, 0.3)
        put(x, notes(1.0, (0.75 * p, 1.125 * p, 1.5 * p), 0.012, 0.5, k + 2), 0, 1.3)
        put(x, rises(glass(0.8, 0.75 * p), (0, 0.5), (0.08, 1), (1, 0)), 0, 0.3)
        put(x, glint(k + 1, 0.8, 1.0), 0.02, 0.35)
        put(x, rises(high(web('fsd_396240', (0.74, 1.55, 2.4, 3.3)[k], (1.0, 1.9, 2.8, 3.7)[k], 1.2), 1500), (0, 1), (1, 0)), 0, 0.14)
        out.append(drive(unit(x), 1.4))
    save('LumeHit', out, level=0.25, fade=0.5)


@sound('TomeOpen')
def tome_open():
    out = []
    for k in range(2):
        x = blank(1.7)
        for i in range(3): put(x, high(unit(take('PaperOpen', i + k)), 140), 0.05 + 0.13 * i, 0.55 + 0.15 * (i == 1))
        put(x, rises(high(web('fsd_145034', (3.5, 0.45)[k], (3.95, 0.85)[k], 0.8), 250), (0, 0.3), (0.3, 1), (1, 0)), 0, 0.35)
        put(x, low(hit('fsd_186374', 1.36, 0.25, 0.9), 900), 0.3, 0.5)
        put(x, notes(1.3, (0.75, 1.0, 1.125, 1.5), 0.07, 0.4, k), 0.3, 0.32)
        put(x, rises(glass(1.3, 0.75), (0, 0), (0.4, 1), (1, 0)), 0.3, 0.2)
        put(x, glint(k, 1.0, 0.9), 0.32, 0.2)
        out.append(x)
    save('TomeOpen', out, level=0.18, fade=0.6)


@sound('TomeFall')
def tome_fall():
    out = []
    peak = 0.57
    for k in range(3):
        x = blank(1.15)
        p = (1.0, 0.94, 1.06)[k]
        time = t(peak + 0.06)
        climb = (time / time[-1]) ** 1.7
        roar = high(low(fill(web(('fsd_267887', 'fsd_77691', 'fsd_223615')[k], (0.1, 0.38, 0.35)[k], (0.8, 0.9, 0.75)[k], 0.8), 0.7), 5200), 90)[:len(time)]
        put(x, unit(roar) * climb, 0, 0.9)
        base = web('fsd_256222', 4, 16, 1)
        for q, g in ((1.0, 0.5), (1.335, 0.3), (2.0, 0.22)):
            path = np.cumsum(np.interp(time, (0, time[-1]), (2.3 * q * p, 0.8 * q * p)))
            put(x, np.interp(path, np.arange(len(base)), base) * climb, 0, g)
        for i in range(9): put(x, tink(i + k, A.rng.uniform(1.0, 1.6), 0.35), 0.06 * i, 0.05 + 0.03 * i)
        put(x, low(brown(peak + 0.06), 150) / 3 * climb, 0, 0.5)
        tail = room(low(x[:n(peak + 0.06)], 3000), 0.6, 1.0, 2600)[n(peak + 0.05):]
        put(x, rises(tail[:n(0.5)], (0, 1), (1, 0)), peak + 0.04, 0.25)
        out.append(drive(unit(x), 1.4))
    save('TomeFall', out, level=0.27, fade=0.25)


@sound('VoidCast')
def void_cast():
    out = []
    for k in range(3):
        x = blank(1.4)
        p = (1.0, 0.94, 1.06)[k]
        put(x, rises(reverse(trim(high(web('fsd_155462', 0.05, 3.0, 2.0 * p), 60), 0.42, 0.4)), (0, 0), (0.9, 1), (1, 0.5)), 0, 0.6)
        put(x, thud(0.7, 62 * p, 0.14), 0.36, 1.0)
        put(x, voice(k + 1, 0.8, 0.5), 0.32, 0.8)
        put(x, rises(low(glass(1.0, 0.31 * p) + glass(1.0, 0.327 * p), 1800), (0, 0), (0.3, 1), (1, 0)), 0.3, 0.5)
        put(x, rises(ghost('fsd_376671', 15 + k, 17 + k, 0.7, 0.4, 150, 2600)[:n(1.0)], (0, 0), (0.4, 1), (1, 0)), 0.3, 0.3)
        out.append(drive(unit(x), 1.5))
    save('VoidCast', out, level=0.27, fade=0.5)


@sound('VoidPull')
def void_pull():
    length = 4.0
    size = length + 0.8
    x = power(low(high(fill(web('fsd_155463', 3, 16, 0.8), size), 35), 1500)) * 0.8
    x += power(band(fill(reverse(web('wc_Howling_wind', 14, 40, 0.8)), size), 250, 2600)) * wander(size, 2.4, 0.6, 0.2) * 0.7
    x += power(low(glass(size, 0.31) + glass(size, 0.33), 1500)) * 0.35
    x += power(high(fill(web('fsd_164747', 15.2, 26, 0.8), size), 300)) * 0.16
    time = t(size)
    x = x * (0.62 + 0.38 * np.sin(2 * np.pi * (5.0) * time) ** 2)
    save('VoidPull', seamless(drive(unit(x), 1.3), 0.8), loop=True, level=0.26)


@sound('VoidBurst')
def void_burst():
    out = []
    for k in range(3):
        x = blank(2.2)
        p = (1.0, 0.93, 1.07)[k]
        put(x, rises(reverse(voice(k, 0.3, 0.8)), (0, 0), (1, 1)), 0.0, 0.5)
        put(x, thud(1.1, 40 * p, 0.24), 0.05, 1.0)
        put(x, low(tight(web('fsd_187767', 0.14, 1.8, 0.7 * p, 0, 0.6), 0.25, 0.002), 1600), 0.05, 0.8)
        put(x, trim(web('fsd_155462', 0.05, 3.5, 1.1 * p), 1.9, 1.6), 0.05, 0.5)
        put(x, notes(1.3, (0.31 * p, 0.33 * p, 0.47 * p), 0.01, 0.5, k), 0.05, 0.45)
        put(x, scatter(1.8, [shards(i, 0.9) for i in range(6)] + grit(), 14, 0.4, (0.6, 1.2), (0.1, 0.35), 0.1), 0.05, 0.4)
        out.append(shape(drive(unit(high(x, 28)), 1.9), ((0, 1), (0.06, 1), (0.35, 0.5), (1, 0))))
    save('VoidBurst', out, level=0.35, fade=0.8)


@sound('CrossbowShot')
def crossbow_shot():
    out = []
    for k in range(3):
        x = blank(1.0)
        p = (1.0, 0.94, 1.05)[k]
        put(x, hit('fsd_124430', (3.99, 6.85, 19.83)[k], 0.4, 0.8 * p), 0, 1.0)
        put(x, shape(tight(web('fsd_72208', 1.0, 1.7, 0.8 * p), 0.3, 0.001), ((0, 1), (0.35, 0.4), (1, 0))), 0, 0.65)
        put(x, high(hit('fsd_340493', (2.57, 5.82, 3.13)[k], 0.2, 1.1 * p), 400), 0, 0.3)
        put(x, thud(0.3, 88 * p, 0.05), 0, 0.8)
        put(x, rises(web('fsd_394004', *flies[k + 1], 0.6, 0.5), (0, 0.4), (0.2, 1), (1, 0)), 0.02, 0.55)
        put(x, glint(k, 0.6, 1.0), 0.03, 0.16)
        out.append(drive(unit(x), 1.9))
    save('CrossbowShot', out, level=0.32, fade=0.3)


@sound('CrossbowLoad')
def crossbow_load():
    out = []
    for k in range(2):
        x = blank(1.5)
        for i in range(7): put(x, high(web('fsd_181634', 7.35 + 0.0 * i + 0.115 * (i % 6), 7.44 + 0.115 * (i % 6), 0.6 + 0.02 * i, 0, 0.02), 200), 0.05 + 0.105 * i, 0.45 + 0.05 * i)
        put(x, rises(high(web('fsd_145034', (3.45, 0.4)[k], (4.0, 0.9)[k], 0.7), 250), (0, 0), (0.7, 1), (1, 0)), 0.05, 0.5)
        put(x, squeak(k + 1, 0.55), 0.3, 0.2)
        put(x, hit('fsd_340493', (3.68, 4.23)[k], 0.25, 0.9), 0.85, 0.6)
        put(x, hit('fsd_124430', (4.0, 6.85)[k], 0.14, 1.2), 0.85, 0.5)
        put(x, high(hit('fsd_352181', 1.18, 0.12, 1.0), 150), 1.12, 0.35)
        put(x, tink(k, 1.0, 0.3), 1.13, 0.12)
        out.append(x)
    save('CrossbowLoad', out, level=0.19, fade=0.2)


@sound('ShardShot')
def shard_shot():
    out = []
    for k in range(4):
        x = blank(1.7)
        p = (1.0, 0.94, 1.06, 0.9)[k]
        key, a, b = (('fsd_128979', 0.18, 1.6), ('fsd_34708', 4.1, 5.2), ('fsd_128979', 0.18, 1.6), ('fsd_34708', 11.4, 12.5))[k]
        put(x, trim(tight(web(key, a, b, 0.92 * p, 0, 0.5), 0.25, 0.001), 1.5, 1.0), 0, 1.0)
        put(x, trim(tight(web('fsd_187767', 0.14, 1.4, 1.2 * p, 0, 0.5), 0.25, 0.001), 1.0, 0.8), 0, 0.6)
        put(x, thud(0.4, 64 * p, 0.08), 0, 0.9)
        put(x, shards(k, 1.0 * p), 0.004, 0.55)
        put(x, shards(k + 3, 1.3 * p), 0.02, 0.4)
        put(x, notes(1.0, (0.75 * p, 1.12 * p), 0.01, 0.5, k), 0.004, 0.3)
        put(x, scatter(1.5, [shards(i, 1.5) for i in range(6)], 10, 0.3, (0.8, 1.5), (0.08, 0.3), 0.08), 0, 0.5)
        out.append(shape(drive(unit(x), 2.8), ((0, 1), (0.4, 0.6), (1, 0))))
    save('ShardShot', out, level=0.38, fade=0.6)


@sound('ShardLoad')
def shard_load():
    out = []
    for k in range(3):
        x = blank(0.62)
        put(x, high(hit('fsd_340493', (2.0, 3.68, 4.23)[k], 0.14, 1.25), 300), 0.0, 0.5)
        for i in range(7): put(x, tap(i + k * 3, A.rng.uniform(0.9, 1.4)), 0.04 + A.rng.uniform(0, 0.22), A.rng.uniform(0.2, 0.6))
        put(x, high(shards(k + 1, 1.3), 500), 0.06, 0.25)
        put(x, hit('fsd_124430', (4.0, 6.85, 19.83)[k], 0.1, 1.5), 0.33, 0.6)
        put(x, high(hit('fsd_181634', 18.02, 0.05, 0.8), 300), 0.33, 0.45)
        out.append(soft(x, 3600, 0.4))
    save('ShardLoad', out, level=0.18, fade=0.12)


@sound('GeodeSwing')
def geode_swing():
    out = []
    for k in range(4):
        x = blank(0.85)
        put(x, swoop(k + 2, 0.6, (0.58, 0.54, 0.62, 0.5)[k], 0.42, 90), 0, 1.0)
        put(x, swoop(k + 4, 0.6, (0.8, 0.75, 0.86, 0.72)[k], 0.42, 150), 0.01, 0.4)
        put(x, rises(glass(0.7, (0.75, 0.8, 0.71, 0.84)[k]), (0, 0), (0.35, 1), (1, 0)), 0.02, 0.22)
        for i in range(4): put(x, tink(i + k, A.rng.uniform(1.0, 1.7), 0.3), 0.12 + 0.07 * i, 0.1)
        out.append(x)
    save('GeodeSwing', out, level=0.21, fade=0.25)


@sound('GeodeHit')
def geode_hit():
    out = []
    for k in range(4):
        x = blank(1.2)
        p = (1.0, 0.93, 1.07, 0.88)[k]
        put(x, unit(take('ImpactFlesh', k)), 0, 0.6)
        put(x, high(boom(k * 2 + 1, 0.7 * p, 0.45, 3800), 60), 0, 0.9)
        put(x, thud(0.35, 82 * p, 0.06), 0, 0.8)
        put(x, shards(k, 0.75 * p), 0, 0.5)
        put(x, icy(k * 2, 0.5 * p, 0.25), 0, 0.5)
        put(x, notes(1.1, (0.38 * p, 0.75 * p, 1.1 * p), 0.006, 0.5, k), 0, 0.42)
        put(x, scatter(1.0, [shards(i, 1.4) for i in range(6)], 8, 0.2, (0.8, 1.5), (0.1, 0.3), 0.05), 0, 0.5)
        out.append(drive(unit(x), 2.0))
    save('GeodeHit', out, level=0.29, fade=0.4)


@sound('BellHit')
def bell_hit():
    out = []
    for k in range(4):
        x = blank(2.2)
        p = 1.0
        put(x, trim(web('fsd_144494', 0.0, 4, 1.0 * p), 2.1, 1.8), 0, 0.9)
        put(x, trim(web('fsd_353233', 0.115, 2.4, 0.8 * p), 1.9, 1.7), 0, (0.5, 0.35, 0.6, 0.25)[k])
        put(x, trim(web('fsd_144493', 0.0, 4, 1.5 * p), 1.6, 1.5), 0, (0.35, 0.5, 0.2, 0.42)[k])
        put(x, clash(k, 0.35, 1.0), 0, 0.4)
        put(x, unit(take('ImpactFlesh', k)), 0, 0.3)
        put(x, thud(0.25, 140, 0.04), 0, 0.45)
        out.append(room(unit(x), 1.0, 0.12, 4200)[:n(2.6)])
    save('BellHit', out, level=0.26, fade=0.9)


@sound('CrowbarSwing')
def crowbar_swing():
    out = []
    for k in range(4):
        x = blank(0.45)
        put(x, swoop(k, 0.34, (1.0, 1.08, 0.94, 1.14)[k], 0.4, 220), 0, 1.0)
        put(x, high(swoop(k + 3, 0.34, 1.5, 0.42), 700), 0.005, 0.25)
        out.append(x)
    save('CrowbarSwing', out, level=0.18, fade=0.08)


@sound('CrowbarHit')
def crowbar_hit():
    out = []
    for k in range(5):
        x = blank(0.85)
        p = (1.0, 0.94, 1.08, 0.9, 1.04)[k]
        put(x, hit('fsd_340493', (1.38, 2.57, 3.13, 5.82, 6.48)[k], 0.42, 1.05 * p), 0, 0.9)
        put(x, high(tink(k, 0.6 * p, 0.6), 500), 0, 0.35)
        put(x, high(hit('fsd_321889', (0.18, 2.55, 5.22, 11.82, 23.75)[k], 0.5, 0.7 * p), 500), 0, 0.3)
        put(x, unit(take('ImpactFlesh', k)), 0, 0.35)
        put(x, thud(0.16, 150 * p, 0.028), 0, 0.7)
        out.append(drive(unit(x), 1.7))
    save('CrowbarHit', out, level=0.27, fade=0.25)


@sound('RelicEcho')
def relic_echo():
    out = []
    for k in range(3):
        x = blank(1.1)
        p = (1.0, 1.08, 0.93)[k]
        put(x, rises(reverse(trim(tink(k, 0.75 * p, 0.9), 0.35, 0.3)), (0, 0), (1, 1)), 0, 0.35)
        put(x, high(low(voice(k, 0.5, 0.8), 1800), 130), 0.3, 0.35)
        put(x, notes(0.8, (0.75 * p, 0.56 * p), 0.05, 0.5, k), 0.32, 0.8)
        put(x, rises(glass(0.7, 0.56 * p), (0, 0.4), (0.1, 1), (1, 0)), 0.32, 0.3)
        out.append(room(low(unit(x), 3600), 0.9, 0.3, 3000)[:n(1.6)])
    save('RelicEcho', out, level=0.17, fade=0.5)


@sound('RelicGuard')
def relic_guard():
    out = []
    for k in range(2):
        x = blank(1.8)
        for i, p in enumerate((0.5, 0.75, 1.0)): put(x, rises(glass(1.0, p * (1, 1.06)[k], 2 * i + 1), (0, 0), (0.5, 1), (1, 0)), 0.1 * i, 0.4)
        put(x, trim(web('fsd_144495', 0.0, 2.5, (0.9, 0.95)[k]), 1.2, 1.0), 0.45, 0.35)
        put(x, clang(k + 1, 0.8, 0.5), 0.45, 0.16)
        put(x, low(hit('fsd_186374', 1.36, 0.25, 0.8), 700), 0.45, 0.4)
        put(x, glint(k + 2, 0.9, 1.0), 0.42, 0.16)
        out.append(x)
    save('RelicGuard', out, level=0.18, fade=0.6)


@sound('RelicBell')
def relic_bell():
    out = []
    for k in range(2):
        x = blank(3.2)
        p = 0.5
        put(x, trim(web('fsd_144494', 0.0, 4, p), 3.1, 2.6), 0, 1.0)
        put(x, trim(web('fsd_144493', 0.0, 4, p * 0.84), 3.0, 2.6), 0, 0.6)
        put(x, trim(web('fsd_160689', 1.2, 4, p * 1.8), 2.4, 2.0), 0, 0.35)
        put(x, thud(0.7, 58, 0.14), 0, 1.0)
        put(x, low(voice(1, 0.9, 0.6), 1400), 0.0, 0.5)
        out.append(room(drive(unit(x), 1.5), 1.4, 0.16, 2600)[:n(3.8)])
    save('RelicBell', out, level=0.31, fade=1.4)


@sound('LumeDraft')
def lume_draft():
    length = 10.0
    size = length + 1.5
    air = power(band(fill(web('wc_Howling_wind', 10, 44, 0.9), size), 160, 2600)) * wander(size, 0.8, 0.5, 0.3)
    rise = power(low(fill(web('fsd_213037', 4, 24, 0.8), size), 900))
    x = air * 0.7 + rise * 0.4
    x += power(glass(size, 0.75)) * wander(size, 0.6, 0.8, 0.1) * 0.22 + power(glass(size, 1.122, 5)) * wander(size, 0.7, 0.9, 0.05) * 0.14
    chime = high(fill(web('fsd_399538', 1, 26, 0.62), size), 500)
    x += power(low(chime, 4200)) * 0.2
    save('LumeDraft', seamless(unit(x), 1.5), loop=True, level=0.2)


@sound('Waterfall')
def waterfall():
    length = 12.0
    size = length + 2.0
    x = power(high(fill(web('fsd_383732', 0.5, 25, 0.82), size), 30)) * 0.9
    x += power(fill(web('fsd_348826', 2, 25, 0.9), size)) * 0.6
    x += power(low(fill(web('fsd_130369', 0.2, 10.7, 0.7), size), 1600)) * 0.4
    save('Waterfall', seamless(unit(x), 2.0), loop=True, level=0.26)


@sound('CrystalHum')
def crystal_hum():
    length = 11.0
    size = length + 1.6
    x = blank(size)
    for i, (p, g) in enumerate(((0.375, 0.8), (0.5, 0.7), (0.75, 0.6), (0.843, 0.3), (1.125, 0.28), (1.5, 0.16))): x += glass(size, p, i * 1.3) * wander(size, 0.4 + 0.1 * i, 0.8, 0.12) * g
    x += unit(low(high(fill(web('fsd_341609', 1, 7, 0.75), size), 70), 500)) * 0.12
    save('CrystalHum', seamless(unit(x), 1.6), loop=True, level=0.17)
