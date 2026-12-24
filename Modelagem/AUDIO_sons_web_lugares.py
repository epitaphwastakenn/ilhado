from AUDIO_sons_web import *

hall = 3.2


def distant(x, amount=0.6, tone=2200, tail=hall):
    return room(x, tail, amount, tone)


def creak(key, a, b, pitch, bend=0.1, floor=55):
    x = high(web(key, a, b, pitch, bend, 0.5), floor)
    return shape(unit(x), ((0, 0), (0.15, 1), (0.8, 0.8), (1, 0)))


def scene(length, bed, events, extra=0.0):
    x = blank(length + 8)
    for y, at, gain in events: put(x, y, at, gain)
    k = n(length)
    x[:n(8)] += x[k:k + n(8)]
    return x[:k] + bed[:k] * extra if bed is not None else x[:k]


@sound('SteelCreak')
def steel_creak():
    length = 64.0
    events = [(distant(creak('fsd_31231', 0.0, 2.1, 0.5), 0.8), 3.0, 0.8), (distant(creak('fsd_31236', 4.1, 6.0, 0.5, 0.2), 0.8), 17.5, 0.6), (distant(low(hit('fsd_378558', 0.1, 3.0, 0.7), 900), 0.5), 18.2, 0.45), (distant(creak('fsd_188000', 5.6, 8.2, 0.42), 0.9), 31.0, 0.7), (distant(creak('fsd_31231', 1.9, 3.9, 0.62, -0.15), 0.8), 45.0, 0.75), (distant(creak('fsd_109710', 0.6, 2.4, 0.36, 0.25), 0.9), 55.5, 0.45)]
    save('SteelCreak', low(scene(length, None, events), 3200), loop=True, level=0.17)


@sound('DerrickGroan')
def derrick_groan():
    length = 78.0
    events = [(distant(creak('fsd_188000', 0.3, 3.0, 0.5, 0.15), 0.35), 4.0, 0.7), (distant(creak('fsd_394673', 6.0, 8.0, 0.38, -0.1), 0.4), 19.0, 0.5), (distant(creak('fsd_31236', 0.8, 3.4, 0.55), 0.35), 35.0, 0.75), (distant(creak('fsd_117081', 2.15, 3.0, 0.3, 0.2), 0.4), 49.0, 0.4), (distant(creak('fsd_31231', 0.0, 3.0, 0.72, -0.2), 0.35), 62.0, 0.7)]
    slap = [hit('fsd_274846', a, 0.6, 0.62) for a in (0.2, 1.38, 2.7)]
    for at in (12.0, 12.45, 13.3, 27.0, 27.6, 43.2, 56.0, 56.35, 57.1, 71.0): events.append((distant(low(slap[int(at) % 3], 2400), 0.4), at, 0.13))
    save('DerrickGroan', low(scene(length, None, events), 3600), loop=True, level=0.17)


@sound('RailCreak')
def rail_creak():
    length = 74.0
    air = power(low(high(fill(web('DragonsMouth', 8, 76, 0.55), length + 3), 50), 240))
    air = seamless(air, 3.0)
    events = [(distant(low(hit('fsd_340493', 2.57, 0.5, 0.5), 1800), 1.0, 1800, 4.5), 6.0, 0.5), (distant(low(hit('fsd_340493', 3.13, 0.5, 0.46), 1500), 1.0, 1500, 4.5), 7.3, 0.3), (distant(low(creak('fsd_57786', 6.0, 10.8, 0.7, 0.2), 1400), 1.4, 1200, 5.0), 24.0, 0.55), (distant(low(hit('fsd_400832', 0.9, 1.4, 0.8), 1200), 1.0, 1200, 4.5), 41.0, 0.5), (distant(low(creak('fsd_31236', 4.1, 6.0, 0.8), 1500), 1.4, 1300, 5.0), 55.0, 0.35), (distant(low(hit('fsd_340493', 5.82, 0.5, 0.55), 1800), 1.0, 1800, 4.5), 66.0, 0.35)]
    save('RailCreak', scene(length, unit(air), events, 0.1), loop=True, level=0.16)


@sound('PumpHall')
def pump_hall():
    size = 36.0
    station = power(fill(web('Waterintakepumpingstation', 8, 54, 0.82), size))
    motor = power(low(fill(web('IcebreakerKuna', 44, 69, 0.5), size), 900))
    water = power(band(fill(web('WWS_Submersiblepump', 12, 58, 0.7), size), 180, 2600))
    x = station * 0.7 + motor * 0.8 * wander(size, 1.2, 0.35, 0.4) + water * 0.5
    save('PumpHall', seamless(x, 3.0), loop=True, level=0.2)


@sound('OldPump')
def old_pump():
    size = 31.0
    wall = power(low(fill(web('WWS_Submersiblepump', 10, 58, 0.55), size), 700))
    turn = power(low(fill(web('fsd_253606', 1, 25, 0.42), size), 500))
    pipe = power(band(fill(web('Waterintakepumpingstation', 10, 50, 1.1), size), 500, 2200))
    x = wall * 0.7 + turn * 0.9 + pipe * 0.22 * wander(size, 0.7, 0.6, 0.2)
    save('OldPump', seamless(x, 3.0), loop=True, level=0.19)


def drop_(k, pitch=1.0):
    k = k % 4
    if k == 0: return high(hit('fsd_273868', 0.1, 0.18, pitch), 400)
    if k == 1: return high(hit('fsd_166817', 0.47, 0.25, pitch), 250)
    if k == 2: return high(hit('fsd_50623', 5.42, 0.3, pitch * 0.9), 300)
    return high(hit('fsd_50623', 8.72, 0.3, pitch * 0.85), 300)


def drips(length, gaps, gain, tail=4.5, tone=3200, pitch=(0.7, 1.15), backward=False):
    events = []
    at = A.rng.uniform(0.5, 2.0)
    while at < length - 0.5:
        y = drop_(int(A.rng.integers(4)), A.rng.uniform(*pitch))
        y = room(y, tail, 0.75, tone)
        if backward: y = y[::-1]
        events.append((unit(y), at, gain * A.rng.uniform(0.4, 1.0)))
        at += A.rng.uniform(*gaps)
    return scene(length, None, events)


def bed(key, a, b, length, pitch=1.0, lo=None, hi=None, over=3.0):
    x = fill(web(key, a, b, pitch, 0, 0.01), length + over)
    if lo: x = high(x, lo)
    if hi: x = low(x, hi, 4)
    return power(seamless(x, over))


def slow(length, pace, depth, floor):
    x = wander(length + 2.0, pace, depth, floor)
    return seamless(x, 2.0, True)[:n(length)]


@sound('AuroraReactor')
def aurora_reactor():
    length = 34.0
    coil = bed('fsd_341609', 1.0, 7.6, length, 0.8, 40, 2200, 1.5)
    core = bed('fsd_372548', 1, 25, length, 0.55, 35, 500)
    deep = bed('fsd_328615', 1, 20, length, 0.42, 30, 260)
    x = coil * 0.5 + core * 0.9 + deep * 0.7 * slow(length, 0.5, 0.4, 0.4)
    events = [(distant(high(hit('fsd_340493', a, 0.2, p), 500), 0.5, 2600), at, g) for a, p, at, g in ((2.57, 0.9, 5.2, 1.6), (3.68, 1.1, 13.7, 1.0), (4.23, 0.8, 14.1, 1.3), (6.48, 1.0, 25.4, 1.4))]
    save('AuroraReactor', x + scene(length, None, events), loop=True, level=0.22)


@sound('RoofWind')
def roof_wind():
    length = 54.0
    x = bed('fsd_256862', 2, 22.5, length, 0.95, 70, 3000) * 0.9 * slow(length, 0.35, 0.8, 0.2)
    x += bed('Howling_wind', 29, 80, length, 0.9, 110, 2600) * 0.7 * slow(length, 0.25, 0.7, 0.2)
    x += bed('fsd_113173', 0.2, 11, length, 1.0, 180, 1800, 1.5) * 0.22 * slow(length, 0.3, 1.0, 0.0)
    events = [(distant(low(hit(key, a, 1.0, p), 1800), 0.5, 1800), at, g) for key, a, p, at, g in (('fsd_400832', 0.9, 0.9, 9.0, 1.5), ('fsd_31236', 8.05, 0.8, 9.6, 0.8), ('fsd_400832', 0.9, 1.1, 27.5, 1.0), ('fsd_31236', 7.3, 0.75, 41.2, 1.3), ('fsd_400832', 0.9, 0.85, 41.8, 0.9))]
    save('RoofWind', x + scene(length, None, events), loop=True, level=0.2)


@sound('PoolEcho')
def pool_echo():
    length = 38.0
    hum = bed('fsd_372548', 1, 25, length, 2.0, 250, 1400) * 0.05 + bed('DragonsMouth', 10, 70, length, 0.5, 60, 300) * 0.06
    x = hum + drips(length, (0.7, 3.2), 0.8, 5.5, 4200)
    save('PoolEcho', x, loop=True, level=0.18)


@sound('TowerWind')
def tower_wind():
    length = 52.0
    x = bed('Howling_wind', 30, 82, length, 0.6, 45, 700) * 0.9 * slow(length, 0.22, 0.7, 0.25)
    x += bed('NorrisBlackGrowler', 3, 29, length, 0.4, 40, 420) * 0.7 * slow(length, 0.3, 0.6, 0.3)
    x += bed('fsd_361414', 1, 18, length, 0.6, 90, 900) * 0.4 * slow(length, 0.25, 0.9, 0.0)
    x = x + 0.8 * band(x, 120, 175) + 0.5 * band(x, 235, 300)
    save('TowerWind', x, loop=True, level=0.22)


@sound('ContourModel')
def contour_model():
    length = 26.0
    glass = bed('fsd_256222', 1, 21, length, 1.0, 300, 6000)
    halo = bed('fsd_256222', 2, 20, length, 1.4983, 400, 7000)
    coil = bed('Aggressive_electric_buzzing', 0.3, 5.9, length, 1.0, 300, 3500, 1.5)
    x = glass * 0.8 * slow(length, 0.4, 0.3, 0.5) + halo * 0.35 * slow(length, 0.3, 0.6, 0.2) + coil * 0.16
    save('ContourModel', x, loop=True, level=0.16)


@sound('GatewayRoom')
def gateway_room():
    length = 46.0
    air = bed('fsd_279043', 1, 23, length, 0.45, 35, 420)
    still = bed('DragonsMouth', 8, 76, length, 0.4, 35, 220)
    trace = bed('Aggressive_electric_buzzing', 0.3, 5.9, length, 0.5, 90, 900, 1.5) * slow(length, 0.12, 1.0, 0.0) ** 2
    events = [(distant(low(hit('fsd_400832', 0.9, 1.5, 0.5), 700), 0.9, 900, 5.5), 15.0, 0.9), (distant(low(creak('fsd_31231', 0.0, 2.0, 0.4), 600), 0.9, 900, 5.5), 34.0, 0.7)]
    save('GatewayRoom', air * 0.8 + still * 0.6 + trace * 0.12 + scene(length, None, events), loop=True, level=0.18)


@sound('AlienGrowth')
def alien_growth():
    length = 32.0
    mud = bed('fsd_260101', 0.5, 19.5, length, 0.62, 60, 2600, 1.5)
    pots = bed('fsd_352904', 0.5, 14.5, length, 0.7, 90, 1800, 1.5)
    slime = bed('fsd_233589', 2.0, 7.5, length, 0.42, 110, 1900, 1.0) * slow(length, 0.5, 1.0, 0.0)
    x = mud * 0.8 + pots * 0.45 + slime * 0.4
    events = []
    for i, at in enumerate((1.0, 7.6, 14.0, 20.8, 27.0)):
        inhale = low(web('GrizzlyBearVocalizations20160520Android1', 1.1, 3.3, 0.6, 0, 0.8), 520)
        events.append((shape(unit(inhale), ((0, 0), (0.45, 1), (1, 0))), at, 2.2 if i % 2 else 1.6))
    save('AlienGrowth', x + scene(length, None, events), loop=True, level=0.18)


@sound('ServerRoom')
def server_room():
    length = 32.0
    fans = bed('fsd_275135', 1.0, 25, length, 0.9, 90, 5200)
    tower = bed('fsd_329546', 0.5, 18.2, length, 1.0, 70, 4200)
    low_ = bed('fsd_269744', 0.1, 5.3, length, 0.8, 50, 900, 1.0)
    disk = bed('fsd_378070', 1.0, 27, length, 1.0, 120, 6000)
    x = fans * 0.6 + tower * 0.5 + low_ * 0.45 + disk * 0.5
    ticks_ = pieces('fsd_201228', (0.98, 1.55, 3.4, 3.82, 5.35, 6.05), 0.03, 1.7, 1500)
    at = 1.0
    while at < length - 1:
        for i in range(int(A.rng.integers(3, 12))): put(x, ticks_[A.rng.integers(6)], min(length - 0.1, at + i * A.rng.uniform(0.03, 0.09)), A.rng.uniform(0.3, 0.8))
        at += A.rng.uniform(1.5, 5.0)
    save('ServerRoom', x, loop=True, level=0.18)


@sound('OldVent')
def old_vent():
    length = 42.0
    duct = bed('fsd_279043', 0.5, 23.5, length, 0.8, 60, 1700)
    fan = bed('fsd_118767', 0.5, 13.8, length, 0.7, 70, 1200)
    unit_ = bed('fsd_273620', 0.5, 15.8, length, 0.75, 80, 900)
    x = duct * 0.8 + fan * 0.5 * slow(length, 0.4, 0.4, 0.4) + unit_ * 0.35
    at = 0.4
    i = 0
    while at < length - 0.3:
        put(x, low(hit('fsd_400832', 0.9, 0.25, 1.5), 1500), at, 3.2 * A.rng.uniform(0.35, 0.9) * (1.0 if i % 3 else 1.5))
        at += (0.62, 0.66, 0.9)[i % 3] * A.rng.uniform(0.95, 1.08)
        i += 1
    save('OldVent', x, loop=True, level=0.17)


@sound('SandWind')
def sand_wind():
    length = 52.0
    gust = slow(length, 0.22, 0.85, 0.12)
    x = bed('fsd_213037', 0.5, 25.5, length, 0.95, 90, 2600) * 0.9 * gust
    x += bed('fsd_344887', 0.3, 19.4, length, 0.8, 110, 1500) * 0.4 * slow(length, 0.25, 0.8, 0.1)
    x += bed('fsd_256862', 2, 22.5, length, 1.1, 120, 1800) * 0.45 * slow(length, 0.3, 0.7, 0.2)
    x += bed('fsd_415287', 0.8, 5.9, length, 0.8, 2600, 9500, 1.0) * 0.16 * gust ** 1.5 * slow(length, 6, 0.6, 0.2)
    x += bed('fsd_164764', 4, 18, length, 1.2, 1500, 8000, 2.0) * 0.12 * gust
    save('SandWind', x, loop=True, level=0.19)


@sound('WellSkyWind')
def well_sky_wind():
    length = 54.0
    x = bed('fsd_351503', 2.2, 9.1, length, 0.7, 90, 1800, 1.5) * 0.7 * slow(length, 0.15, 0.6, 0.35)
    x += bed('fsd_69509', 0.5, 5.8, length, 0.8, 100, 1300, 1.2) * 0.5 * slow(length, 0.12, 0.8, 0.15)
    x += drips(length, (3.0, 9.0), 3.2, 1.4, 5000, (0.8, 1.2), True)
    save('WellSkyWind', x, loop=True, level=0.17)


@sound('WellDeep')
def well_deep():
    length = 46.0
    x = bed('DragonsMouth', 6, 78, length, 0.6, 40, 420) * 0.9 * slow(length, 0.3, 0.5, 0.4)
    x += bed('fsd_361414', 1, 18, length, 0.5, 60, 650) * 0.55 * slow(length, 0.2, 0.8, 0.1)
    x += drips(length, (2.5, 8.0), 1.1, 6.5, 2200, (0.55, 0.9))
    save('WellDeep', x, loop=True, level=0.19)


@sound('BlackWaterHall')
def black_water_hall():
    length = 46.0
    waves = fill(np.concatenate([web('fsd_279047', 0.8, 10.3, 0.75), web('fsd_279047', 13.4, 19.2, 0.75)]), length + 3)
    waves = seamless(low(high(waves, 90), 1900), 3.0)
    x = power(room(waves, 3.5, 0.4, 1800)[:n(length)]) * 0.32
    x += drips(length, (1.2, 4.5), 1.6, 6.0, 3000, (0.6, 1.0))
    save('BlackWaterHall', x, loop=True, level=0.18)
