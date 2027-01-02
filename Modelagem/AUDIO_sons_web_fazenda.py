from AUDIO_sons_web_fauna import *


def spot(key, count, share=0.3, gap=0.2):
    return sorted(beats(key, count, share, gap))


def piece(key, at, length=0.25, **options):
    return cut(key, max(0, at - 0.03), at + length, **options)


def knit(x, overlap=0.8):
    return seamless(x, overlap)


def drone(key, a, b, p=1.0, hp=35, lp=9000, overlap=0.8, calm=0.0):
    x = low(high(web(key, a, b, p, 0, 0.004), hp, 2), lp, 2)
    if calm: x = even(x, calm, 1)[n(0.2):]
    return unit(knit(x, overlap))


def chunk(x, length):
    return fill(x, length)


@sound('GateOpen', 'GateClose')
def gate():
    creak = [cut('f:137141', a, b, p=p, hp=90) for a, b, p in ((0.05, 2.5, 0.86), (0.85, 2.5, 0.72), (0.05, 1.7, 0.78))]
    latch = lambda p: cut('f:138320', 0.9, 1.2, p=p, hp=150)
    slam = lambda p: cut('f:138320', 1.42, 2.0, p=p, hp=70, fall=0.25)
    voices('GateOpen', 0.19, *[stack((latch(1.2 - 0.1 * k), 0, 0.5), (creak[k], 0.16, 0.8)) for k in range(3)], fade=0.15)
    voices('GateClose', 0.22, *[stack((creak[k][:n(0.8)], 0, 0.45), (slam(0.95 - 0.06 * k), 0.62, 1), (latch(1.1), 0.78, 0.4), (thud(0.25, 90, 0.05), 0.62, 0.5)) for k in range(3)], fade=0.15)


@sound('BucketFill', 'BucketSet', 'TroughPour', 'MilkSquirt', 'WaterPlants')
def water_work():
    tin = lambda f, tau=0.09: ring(0.5, [f, f * 1.59, f * 2.3, f * 2.92], tau, [1, 0.7, 0.45, 0.3])
    voices('BucketFill', 0.18, *[stack((soft(cut('f:196144', a, a + 2.2, p=p, hp=130), 0.1, 0.5), 0, 1), (cut('f:388014', b, b + 1.0, hp=150), 1.5, 0.45)) for a, p, b in ((2.5, 1.0, 1.0), (6.0, 1.04, 8.0), (11.0, 0.97, 13.0))], fade=0.4)
    voices('BucketSet', 0.19, *[stack((tin(410 + 30 * k), 0, 0.5), (thud(0.16, 120, 0.03), 0, 0.7), (cut('f:388014', 4.0 + 4 * k, 4.8 + 4 * k, hp=200), 0.05, 0.35), (tin(520 + 40 * k, 0.05), 0.12, 0.2)) for k in range(3)], fade=0.15)
    voices('TroughPour', 0.19, *[soft(cut('f:162892', a, a + 2.1, p=0.95, hp=110), 0.15, 0.6) for a in (1.5, 4.6, 8.4)], fade=0.5)
    squirts = ((0.62, 0.98), (1.55, 1.9), (1.85, 2.15), (3.1, 3.5), (4.1, 4.55), (5.75, 6.1))
    voices('MilkSquirt', 0.13, *[stack((cut('f:212178', a, b, p=0.9, hp=900, lp=9000), 0, 1), (tin(620 + 35 * k, 0.05) * 0.5, 0.05, 0.35), (low(cut('f:388014', 2.0 + k, 2.35 + k, hp=300), 3000), 0.06, 0.25)) for k, (a, b) in enumerate(squirts)])
    voices('WaterPlants', 0.15, *[soft(stack((cut('f:196145', a, a + 1.9, hp=300, share=0.01), 0, 1), (high(unit(take('RainLoop'))[n(a):n(a + 1.9)], 900), 0, 0.5)), 0.2, 0.5) for a in (3.5, 6.0, 10.2)], fade=0.4)


@sound('ShearsSnip', 'LassoThrow', 'SaddleOn')
def hand_work():
    snips = spot('fsd_390165', 14, 0.25, 0.35)
    wool = lambda k: high(unit(take('InventoryMove', k)), 500)[:n(0.25)]
    voices('ShearsSnip', 0.17, *[stack((piece('fsd_390165', snips[2 * k], 0.14, p=0.82, hp=500), 0, 1), (piece('fsd_390165', snips[2 * k + 1], 0.14, p=0.78, hp=500), 0.15, 0.7), (wool(k), 0.02, 0.35)) for k in range(5)], fade=0.06)
    voices('LassoThrow', 0.17, *[stack((speed(unit(take('Swing', k)), 0.75), 0, 0.7), (speed(unit(take('Swing', k + 1)), 0.9), 0.26, 1), (low(unit(take('InventoryMove', k)), 3000), 0.5, 0.5)) for k in range(3)], fade=0.1)
    leather = lambda a: cut('f:57801', a, a + 0.5, p=0.9, hp=200, lp=5000)
    voices('SaddleOn', 0.18, *[stack((thud(0.25, 85, 0.05), 0, 0.7), (unit(take('InventoryMove', k)), 0, 0.9), (leather(2 + 3 * k), 0.25, 0.45), (speed(unit(take('BoltClose', k)), 1.2), 0.62, 0.35)) for k in range(3)], fade=0.12)


@sound('HoeDig', 'SeedPlant', 'HarvestPull')
def field_work():
    dirt = lambda k, p=1.0: speed(unit(take('ImpactDirt', k)), p)
    grit = lambda k, p=1.0: speed(unit(take('StepGravel', k)), p)
    voices('HoeDig', 0.22, *[stack((thud(0.2, 96 + 5 * k, 0.04), 0, 0.7), (dirt(k, 0.95), 0, 0.9), (ring(0.2, [1900 + 120 * k, 3150, 4700], 0.03, [1, 0.5, 0.3]), 0, 0.07), (grit(k, 0.75), 0.1, 0.7), (grit(k + 2, 0.9), 0.26, 0.45)) for k in range(4)], fade=0.1)
    voices('SeedPlant', 0.13, *[stack((low(grit(k, 1.2), 5000), 0, 0.7), (low(grit(k + 1, 0.95), 3500), 0.17, 1), (thud(0.1, 130, 0.02), 0.34, 0.5), (dirt(k, 1.3), 0.34, 0.35)) for k in range(3)], fade=0.08)
    leaves = lambda a: cut('f:140776', a, a + 0.45, hp=300)
    voices('HarvestPull', 0.18, *[stack((leaves(a), 0, 0.8), (cut('f:167507', b, b + 0.14, p=0.75, hp=200), 0.27, 0.6), (dirt(k, 1.1), 0.3, 0.6), (leaves(a + 1), 0.34, 0.5)) for k, (a, b) in enumerate(((3, 0.95), (8, 2.65), (13, 11.7), (18, 12.1)))], fade=0.1)


@sound('MillLoop', 'OvenDoor', 'OvenLoop', 'FryLoop', 'BoilLoop', 'CookSteam', 'CookBurnt')
def stove():
    length = 9.0
    grain = low(high(even(web('fsd_418790', 10.6, 14.9, 0.5), 0.7), 90), 4200)
    grain = fill(unit(grain), length + 1)
    stone = unit(low(high(brown(length + 1), 45), 420))
    turn = 0.68 + 0.32 * np.sin(2 * np.pi * t(length + 1) * (3 / length))
    x = stack((grain * turn, 0, 1), (stone * (0.7 + 0.3 * turn), 0, 0.5))
    for k in range(3): put(x, cut('f:137141', 0.1 + k * 0.6, 0.7 + k * 0.6, p=0.55, hp=70, lp=2200), 1.1 + 3 * k, 0.16)
    save('MillLoop', knit(x[:n(length + 0.8)]), loop=True, level=0.15)
    voices('OvenDoor', 0.19, ('f:234735', 0.15, 1.75, o(p=0.82, hp=70, fall=0.2)), stack((cut('f:234735', 2.45, 3.5, p=0.85, hp=70), 0, 0.5), (cut('f:234735', 3.7, 4.2, p=0.8, hp=60), 0.9, 1)), fade=0.15)
    fire = low(unit(take('FireCrackle')), 5200)
    roar = unit(low(high(brown(len(fire) / rate), 50), 260))
    save('OvenLoop', knit(fire * 0.8 + roar * 0.45), loop=True, level=0.14)
    save('FryLoop', drone('fsd_353124', 8.9, 20.5, 1.0, 250, 11000), loop=True, level=0.13)
    bubbles = drone('fsd_248296', 2, 14, 0.9, 110, 6000)
    save('BoilLoop', bubbles, loop=True, level=0.13)
    hiss = lambda a, p: shape(cut('f:182359', a, a + 1.6, p=p, hp=900, lp=9000, share=0.01), ((0, 0), (0.05, 1), (0.35, 0.45), (1, 0)))
    voices('CookSteam', 0.15, hiss(3, 1.0), hiss(8, 0.92), hiss(14, 1.08), fade=0.4)
    sizzle = lambda a: shape(cut('f:334672', a, a + 1.5, hp=500, share=0.01), ((0, 0), (0.06, 1), (0.5, 0.5), (1, 0)))
    voices('CookBurnt', 0.18, *[stack((sizzle(a), 0, 1), (hiss(b, 0.8), 0.1, 0.5), (piece('fsd_237359', 7.0, 0.1, p=0.6), 0.02, 0.4)) for a, b in ((2, 5), (9, 11))], fade=0.4)


@sound('KnifeChop', 'DoughKnead', 'BiteCrunch', 'BiteSoft', 'CookDing', 'KettleWhistle')
def table():
    chops = spot('fsd_237359', 30, 0.3, 0.18)
    voices('KnifeChop', 0.18, *[stack((piece('fsd_237359', chops[3 * k + 1], 0.16, hp=90), 0, 1), (cut('f:167507', 0.9 + 0.06 * k, 1.0 + 0.06 * k, hp=600), 0, 0.3)) for k in range(5)], fade=0.06)
    voices('DoughKnead', 0.14, *[stack((thud(0.28, 88, 0.06), 0, 0.6), (low(unit(take('InventoryMove', k)), 1900), 0, 0.8), (cut('f:265109', 0.1 + 0.3 * k, 0.6 + 0.3 * k, p=0.7, lp=2600), 0.08, 0.45)) for k in range(3)], fade=0.12)
    crunch = lambda a, b, p=1.0: cut('f:167507', a, b, p=p, hp=130)
    voices('BiteCrunch', 0.19, crunch(11.55, 12.25), crunch(0.72, 1.3), crunch(1.35, 1.75), crunch(2.55, 2.95), cut('f:408051', 0.28, 0.95, hp=130), cut('f:365554', 11.8, 12.3, hp=200))
    voices('BiteSoft', 0.15, *[low(cut('f:365554', a, b, p=0.8, hp=120), 3000) for a, b in ((6.0, 6.5), (7.3, 7.8), (8.1, 8.6), (16.0, 16.5))])
    bell = lambda p, late=0.0: cut('f:196106', 0.03, 2.4, p=p, hp=300, fall=0.8)
    voices('CookDing', 0.15, stack((bell(1.0), 0, 1), (bell(1.0), 0.2, 0.85)), stack((cut('f:433646', 8.25, 9.3, hp=400, fall=0.5), 0, 1), (bell(1.26), 0.16, 0.6)), fade=0.5)
    steam = unit(high(pink(2.9), 2500))
    save('KettleWhistle', soft(stack((cut('f:265017', 12.2, 15.2, p=0.92, hp=400, lp=7000, fall=0.9), 0, 1), (shape(steam, ((0, 0.3), (0.5, 1), (1, 0))), 0, 0.12)), 0.5, 0.9), level=0.11, fade=0.8)


@sound('OarStroke', 'SailFlap', 'SailHoist', 'RopeCreak', 'HullCreak', 'HullSlap', 'HullBump', 'AnchorDrop', 'AnchorRaise')
def deck():
    dips = (('f:316579', 0.3, 1.5), ('f:316594', 0.35, 1.6), ('f:316593', 0.2, 1.4), ('f:316579', 0.5, 1.7))
    creak = lambda a, length, p=1.0, lp=3500: cut('f:137141', a, a + length, p=p, hp=130, lp=lp)
    voices('OarStroke', 0.18, *[stack((creak(0.3 + 0.55 * k, 0.35, 0.7), 0, 0.2), (speed(unit(take('BuildPlace')), 0.8 + 0.06 * k), 0.06, 0.25), (cut(key, a, b, p=0.92, hp=90, fall=0.25), 0.1, 1)) for k, (key, a, b) in enumerate(dips)], fade=0.25)
    cloth = lambda k, p: speed(unit(take('ParachuteFold', k)), p)
    voices('SailFlap', 0.18, *[stack((low(flap(k, 2, 0.45, 0.2), 1800), 0, 1), (low(cloth(k, 0.8), 2500)[:n(0.7)], 0.05, 0.5)) for k in range(4)], fade=0.15)
    pull = lambda k: low(unit(take('InventoryMove', k)), 2800)
    voices('SailHoist', 0.18, *[stack(*[(pull(k + i), 0.42 * i, 0.8) for i in range(3)], *[(unit(take('ReelClick', i)), 0.1 + 0.42 * i, 0.16) for i in range(3)], (low(cloth(k, 0.7), 2000), 0.2, 0.7)) for k in range(2)], fade=0.25)
    strain = lambda a, b, p: cut('f:411087', a, b, p=p, hp=180, lp=4200, rise=0.06, fall=0.25)
    fiber = lambda a, b, p, lp: cut('f:137141', a, b, p=p, hp=120, lp=lp, rise=0.05, fall=0.25)
    voices('RopeCreak', 0.14, *[stack((fiber(a, b, p, 3600), 0, 1), (strain(c, c + 1.0, 1.1), 0, 0.3)) for a, b, p, c in ((1.75, 2.5, 0.95, 2.9), (0.9, 1.5, 0.8, 11.7), (0.1, 0.7, 0.7, 18.7))], fade=0.2)
    voices('HullCreak', 0.16, *[stack((fiber(a, b, p, 1900), 0, 1), (strain(c, c + 1.7, 0.72), 0, 0.35)) for a, b, p, c in ((1.5, 2.5, 0.5, 3.1), (0.85, 1.7, 0.44, 16.2), (0.05, 0.85, 0.42, 25.0))], fade=0.3)
    knock = lambda k: stack((thud(0.35, 74 + 6 * k, 0.07), 0, 0.5), (low(unit(take('Splash', k)), 2600), 0.02, 0.8), (cut('f:376796', 4 + 5 * k, 5.4 + 5 * k, hp=150, lp=3500, share=0.01), 0.05, 0.5))
    voices('HullSlap', 0.15, *[soft(knock(k), 0.01, 0.5) for k in range(4)], fade=0.35)
    voices('HullBump', 0.25, *[stack((thud(0.5, 62 + 7 * k, 0.1), 0, 1), (speed(unit(take('ImpactWood', k)), 0.55), 0, 0.9), (strain(3.1 + 8 * k, 3.9 + 8 * k, 0.8), 0.08, 0.35)) for k in range(3)], fade=0.2)
    links = [cut('f:147589', s - 0.25, s + 0.3, p=0.72, hp=130) for s in spot('fsd_147589', 12, 0.3, 0.5)]
    run = lambda seed: stack(*[(links[(seed + 3 * i) % len(links)], 0.13 * i, 0.55 + 0.04 * i) for i in range(9)])
    voices('AnchorDrop', 0.24, *[stack((run(k), 0, 0.9), (unit(take('SplashBig', k)), 1.15, 1), (thud(0.4, 60, 0.1), 1.15, 0.5)) for k in range(2)], fade=0.3)
    voices('AnchorRaise', 0.2, *[stack(*[(links[(k + i) % len(links)], 0.34 * i, 0.9) for i in range(6)], *[(speed(unit(take('ReelClick', i)), 0.6), 0.34 * i + 0.17, 0.35) for i in range(6)], (unit(take('WaterExit', k)), 1.5, 0.5)) for k in range(2)], fade=0.25)


@sound('OutboardStart', 'TrawlerStart', 'JetSkiStart', 'BoatStop', 'OutboardLoop', 'SpeedboatLoop', 'TrawlerLoop', 'JetSkiLoop', 'WakeLoop', 'SailWind')
def engines():
    wash = low(high(web('fsd_349067', 2, 22, 1.0, 0, 0.004), 180), 7000)
    save('WakeLoop', knit(unit(wash)[:n(14.8)]), loop=True, level=0.15)
    save('SailWind', drone('fsd_186335', 4, 18, 0.95, 70, 5000, 1.5), loop=True, level=0.14)
    outboard = drone('fsd_154833', 2, 13, 1.0, 45, 7000, calm=0.4)
    save('OutboardLoop', outboard, loop=True, level=0.2)
    fast = unit(knit(high(web('fsd_394287', 0.1, 5.5, 0.95, 0, 0.004), 40), 0.6))
    throat = low(np.resize(unit(knit(high(web('nps_motorboat', 0.35, 3.6, 0.72, 0, 0.004), 40), 0.5)), len(fast) * 6), 900)
    save('SpeedboatLoop', np.tile(fast, 2) + 0.35 * np.resize(throat, len(fast) * 2) * np.sin(np.linspace(0, np.pi, len(fast) * 2)) + 0.25 * unit(wash)[:len(fast) * 2], loop=True, level=0.21)
    diesel = drone('fsd_91533', 0.1, 11.4, 0.92, 30, 5500)
    chug = unit(drone('fsd_328615', 2, 11.5, 0.86, 45, 4500))
    hum = unit(knit(low(high(web('fsd_91533', 0.1, 11.4, 0.92, 0, 0.004), 45), 1200)[:len(chug) + n(0.8)], 0.8))
    save('TrawlerLoop', hum * 0.45 + chug[:len(hum)], loop=True, level=0.21)
    buzz = unit(knit(high(web('fsd_394287', 0.1, 5.5, 1.55, 0, 0.004), 70), 0.5))
    spray = unit(high(wash, 1200))[:len(buzz) * 3 + n(0.5)]
    save('JetSkiLoop', np.tile(buzz, 3) + 0.35 * unit(knit(spray, 0.5))[:len(buzz) * 3], loop=True, level=0.2)
    def start(key, a, b, p, loop, blend, fall):
        real = cut(key, a, b, p=p, hp=45, fall=fall, share=0.02)
        run = np.resize(loop, len(real)) * np.interp(np.arange(len(real)) / len(real), (0, blend, min(1, blend + 0.15), 1), (0, 0, 0.5, 0))
        return unit(real + run)
    voices('OutboardStart', 0.22, start('f:267973', 11.6, 14.6, 1.05, unit(outboard), 0.35, 0.9), stack((cut('f:267973', 5.55, 6.5, p=1.05, hp=80), 0, 0.6), (start('f:267973', 11.6, 14.2, 1.0, unit(outboard), 0.35, 0.9), 0.95, 1)), fade=0.5)
    voices('JetSkiStart', 0.21, start('f:60609', 9.1, 11.8, 1.35, buzz, 0.4, 0.8), fade=0.5)
    voices('TrawlerStart', 0.23, start('f:195455', 2.05, 6.3, 0.74, unit(diesel), 0.55, 1.2), fade=0.6)
    voices('BoatStop', 0.18, soft(cut('f:198893', 9.5, 12.5, hp=40, share=0.01), 0.1, 1.2), fade=0.8)


@sound('BoatHornSmall', 'BoatHornBig', 'BuoyBell')
def horns():
    open_air = lambda x, seconds: unit(room(x, seconds, 0.2, 1500))
    voices('BoatHornSmall', 0.23, open_air(cut('f:346108', 0.42, 1.6, p=1.25, hp=90, fall=0.12), 1.6), open_air(cut('f:420716', 0.1, 1.5, p=1.5, hp=90, fall=0.15), 1.6), fade=0.5)
    voices('BoatHornBig', 0.26, open_air(cut('f:420716', 0.08, 5.3, p=0.95, hp=40, fall=0.5), 2.8), open_air(cut('f:371290', 5.5, 9.0, p=0.9, hp=40, fall=0.5), 2.8), fade=1.2)
    toll = lambda p: cut('f:196106', 0.03, 1.1, p=p, hp=110, lp=5000, fall=1.4)
    voices('BuoyBell', 0.16, *[open_air(stack((toll(0.37), 0, 1), (toll(0.37), at, 0.6)), 1.4) for at in (1.1, 1.7)], fade=1.2)


@sound('SeagullCry', 'WavesFar', 'UnderwaterNear', 'UnderwaterDeep')
def shore():
    web('fsd_331685', 0, 0.1)
    held['gulls'] = high(held['fsd_331685'], 900, 4)
    held['gulls?'] = 'fsd_331685'
    voices('SeagullCry', 0.17, *[cut('gulls', s - 0.25, s + 0.7, hp=900, rise=0.04, fall=0.3) for s in spot('gulls', 4, 0.2, 2.0)], ('n:western-gull', 0.7, 2.3, o(hp=700, rise=0.05, fall=0.3)), fade=0.15)
    save('WavesFar', drone('fsd_400660', 2, 27, 0.9, 60, 2200, 3.0, calm=0.55), loop=True, level=0.13)
    surface = low(high(web('glba_0f9867d8', 1, 30, 0.9, 0, 0.004), 50), 1600)
    rolling = np.resize(low(high(web('fsd_258376', 0.1, 11.4, 0.9, 0, 0.8), 60), 1800), len(surface))
    bubbles = blank(len(surface) / rate)
    for k, at in enumerate((2.0, 7.5, 13.2, 19.8, 26.0)): put(bubbles, low(unit(take('Bubbles', k)), 1500), at, 0.25)
    save('UnderwaterNear', knit(unit(surface) + 0.35 * unit(rolling) + 0.6 * bubbles, 3.0), loop=True, level=0.14)
    deep = low(high(web('glba_0f9867d8', 1, 30, 0.55, 0, 0.004), 35), 420)[:n(36)]
    far = blank(len(deep) / rate)
    for a, b, at in ((1.2, 4.6, 6.0), (38.2, 40.6, 21.0)): put(far, low(cut('o:Meno_humpback', a, b, p=0.7, hp=70, lp=700, rise=0.5, fall=1.2), 500), at, 0.3)
    save('UnderwaterDeep', knit(unit(deep) + unit(room(far, 3.0, 0.9, 600))[:len(deep)] * 0.22, 4.0), loop=True, level=0.14)


@sound('CallWhistle')
def whistle():
    voices('CallWhistle', 0.17, air(cut('w:Human_whistling', 0.12, 1.4, hp=500), 0.15, 0.9), air(cut('w:Human_whistling', 0.44, 1.4, p=0.95, hp=500), 0.15, 0.9), air(cut('w:Wolf_whistle', 1.02, 2.25, p=0.92, hp=500), 0.15, 0.9), fade=0.2)


@sound('Gaivota')
def far_gulls():
    web('fsd_331685', 0, 0.1)
    held['gulls'] = high(held['fsd_331685'], 900, 4)
    held['gulls?'] = 'fsd_331685'
    folder_out = os.path.join(A.bank, '..', 'Ambience', 'OneShots')
    spots = spot('gulls', 8, 0.15, 1.5)
    first = stack(*[(cut('gulls', s - 0.25, s + 0.7, hp=900, rise=0.05, fall=0.3), 1.1 * i, g) for i, (s, g) in enumerate(zip(spots[:2], (1, 0.7)))])
    second = cut('n:western-gull', 0.1, 3.3, hp=700, rise=0.08, fall=0.5)
    for k, x in enumerate((first, second)):
        x = finish(unit(room(low(x, 5500), 1.8, 0.3, 2500)), 0.16, fade=0.6)
        sf.write(os.path.join(folder_out, 'Gaivota_%d.wav' % (k + 1)), resample_poly(x, 1, 2), 22050, subtype='PCM_16')
    print('Gaivota', len(spots))
