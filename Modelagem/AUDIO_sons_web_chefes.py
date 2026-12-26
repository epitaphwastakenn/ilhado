from AUDIO_sons_web_galeao import *

wine = 'fsd_256222'
dings = (0.2, 1.38, 2.7, 4.12, 5.52)
frost = (4.02, 4.93, 5.72, 6.22, 6.52, 6.68, 6.97, 7.76, 8.42, 8.84, 9.04, 10.23, 10.5)


def glass(length, pitch=1.0, a=2.0):
    x = fill(web(wine, a, a + 14, pitch), length)
    return unit(even(high(x, 200), 0.5, 1.2))


def tink(k, pitch=1.0, length=0.9):
    return unit(tight(high(web('fsd_274846', dings[k % 5] - 0.02, dings[k % 5] + length * pitch, pitch, 0, 0.3), 700), 0.3, 0.001))


def icy(k, pitch=0.6, length=0.3):
    return high(hit('fsd_329744', frost[k % 13], length, pitch), 180)


def shards(k, pitch=1.0):
    key, a, b = (('fsd_203378', 0.075, 0.4), ('fsd_203379', 0.0, 0.62), ('fsd_179259', 0.0, 0.8), ('fsd_179263', 1.24, 2.0), ('fsd_179259', 2.98, 3.8), ('fsd_221529', 0.49, 1.05))[k % 6]
    return high(web(key, a, b, pitch, 0, 0.1), 250)


def sparkle(length, count, pitch=(0.7, 1.9), gain=(0.1, 0.5)):
    x = blank(length + 0.8)
    for i in range(count): put(x, tink(i, A.rng.uniform(*pitch), 0.8), A.rng.uniform(0, length), A.rng.uniform(*gain))
    return x


def boom(k, pitch=0.35, length=1.2, tone=900):
    return low(hit('fsd_93959', blocks[k % 10], length * pitch, pitch), tone)


def reverse(x):
    return x[::-1].copy()


@sound('StagCall')
def stag_call():
    out = []
    for k, (key, a, b, p) in enumerate((('nps_yell-ElkBugle1', 2.75, 5.65, 0.62), ('nps_yell-YELLElkChorus150922T04ms01', 73.0, 75.8, 0.58))):
        length = 5.0
        x = blank(length)
        call = tidy(key, a, b, ((9.2, 10.8), (30, 36))[k], 0.92, pitch=p)
        put(x, high(call, 160), 0.15, 1.0)
        put(x, rises(high(tidy(key, a, b, ((9.2, 10.8), (30, 36))[k], 0.92, pitch=p * 0.5), 60)[:n(4.5)], (0, 0), (0.2, 1), (0.6, 0.8), (1, 0)), 0.1, 0.55)
        put(x, rises(glass(4.4, 1.5), (0, 0), (0.45, 1), (1, 0)), 0.3, 0.16)
        put(x, rises(glass(4.4, 1.005), (0, 0), (0.6, 1), (1, 0)), 0.3, 0.14)
        put(x, sparkle(3.2, 12, (0.8, 1.5)), 0.8, 0.14)
        out.append(vast(drive(unit(x), 1.3), 3.8, 0.42, 2600, 0.42, 0.3)[:n(7.0)])
    save('StagCall', out, level=0.33, fade=2.0)


def hoof(k, pitch=1.0):
    x = blank(0.35)
    put(x, high(tight(hit('fsd_186374', 1.36, 0.14, 1.3 * pitch), 0.3) , 70), 0, 1.0)
    put(x, tight(high(boom(k, 0.95 * pitch, 0.18, 5200), 120), 0.3), 0, 0.8)
    put(x, icy(k, 0.75 * pitch, 0.12), 0.004, 0.6)
    return x


@sound('StagDash')
def stag_dash():
    out = []
    for k in range(3):
        x = blank(1.25)
        for i, at in enumerate((0.0, 0.09, 0.27, 0.36, 0.55, 0.64)): put(x, hoof(i + k * 2, A.rng.uniform(0.85, 1.05)), at + A.rng.uniform(0, 0.012), (1.0, 0.85, 0.95, 0.8, 0.7, 0.55)[i])
        put(x, rises(high(low(web('fsd_112155', (0.35, 1.06, 1.72)[k], (0.9, 1.6, 2.2)[k], 0.55), 4200), 160), (0, 0), (0.25, 1), (1, 0)), 0.02, 0.4)
        put(x, sparkle(0.6, 6, (1.0, 1.7)), 0.1, 0.22)
        out.append(drive(unit(x), 1.2))
    save('StagDash', out, level=0.3, fade=0.3)


@sound('StagEcho')
def stag_echo():
    out = []
    for k in range(2):
        x = blank(1.7)
        tail = room(tink(k, 0.75, 1.0), 1.6, 1.0, 5200)[:n(0.95)]
        put(x, rises(reverse(tail), (0, 0), (0.85, 1), (1, 0.6)), 0, 0.55)
        put(x, rises(reverse(low(web('fsd_112155', 0.35, 0.9, 0.6), 3200)), (0, 0), (0.8, 1), (1, 0.4)), 0.12, 0.7)
        for i, at in enumerate((0.0, 0.09, 0.27, 0.36)): put(x, low(hoof(i + k, 0.8), 1400), 0.86 + at, 0.4)
        put(x, tink(k + 2, 0.75, 0.9), 0.92, 0.5)
        put(x, rises(glass(0.9, 1.5 + 0.05 * k), (0, 1), (1, 0)), 0.8, 0.3)
        out.append(room(unit(x), 1.2, 0.25, 4200)[:n(2.3)])
    save('StagEcho', out, level=0.24, fade=0.7)


@sound('StagAurora')
def stag_aurora():
    length = 9.0
    size = length + 1.5
    x = glass(size, 1.0) * wander(size, 0.7, 0.7, 0.15) * 0.8
    x += glass(size, 1.498, 4) * wander(size, 0.9, 0.8, 0.1) * 0.55
    x += glass(size, 2.0, 1) * wander(size, 1.1, 0.9, 0.05) * 0.3
    x += glass(size, 0.5, 3) * 0.6
    x += unit(high(fill(web('fsd_396240', 1.7, 4.3, 0.5), size), 2500)) * wander(size, 1.6, 0.95, 0.0) * 0.10
    x += unit(band(fill(web('wc_Howling_wind', 20, 44, 1.2), size), 500, 4200)) * 0.22
    save('StagAurora', seamless(unit(x), 1.5), loop=True, level=0.2)


def hollow(x, pitch=0.55, amount=0.8, length=1.4):
    pot = tight(web('fsd_340496', 6.52, 7.05, pitch, 0, 0.25), 0.3, 0.001)[:n(length)]
    bowl = tight(web('fsd_80128', 0.42, 2.2, pitch, 0, 0.8), 0.3, 0.001)[:n(length)]
    wet = unit(fftconvolve(x, unit(pot) * drop(len(pot) / rate, 0.18))) + 0.6 * unit(fftconvolve(x, unit(bowl) * drop(len(bowl) / rate, 0.4)))[:len(x) + len(pot) - 1] if len(bowl) >= len(pot) else unit(fftconvolve(x, unit(pot)))
    out = np.pad(x, (0, len(wet) - len(x))) if len(wet) > len(x) else x
    return unit(unit(out) + amount * unit(wet)[:len(out)])


@sound('KingRoar')
def king_roar():
    out = []
    for k in range(2):
        length = 5.0
        x = blank(length)
        lion = web('fsd_97380', (2.75, 0.05)[k], (4.1, 1.4)[k], (0.42, 0.46)[k], 0.2, 0.2)
        tiger = web('fsd_149190', 5.98, 6.6, (0.3, 0.34)[k], 0.15, 0.25)
        put(x, rises(hollow(high(lion, 60)), (0, 0.2), (0.15, 1), (0.8, 0.8), (1, 0)), 0.25, 1.0)
        put(x, rises(hollow(high(tiger, 70), 0.42), (0, 0), (0.3, 1), (1, 0)), 0.35, 0.75)
        put(x, trim(web('fsd_376671', (15.0, 13.8)[k], 19.8, (0.8, 0.74)[k], 0.1), 4.6, 2.0) * np.clip(t(4.6) / 0.5, 0, 1)[:n(4.6)], 0.0, 0.7)
        put(x, trim(high(web('fsd_155461', 0.14, 4.5, 0.8), 60), 4.6, 3.0), 0.22, 0.4)
        put(x, rises(hollow(high(web('fsd_395397', (1.0, 5.0)[k], (4.4, 8.4)[k], 0.8), 300), 0.6), (0, 0), (0.25, 1), (1, 0)), 0.2, 0.5)
        put(x, links(0.6, 6, (0.4, 0.6), k * 4), 0.05, 0.4)
        out.append(vast(drive(unit(high(x, 38)), 1.8), 3.4, 0.35, 2400, 0.36, 0.26)[:n(6.6)])
    save('KingRoar', out, level=0.35, fade=1.8)


@sound('KingBlade')
def king_blade():
    out = []
    for k in range(3):
        x = blank(1.4)
        a, b = ((0.35, 0.95), (1.06, 1.65), (1.72, 2.2))[k]
        put(x, rises(low(web('fsd_112155', a, b, (0.6, 0.55, 0.5)[k]), 4200), (0, 0), (0.22, 1), (1, 0)), 0, 1.0)
        put(x, rises(low(web('fsd_243752', (0.14, 0.84, 2.84)[k], (0.42, 1.11, 3.1)[k], 0.36), 2600), (0, 0), (0.3, 1), (1, 0)), 0.02, 0.7)
        put(x, rises(high(web('fsd_267547', 1.0, 3.2, (0.42, 0.46, 0.38)[k]), 500)[:n(1.35)], (0, 0), (0.14, 1), (1, 0)), 0.05, 0.45)
        put(x, rises(web('fsd_144495', 0.2, 3.0, (0.8, 0.75, 0.84)[k])[:n(1.3)], (0, 0), (0.2, 1), (1, 0)), 0.05, 0.2)
        put(x, rises(low(brown(0.9), 170), (0, 0), (0.3, 1), (1, 0)), 0.0, 0.5)
        out.append(drive(unit(x), 1.5))
    save('KingBlade', out, level=0.3, fade=0.4)


@sound('KingChain')
def king_chain():
    out = []
    for k in range(3):
        x = blank(1.7)
        put(x, clang(k, 0.6), 0, 0.8)
        put(x, thud(0.4, (74, 69, 79)[k], 0.07), 0, 0.6)
        put(x, chain(k + 3, 0.6, 0.6), 0, 0.6)
        put(x, links(1.3, 14, (0.5, 0.8), k * 6 + 2, -0.1), 0.05, 0.9)
        put(x, rises(low(web('fsd_112155', 0.35, 0.95, 0.7), 3000), (0, 0.4), (0.25, 1), (1, 0)), 0.0, 0.5)
        put(x, rises(high(tidy('fsd_336888', 3.3, 5.3, (9.0, 9.7), 0.6, pitch=1.4), 300)[:n(1.2)], (0, 0.3), (0.2, 1), (1, 0)), 0.02, 0.3)
        out.append(shape(drive(unit(x), 1.8), ((0, 1), (0.5, 0.7), (1, 0))))
    save('KingChain', out, level=0.29, fade=0.35)


barrels = (0.53, 1.08, 1.64, 2.2, 2.9, 3.42, 6.55, 7.53)
drums = (0.21, 0.73, 1.2, 1.67, 2.1, 2.55, 3.02, 3.51, 3.94, 4.42, 4.87, 5.33)


def clang(k, pitch=0.6, length=0.8):
    x = blank(length + 0.2)
    put(x, trim(hit('fsd_340496', barrels[k % 8], min(length * pitch, 0.44), pitch), length, 0.3), 0, 1.0)
    put(x, trim(hit('fsd_340533', drums[(k * 5) % 12], 0.36, pitch * 1.15), length, 0.25), 0.003, 0.5)
    return x


def mail(k, pitch=0.9, length=0.3):
    drops = (0.3, 1.05, 1.85, 2.75, 3.6, 4.5, 5.7, 7.6, 8.65, 9.35, 10.2, 10.95, 11.9)
    a = drops[k % 13]
    return high(web('fsd_147589', a - 0.16, a + length * pitch, pitch, 0, 0.08), 700)


@sound('KingStep')
def king_step():
    out = []
    for k in range(4):
        x = blank(1.1)
        put(x, thud(0.7, (50, 46, 52, 48)[k], 0.13), 0, 1.0)
        put(x, boom(k * 2, 0.5, 0.8, 1500), 0, 0.8)
        put(x, clang(k, (0.5, 0.46, 0.53, 0.48)[k], 0.7), 0.006, 0.5)
        put(x, mail(k * 3, 0.6, 0.4), 0.05, 0.22)
        out.append(drive(unit(x), 2.2))
    save('KingStep', out, level=0.31, fade=0.3)


@sound('DragonRoar')
def dragon_roar():
    out = []
    for k in range(2):
        length = 5.4
        x = blank(length)
        put(x, trim(web('fsd_320345', 2.93, 5.5, (0.62, 0.55)[k], 0.1), 4.7, 1.2), 0.0, 1.0)
        put(x, rises(web('fsd_97380', (5.05, 6.9)[k], (6.3, 7.75)[k], (0.36, 0.32)[k], 0.25), (0, 0), (0.2, 1), (1, 0)), 0.15, 0.85)
        put(x, rises(low(high(web('nps_nri-AlligatorEVER1', (8.6, 22.3)[k], (10.8, 24.6)[k], 0.6), 45), 900), (0, 0), (0.3, 1), (1, 0)), 0.1, 0.8)
        put(x, rises(high(web('fsd_149190', 5.98, 6.6, 0.42, 0.3), 200), (0, 0), (0.3, 1), (1, 0)), 0.3, 0.55)
        put(x, rises(high(web('fsd_164747', (18.8, 24.0)[k], (21.4, 26.4)[k], 0.7), 200)[:n(3.6)], (0, 0), (0.4, 1), (1, 0)), 0.4, 0.3)
        put(x, scatter(4.5, [icy(i, 0.8) for i in range(8)] + [shards(i, 0.8) for i in range(4)], 22, 1.6, (0.6, 1.4), (0.1, 0.45), 0.3), 0.0, 0.5)
        out.append(vast(drive(unit(x), 2.3), 3.6, 0.3, 1700, 0.4, 0.25)[:n(7.0)])
    save('DragonRoar', out, level=0.38, fade=1.8)


@sound('DragonWing')
def dragon_wing():
    out = []
    for k in range(4):
        key, a, b = (('fsd_244976', 0.01, 0.4), ('fsd_244977', 0.01, 0.4), ('fsd_244978', 0.01, 0.36), ('fsd_244979', 0.01, 0.36))[k]
        x = blank(1.3)
        put(x, high(web(key, a, b, 0.42, 0, 0.1), 28), 0, 1.0)
        put(x, high(web(key, a, b, 0.75, 0, 0.1), 300), 0.05, 0.6)
        put(x, rises(low(web('fsd_112155', (0.35, 1.06, 1.72, 0.35)[k], (0.95, 1.65, 2.25, 0.95)[k], 0.45), 1800), (0, 0), (0.35, 1), (1, 0)), 0.0, 0.9)
        put(x, scatter(0.9, [shards(i, 1.1) for i in range(6)] + [tink(i, 1.3, 0.4) for i in range(5)], 9, 0.25, (0.8, 1.5), (0.1, 0.4), 0.15), 0, 0.18)
        out.append(drive(unit(x), 1.5))
    save('DragonWing', out, level=0.3, fade=0.35)


@sound('DragonBreath')
def dragon_breath():
    length = 5.0
    size = length + 1.0
    x = power(high(fill(web('fsd_423009', 1.3, 4.1, 0.8), size), 55))
    x += power(band(fill(web('wc_Howling_wind', 14, 40, 1.6), size), 300, 6000)) * 0.5
    x += power(high(fill(web('fsd_396890', 1.0, 3.0, 0.7), size), 90)) * 0.35
    ice = blank(size)
    for i in range(90): put(ice, shards(i, A.rng.uniform(0.7, 1.7)), A.rng.uniform(0, size - 0.6), A.rng.uniform(0.15, 0.7))
    for i in range(60): put(ice, icy(i, A.rng.uniform(0.6, 1.4), 0.12), A.rng.uniform(0, size - 0.3), A.rng.uniform(0.2, 0.8))
    x += power(ice) * 0.85
    x += power(glass(size, 0.75)) * 0.12
    save('DragonBreath', seamless(drive(unit(x), 1.4), 1.0), loop=True, level=0.3)


@sound('DragonCrystal')
def dragon_crystal():
    out = []
    for k in range(4):
        x = blank(1.9)
        put(x, boom(k + 2, 0.55, 0.8, 1800), 0, 0.9)
        put(x, thud(0.45, 64, 0.09), 0, 0.55)
        put(x, shards(k, 0.55), 0, 0.7)
        put(x, icy(k * 3, 0.42, 0.3), 0, 0.7)
        put(x, shards(k + 3, 0.8), 0.03, 0.45)
        for i, p in enumerate((0.5, 0.75, 1.0)): put(x, tink(i + k, p * (1 + 0.04 * k), 1.0), 0.015 * i, 0.4)
        at = 0.09
        for i in range(12):
            put(x, icy(i + k * 3, 0.5 + 0.05 * i, 0.22), at, 0.6 * 0.88 ** i)
            put(x, tink(i + k, 0.8 + 0.07 * i, 0.4), at, 0.16 * 0.92 ** i)
            at += 0.045 * 1.16 ** i
        put(x, scatter(1.2, [shards(i, 1.2) for i in range(6)], 10, 0.3, (0.8, 1.6), (0.1, 0.4), 0.1), 0, 0.35)
        out.append(drive(unit(x), 1.8))
    save('DragonCrystal', out, level=0.31, fade=0.5)


songs = ((0.2, 0.62), (1.0, 1.45), (2.65, 3.05), (3.85, 4.3), (5.1, 5.5), (6.1, 6.45))


def whale(k, pitch=0.3, bend=0.2):
    a, b = songs[k % 6]
    return shape(low(high(tidy('nps_nri-HumpbackGLBA', a, b, (1.7, 2.5), 0.93, pitch=pitch, bend=bend), 60), 2200), ((0, 0), (0.25, 1), (0.75, 0.9), (1, 0)))


@sound('MedusaCall')
def medusa_call():
    out = []
    for k in range(2):
        x = blank(5.6)
        for i, (at, p, g) in enumerate(((0.1, 0.3, 1.0), (1.5, 0.24, 0.9), (2.6, 0.36, 0.6))): put(x, whale(k * 3 + i, p * (1, 0.92)[k]), at, g)
        orca = tidy('nps_nri-KillerWhaleGLBA', 3.7, 6.6, (1.6, 3.2), 0.93, pitch=0.62, bend=0.2)
        put(x, rises(low(high(orca, 220), 3800)[:n(4.4)], (0, 0), (0.4, 1), (1, 0)), 0.5, 0.32)
        put(x, rises(glass(5.2, 0.75), (0, 0), (0.5, 1), (1, 0)), 0.1, 0.18)
        put(x, rises(glass(5.0, 1.122), (0, 0), (0.6, 1), (1, 0)), 0.2, 0.12)
        put(x, rises(low(high(web('fsd_271331', 4, 7, 0.55), 80), 900)[:n(5.0)], (0, 0), (0.3, 1), (1, 0)), 0.0, 0.18)
        out.append(vast(unit(x), 4.5, 0.6, 2400, 0.45, 0.35)[:n(7.8)])
    save('MedusaCall', out, level=0.32, fade=2.2)


@sound('MedusaPulse')
def medusa_pulse():
    out = []
    for k in range(2):
        x = blank(2.6)
        put(x, low(thud(0.5, 62, 0.1), 700), 0, 0.55)
        put(x, trim(web('fsd_155462', 0.05, 3, (1.9, 1.8)[k]), 0.7, 0.6), 0, 0.3)
        swellup = reverse(trim(web('fsd_316642', 0.25, 3.2, (1.6, 1.5)[k]), 1.0, 0.9))
        put(x, rises(low(swellup, 2600), (0, 0), (0.9, 1), (1, 0.3)), 0.0, 0.7)
        put(x, rises(glass(1.05, (1.0, 1.06)[k]) * np.linspace(0.2, 1, n(1.05)), (0, 0), (0.95, 1), (1, 0)), 0.0, 0.3)
        time = t(1.0)
        put(x, np.sin(2 * np.pi * np.cumsum(np.interp(time, (0, 1), (34, 72))) / rate) * (time / 1.0) ** 1.6, 0.0, 0.7)
        put(x, thud(1.1, 44, 0.28), 1.0, 1.0)
        put(x, trim(web('fsd_155462', 0.05, 4, (1.3, 1.2)[k]), 1.5, 1.3), 1.0, 0.4)
        put(x, rises(low(high(web('fsd_271331', 8, 9.4, 0.8), 120), 1600), (0, 1), (1, 0)), 1.03, 0.35)
        out.append(room(drive(unit(x), 1.4), 1.6, 0.22, 2600)[:n(3.4)])
    save('MedusaPulse', out, level=0.31, fade=0.9)


@sound('MedusaBolt')
def medusa_bolt():
    out = []
    for k, (key, a, b, p) in enumerate((('fsd_75721', 9.33, 11.6, 1.15), ('fsd_320049', 0.62, 2.6, 1.1), ('fsd_75721', 1.36, 3.4, 1.05), ('fsd_186907', 5.28, 7.6, 1.2))):
        x = blank(2.2)
        put(x, shape(tight(web(key, a, b, p, 0, 0.8), 0.3, 0.001)[:n(2.0)], ((0, 1), (0.12, 0.6), (0.5, 0.25), (1, 0))), 0, 1.0)
        zap = high(web('fsd_396240', (0.74, 1.02, 1.55, 1.6)[k], (1.2, 1.4, 2.1, 2.2)[k], (1.2, 1.1, 1.0, 0.9)[k]), 500)
        put(x, shape(unit(zap)[:n(0.45)], ((0, 1), (0.3, 0.7), (1, 0))), 0, 0.75)
        put(x, high(white(0.05), 2500) * drop(0.05, 0.008), 0, 0.12)
        put(x, tink(k, (0.75, 0.8, 0.7, 0.85)[k], 0.9), 0.01, 0.35)
        put(x, tink(k + 1, (1.12, 1.2, 1.05, 1.27)[k], 0.9), 0.015, 0.2)
        put(x, thud(0.6, 52, 0.1), 0.0, 0.7)
        out.append(shape(drive(unit(x), 2.6), ((0, 1), (0.5, 0.6), (1, 0))))
    save('MedusaBolt', out, level=0.36, fade=0.6)


@sound('MedusaFloat')
def medusa_float():
    out = []
    for k in range(3):
        x = blank(2.8)
        put(x, rises(low(high(web('fsd_271331', (2, 9, 14)[k], (3.4, 10.4, 15.4)[k], 0.55), 70), 1100), (0, 0), (0.3, 1), (1, 0)), 0.0, 0.7)
        put(x, rises(low(web('fsd_244977', 0.0, 0.42, 0.2), 700), (0, 0), (0.4, 1), (1, 0)), 0.15, 0.9)
        put(x, whale(k + 1, (0.42, 0.36, 0.48)[k]), 0.5, 0.35)
        put(x, rises(glass(2.4, (0.89, 1.0, 1.122)[k]), (0, 0), (0.5, 1), (1, 0)), 0.1, 0.16)
        out.append(room(unit(x), 1.6, 0.3, 2000)[:n(3.4)])
    save('MedusaFloat', out, level=0.2, fade=0.9)


def grind(a, length, pitch=0.6, tone=3000):
    mill = power(low(high(fill(web('wc_WWS_Quern', 6, 54, pitch), a + length + 1), 45), tone))[n(a):n(a + length)]
    crush = power(low(high(fill(web('fsd_164747', 15.2, 26.2, pitch * 0.9), a + length + 1), 80), tone * 1.4))[n(a):n(a + length)]
    return unit(mill + 0.7 * crush)


@sound('FortressRoar')
def fortress_roar():
    out = []
    for k in range(2):
        length = 5.6
        x = blank(length)
        put(x, rises(ghost('fsd_352374', (0.5, 6.0)[k], (3.4, 8.8)[k], 0.4, 0.3, 28, 900)[:n(5.0)], (0, 0), (0.15, 1), (0.7, 0.9), (1, 0)), 0.1, 1.0)
        put(x, rises(ghost('fsd_252867', (2, 10.5)[k], (4.6, 13)[k], 0.36, 0.2, 28, 1500)[:n(5.0)], (0, 0), (0.2, 1), (1, 0)), 0.1, 0.7)
        put(x, rises(grind(k * 5, 4.8, 0.55), (0, 0), (0.1, 1), (0.6, 0.8), (1, 0)), 0.0, 0.75)
        put(x, rises(high(tidy('fsd_336888', (0.6, 3.2)[k], (2.4, 5.2)[k], (9.0, 9.7), 0.5, pitch=0.55), 90), (0, 0), (0.25, 1), (1, 0)), 0.3, 0.6)
        put(x, rises(web('fsd_97380', 6.9, 7.75, 0.24, 0.2), (0, 0), (0.3, 1), (1, 0)), 0.5, 0.6)
        put(x, scatter(5.0, rubble(), 26, 1.8, (0.5, 1.1), (0.2, 0.8), 0.2, 0.3), 0, 0.5)
        put(x, thud(2.0, 34, 0.6), 0.08, 0.6)
        out.append(vast(drive(unit(x), 2.0), 3.4, 0.28, 1400, 0.4, 0.24)[:n(7.4)])
    save('FortressRoar', out, level=0.38, fade=1.8)


@sound('FortressBell')
def fortress_bell():
    out = []
    for k in range(2):
        length = 6.6
        x = blank(length)
        p = 0.34
        put(x, trim(web('fsd_144493', 0.0, 6.0, p), 6.4, 4.5), 0, 1.0)
        put(x, trim(web('fsd_144494', 0.0, 6.0, p * 0.75), 6.4, 4.6), 0, 0.55)
        put(x, trim(web('fsd_160689', 1.2, 5.5, p * 1.9), 6.2, 4.5), 0, 0.8)
        put(x, trim(low(web('fsd_316642', 0.2, 8, 0.8), 1500), 6.2, 4.8), 0, 0.45)
        put(x, clang(k * 3 + 1, 0.42, 0.7), 0, (0.4, 0.55)[k])
        put(x, thud(0.9, 58, 0.16), 0, 0.5)
        out.append(vast(drive(unit(x), 1.3), 3.6, 0.24, 1800, 0.44, 0.2)[:n(8.0)])
    save('FortressBell', out, level=0.36, fade=3.0)


@sound('FortressBallista')
def fortress_ballista():
    out = []
    for k in range(3):
        x = blank(1.5)
        put(x, hit('fsd_124430', (3.99, 19.83, 6.85)[k], 0.7, (0.5, 0.46, 0.42)[k]), 0, 1.0)
        put(x, tight(web('fsd_72208', 1.0, 2.2, (0.62, 0.55, 0.58)[k], 0, 0.6), 0.3, 0.001), 0.0, 0.6)
        put(x, high(hit('fsd_352181', (2.66, 3.58, 2.66)[k], 0.35, (0.6, 0.55, 0.5)[k]), 80), 0.0, 0.5)
        put(x, thud(0.5, (62, 58, 66)[k], 0.09), 0, 0.8)
        put(x, rises(web('fsd_112155', (1.06, 0.35, 1.72)[k], (1.65, 0.95, 2.2)[k], 0.7, 0.5), (0, 0), (0.12, 1), (1, 0)), 0.05, 0.65)
        put(x, links(0.35, 4, (0.5, 0.7), k), 0.12, 0.25)
        out.append(drive(unit(x), 2.2))
    save('FortressBallista', out, level=0.35, fade=0.4)


@sound('FortressStep')
def fortress_step():
    out = []
    for k in range(4):
        x = blank(2.0)
        put(x, thud(1.2, (36, 33, 38, 34)[k], 0.24), 0, 1.0)
        put(x, boom(k * 2 + 1, (0.32, 0.29, 0.34, 0.3)[k], 1.5, 900), 0, 0.95)
        put(x, high(boom(k * 3, 0.55, 0.9, 5200), 180), 0.012, 0.5)
        put(x, rises(grind(k * 3, 1.0, 0.7, 2200), (0, 1), (0.4, 0.5), (1, 0)), 0.03, 0.28)
        put(x, scatter(1.9, rubble(), 14, 0.35, (0.6, 1.2), (0.12, 0.5), 0.08, 0.5), 0, 0.6)
        put(x, scatter(1.9, grit(), 22, 0.5, (0.8, 1.5), (0.08, 0.3), 0.1), 0, 0.5)
        out.append(shape(drive(unit(high(x, 26)), 2.8), ((0, 1), (0.5, 0.6), (1, 0))))
    save('FortressStep', out, level=0.36, fade=0.5)
