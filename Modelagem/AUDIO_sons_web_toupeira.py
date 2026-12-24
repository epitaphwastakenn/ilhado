from AUDIO_sons_web import *

blocks = (1.06, 2.58, 4.82, 6.18, 8.12, 10.52, 12.7, 14.82, 17.08, 19.7)
steels = (0.8, 1.38, 2.0, 2.57, 3.13, 3.68, 4.23, 5.82, 6.48)
stones = (0.55, 1.7, 5.4, 7.35, 9.85, 10.35, 11.8, 15.5, 19.1, 20.6, 23.1, 25.3)
shelves = (0.55, 2.6, 4.75, 7.25, 11.6, 12.5, 13.55)
ices = (0.95, 3.1, 8.65, 12.85, 15.9)


def rubble():
    return pieces('fsd_93959', blocks, 0.5, 0.7, 40) + pieces('fsd_164747', stones, 0.35, 0.6)


def grit():
    return pieces('fsd_164747', stones, 0.22, 1.0, 200) + pieces('Assorted_gravel', (0.6, 6.4, 8.7, 11.2, 14.4, 26.4, 31.6, 48.6), 0.3, 1.0, 200)


@sound('MoleRumble')
def mole_rumble():
    length = 14.0
    size = length + 1.5
    ground = power(low(high(fill(web('wc_Earthquake', 20, 60, 1.5), size), 32), 210))
    rock = power(low(fill(web('Tamrock', 1, 21.5, 0.42), size), 190))
    mill = power(band(fill(web('Kleemann', 10, 40, 0.5), size), 45, 260))
    drift = wander(size, 1.4, 0.85, 0.1)
    x = ground * 0.8 * wander(size, 0.8, 0.8, 0.15) + rock * 0.9 * drift + mill * 0.55 * wander(size, 2.2, 0.6, 0.15)
    for i in range(9): put(x, power(low(web('fsd_93959', blocks[i], blocks[i] + 1.1, 0.42), 260)), A.rng.uniform(0.6, size - 3), A.rng.uniform(0.5, 1.3))
    save('MoleRumble', seamless(drive(unit(x), 1.1), 1.5), loop=True, level=0.3)


@sound('MoleBore')
def mole_bore():
    length = 9.0
    size = length + 1.0
    drill = power(fill(web('Tamrock', 2, 20, 0.62), size))
    mill = power(high(fill(web('Kleemann', 12, 40, 0.72), size), 50))
    chew = power(high(fill(web('fsd_164747', 15.2, 26.2, 0.75), size), 120))
    hammer = power(fill(web('fsd_400991', 1.5, 14.8, 0.55), size))
    x = drill * 0.9 + mill * 0.65 + chew * 0.95 + hammer * 0.45 * wander(size, 1.5, 0.6, 0.2) + power(low(drill, 110)) * 0.6
    x += scatter(size, rubble(), 34, size * 0.7, (0.6, 1.1), (0.8, 2.6))
    save('MoleBore', seamless(drive(unit(x), 1.4), 1.0), loop=True, level=0.3)


@sound('MoleEngine')
def mole_engine():
    length = 8.0
    size = length + 0.8
    ship = power(high(fill(web('IcebreakerKuna', 44, 68, 0.72), size), 30))
    diesel = power(fill(web('fsd_253606', 3, 24, 0.7), size))
    tank = power(fill(web('fsd_161886', 4, 14.5, 0.6), size))
    x = ship * 0.9 + diesel * 0.7 + tank * 0.5
    plates = pieces('fsd_340493', steels, 0.45, 0.42, 60)
    step = length / 26
    for i in range(int(size / step)): put(x, plates[i % len(plates)], i * step + A.rng.uniform(0, 0.012), 1.5 * A.rng.uniform(0.6, 1))
    save('MoleEngine', seamless(drive(unit(x), 1.3), 0.8), loop=True, level=0.28)


@sound('MoleCrush')
def mole_crush():
    length = 6.0
    size = length + 0.6
    tear = power(high(fill(web('fsd_78484', 0.42, 2.7, 0.62), size), 60))
    screech = power(fill(web('fsd_194995', 3.55, 5.3, 0.55), size)) * wander(size, 2.5, 0.8, 0.05)
    x = tear * 0.75 + screech * 0.55
    snaps = pieces('fsd_352181', (0.38, 1.18, 2.66, 3.58), 0.4, 0.75) + pieces('fsd_400653', (0.33, 5.8, 6.2, 8.9, 9.35, 10.55), 0.3, 0.6)
    metal = pieces('fsd_340493', steels, 0.4, 0.55) + pieces('fsd_31236', (1.2, 7.3, 7.6, 8.05), 0.5, 0.6)
    for i in range(26): put(x, snaps[A.rng.integers(len(snaps))], A.rng.uniform(0, size - 0.5), A.rng.uniform(1.2, 3.2))
    for i in range(18): put(x, metal[A.rng.integers(len(metal))], A.rng.uniform(0, size - 0.6), A.rng.uniform(1.0, 2.6))
    save('MoleCrush', seamless(drive(unit(x), 1.4), 0.6), loop=True, level=0.28)


@sound('MoleAlarm')
def mole_alarm():
    x = blank(1.8)
    for k, (a, p) in enumerate(((6.4, 1.5), (6.4, 1.42))):
        horn = web('fsd_371290', a, a + 1.0, p, 0, 0.05)
        rasp = web('ShipSodekshipssiren', 2.0, 3.2, 0.75, 0, 0.05)[:len(horn)]
        y = drive(unit(horn) + 0.7 * unit(rasp[:len(horn)]) if len(rasp) >= len(horn) else unit(horn), 3.2)
        y = band(y, 180, 4200) + 0.35 * band(y, 900, 1500)
        put(x, shape(unit(y), ((0, 0), (0.03, 1), (0.9, 1), (1, 0))), 0.02 + 0.9 * k)
    save('MoleAlarm', x, loop=True, level=0.26)


@sound('MoleCrack')
def mole_crack():
    out = []
    small = grit()
    for k in range(4):
        x = blank(1.2)
        put(x, hit('fsd_28658', (0.62, 2.62, 11.62, 13.5)[k], 0.5, 0.42), 0, 0.9)
        put(x, hit('fsd_135446', ices[k], 0.6, 0.45), 0.01, 0.8)
        put(x, low(hit('fsd_93959', blocks[k + 2], 0.5, 0.45), 900), 0, 1.0)
        x += scatter(1.2, small, 16, 0.3, (0.8, 1.5), (0.1, 0.45), 0.12)
        out.append(tight(drive(unit(x), 2.0), 0.3, 0.002)[:n(1.1)])
    save('MoleCrack', out, level=0.32, fade=0.25)


@sound('MoleBreach')
def mole_breach():
    out = []
    heavy, small = rubble(), grit()
    for k in range(2):
        x = blank(4.0)
        put(x, unit(tight(web('fsd_108641', 0.08, 3.2, (0.8, 0.72)[k]), 0.3, 0.001)), 0, 1.0)
        put(x, unit(tight(web('Explosion_LS100155' if k else 'Explosions_LS100150', 0.58 if k else 0.33, 1.5 if k else 1.4, 0.55), 0.3, 0.001)), 0, 0.8)
        put(x, thud(0.9, (44, 40)[k], 0.2), 0, 1.0)
        put(x, hit('fsd_93959', blocks[k * 3], 0.8, 0.45), 0, 0.9)
        put(x, unit(high(web('AvalancheDENA', 0.55, 5.8, (0.8, 0.88)[k], 0, 1.5), 45)), 0.1, 0.8)
        put(x, unit(web('fsd_321143', 0, 1.5, 0.5)), 0.03, 0.5)
        x += scatter(4.0, heavy, 40, 0.75, (0.5, 1.0), (0.25, 0.75), 0.12, 0.8)
        x += scatter(4.0, small, 46, 1.0, (0.7, 1.4), (0.08, 0.3), 0.3)
        out.append(shape(drive(unit(x), 2.4), ((0, 1), (0.1, 0.85), (0.5, 0.5), (1, 0))))
    save('MoleBreach', out, level=0.42, peak=0.95, fade=0.8)


@sound('MoleClaw')
def mole_claw():
    out = []
    for k in range(4):
        x = blank(0.85)
        put(x, hit('fsd_93959', blocks[k * 2], 0.45, 0.5), 0, 1.0)
        put(x, hit('fsd_340493', steels[k + 1], 0.4, 0.4), 0, 0.75)
        put(x, thud(0.35, (58, 52, 62, 55)[k], 0.07), 0, 0.8)
        drag = web('fsd_194995', 2.35 + 0.05 * k, 2.95 + 0.05 * k, 1.1)
        put(x, shape(unit(drag), ((0, 0), (0.25, 1), (1, 0))), 0.12, 0.4)
        put(x, unit(web('fsd_164747', stones[k + 4], stones[k + 4] + 0.5, 0.8)), 0.14, 0.4)
        out.append(drive(unit(x), 1.8))
    save('MoleClaw', out, level=0.34, fade=0.2)


@sound('MoleStress')
def mole_stress():
    out = []
    for key, a, b, p in (('fsd_31231', 0.0, 1.6, 0.68), ('fsd_31236', 4.1, 5.8, 0.62), ('fsd_31231', 1.9, 3.6, 0.8), ('fsd_390188', 1.2, 2.6, 0.55)):
        x = web(key, a, b, p, 0.12, 0.4)
        under = speed(x, 0.5)[:len(x)]
        out.append(shape(unit(high(x, 45)) + 0.5 * unit(low(under, 400)), ((0, 0), (0.12, 1), (0.8, 0.8), (1, 0))))
    save('MoleStress', out, level=0.26, fade=0.4)


@sound('MoleClang')
def mole_clang():
    out = []
    for k in range(5):
        x = blank(0.6)
        put(x, low(hit('fsd_340493', steels[k + 2], 0.45, (0.62, 0.55, 0.68, 0.58, 0.74)[k]), 3800), 0, 1.0)
        put(x, hit('Shipyardcrane', (40.4, 43.7, 80.4, 97.6, 104.9)[k], 0.35, 0.7, 0.5), 0, 0.35)
        put(x, thud(0.12, 150, 0.02), 0, 0.55)
        out.append(shape(x, ((0, 1), (0.5, 0.5), (1, 0))))
    save('MoleClang', out, level=0.26, fade=0.15)


@sound('MoleSteam')
def mole_steam():
    out = []
    for a, length, p in ((5.62, 1.6, 0.9), (6.1, 1.1, 1.05), (5.62, 1.35, 1.0)):
        x = web('fsd_390188', a, a + length * p, p, 0, 0.5)
        y = web('SteamlocomotiveS06', 10 + a, 10 + a + length, 1.0, 0, 0.5)
        size = min(len(x), len(y))
        z = unit(x[:size]) + 0.4 * unit(y[:size]) * np.minimum(1, np.arange(size) / n(0.03))
        out.append(shape(z, ((0, 0.6), (0.02, 1), (0.45, 0.8), (1, 0))))
    save('MoleSteam', out, level=0.26, fade=0.4)


@sound('MoleBlast')
def mole_blast():
    out = []
    heavy, small = rubble(), grit()
    for k in range(2):
        length = 6.8
        x = blank(length)
        put(x, unit(tight(web('fsd_182797', 0.5, 7.0, (0.78, 0.7)[k], 0, 2.5), 0.3, 0.001)), 0, 1.0)
        put(x, unit(tight(web('Explosions_LS100150', 0.33, 1.4, (0.5, 0.56)[k]), 0.3, 0.001)), 0, 0.9)
        put(x, thud(1.4, (38, 34)[k], 0.32), 0, 1.0)
        put(x, unit(web('fsd_120954', 0, 4.2, 0.85)), 0, 0.9)
        put(x, unit(low(web('fsd_182050', 0.98, 8.5, 0.8, 0, 3.0), 900)), 0.12, 0.6)
        x += scatter(length, heavy, 30, 1.3, (0.5, 0.95), (0.15, 0.45), 0.5, 0.5)
        x += scatter(length, small, 30, 1.8, (0.7, 1.3), (0.05, 0.2), 0.9)
        out.append(shape(drive(unit(x), 3.0), ((0, 1), (0.3, 0.75), (1, 0))))
    save('MoleBlast', out, level=0.45, peak=0.95, fade=1.8)


@sound('MoleBlastFar')
def mole_blast_far():
    out = []
    for k in range(2):
        x = blank(5.6)
        put(x, unit(low(web('fsd_182797', 0.5, 5.0, (0.6, 0.54)[k], 0, 2.5), 260, 3)), 0, 0.9)
        put(x, unit(web(('fsd_121371', 'fsd_120954')[k], 0, 3.2, 0.7, 0, 1.0)), 0, 1.0)
        put(x, unit(low(web('fsd_347855', (0.35, 1.38)[k], 6.0, 0.8, 0, 2.5), 200)), 0.35, 0.7)
        out.append(shape(drive(unit(x), 1.8), ((0, 1), (0.4, 0.7), (1, 0))))
    save('MoleBlastFar', out, level=0.36, fade=2.0)


@sound('MoleDebris')
def mole_debris():
    out = []
    heavy, small = rubble(), grit()
    for k in range(2):
        length = 4.8
        x = blank(length)
        put(x, unit(high(web('AvalancheDENA', (0.55, 2.95)[k], 5.8, (1.0, 0.62)[k], 0, 1.2), 50)), 0, 0.9)
        x += scatter(length, heavy, 60, 1.2, (0.55, 1.1), (0.25, 0.8), 0.0, 0.8)
        x += scatter(length, small, 90, 1.9, (0.8, 1.5), (0.1, 0.35), 0.2)
        out.append(shape(drive(unit(x), 1.8), ((0, 0.7), (0.05, 1), (0.5, 0.7), (1, 0))))
    save('MoleDebris', out, level=0.3, fade=1.0)


@sound('MoleCrumble')
def mole_crumble():
    out = []
    small = grit()
    for k in range(5):
        length = (1.5, 1.2, 1.8, 1.4, 1.1)[k]
        a = (8.6, 14.2, 25.6, 31.0, 38.0)[k]
        x = high(web('Assorted_gravel', a, a + length, 1.05, 0, 0.6), 220)
        x = np.pad(unit(x) * 0.7, (0, max(0, n(length) - len(x))))[:n(length)]
        x += scatter(length, small, 14, length * 0.35, (1.1, 2.0), (0.08, 0.4))
        out.append(shape(x, ((0, 0.4), (0.12, 1), (0.6, 0.6), (1, 0))))
    save('MoleCrumble', out, level=0.18, fade=0.4)


@sound('MoleOverload')
def mole_overload():
    length = 3.6
    rise = np.linspace(0, 1, n(length))
    turbine = power(high(ramped(web('fsd_140582', 1, 8.9), ((0, 0.55), (0.6, 1.15), (1, 2.1)), length), 90))
    drill = power(ramped(web('fsd_128607', 3.2, 11.8), ((0, 0.4), (0.7, 1.0), (1, 1.9)), length))
    ship = power(ramped(web('IcebreakerKuna', 44, 68), ((0, 0.6), (1, 1.7)), length))
    ground = power(low(high(ramped(web('wc_Earthquake', 20, 60), ((0, 1.2), (1, 2.6)), length), 32), 300))
    pulley = power(ramped(web('fsd_170320', 1, 14), ((0, 0.45), (1, 1.6)), length))
    x = turbine * (0.25 + 0.9 * rise ** 1.5) + drill * (0.12 + 0.75 * rise ** 1.8) + ship * (0.7 - 0.1 * rise) + ground * (0.4 + 0.8 * rise) + pulley * 0.5 * rise ** 2.5
    for a, b, at, p, g in ((1.0, 2.0, 0.9, 0.55, 0.8), (2.9, 3.8, 1.9, 0.62, 1.1), (4.0, 4.9, 2.75, 0.7, 1.5)): put(x, power(web('fsd_121677', a, b, p, -0.2)), at, g)
    beat = 0.8
    while beat < 3.5:
        put(x, hit('fsd_340493', steels[int(beat * 7) % len(steels)], 0.4, 0.45), beat, 2.6)
        beat += 0.42 - 0.09 * beat
    x = drive(unit(x), 2.0) * (0.35 + 0.65 * rise ** 1.3)
    save('MoleOverload', x[:n(length)], level=0.38, fade=0.008)


@sound('MoleStop')
def mole_stop():
    length = 4.2
    x = blank(length)
    ship = power(ramped(web('IcebreakerKuna', 44, 60), ((0, 0.75), (0.25, 0.6), (0.7, 0.12), (1, 0.05)), 2.7))
    tank = power(ramped(web('fsd_161886', 4, 14), ((0, 0.6), (0.3, 0.45), (1, 0.08)), 2.7))
    choke = 0.35 + 0.65 * np.clip(np.sin(2 * np.pi * np.cumsum(np.interp(np.linspace(0, 1, n(2.7)), (0, 1), (9, 2.5))) / rate) + 0.5, 0, 1)
    put(x, shape((ship + tank * 0.7) * choke[:len(ship)], ((0, 1), (0.6, 0.75), (1, 0))), 0, 0.3)
    put(x, unit(web('fsd_194950', 8.3, 10.0, 0.6)), 0.5, 0.5)
    put(x, unit(web('fsd_31231', 1.6, 3.4, 0.55, 0.4, 0.6)), 1.5, 0.5)
    put(x, hit('fsd_400832', 0.9, 1.6, 0.6), 2.75, 1.0)
    put(x, hit('fsd_340493', 2.57, 0.45, 0.4), 2.77, 0.6)
    put(x, hit('fsd_93959', 4.82, 0.8, 0.5), 2.95, 0.5)
    put(x, shape(unit(web('fsd_390188', 6.2, 8.4, 1.1, 0, 1.8)), ((0, 0), (0.25, 1), (1, 1))), 2.0, 0.22)
    save('MoleStop', drive(unit(x), 1.5), level=0.33, fade=0.7)
