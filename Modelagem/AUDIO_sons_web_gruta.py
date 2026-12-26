from AUDIO_sons_web_chefes import *

flaps = (4.6, 4.75, 5.07, 5.24, 5.41, 5.57, 5.72, 5.88, 6.03, 6.16, 6.3, 6.45, 6.58, 6.72, 6.85, 7.2, 7.35, 7.5, 7.66, 7.8)
chirps = ((2.2, 2.6), (4.68, 5.1), (7.15, 7.6), (9.85, 10.2), (14.45, 14.9), (16.68, 17.1))
ticks = (0.62, 2.21, 3.94, 5.19, 6.5, 7.74)
belches = ((2.45, 2.65), (3.55, 3.95), (5.35, 5.6), (7.1, 7.5), (9.35, 9.8), (10.95, 11.2), (12.75, 13.1), (16.65, 17.0), (22.8, 23.1), (24.4, 24.8))


def flap(k, pitch=0.9):
    return high(web('fsd_381954', flaps[k % 20] - 0.03, flaps[k % 20] + 0.1, pitch, 0, 0.03), 190)


def chirp(k, pitch=0.5, bend=0.4):
    a, b = chirps[k % 6]
    return shape(high(web('fsd_43823', a, b, pitch, bend, 0.05), 900), ((0, 0.4), (0.1, 1), (1, 0)))


def soft(x, cut=3000, amount=0.6):
    return x * (1 - amount) + low(x, cut, 1) * amount


def tap(k, pitch=1.4):
    return high(tink(k, pitch, 0.11), 1200) if k % 3 else icy(k, 0.9 * pitch, 0.08)


@sound('BatSwarm')
def bat_swarm():
    out = []
    for k in range(3):
        length = (1.9, 2.2, 1.7)[k]
        x = blank(length + 0.3)
        for i in range(8):
            at = A.rng.uniform(0, 0.08)
            step = A.rng.uniform(0.062, 0.085)
            own = A.rng.uniform(0.85, 1.35)
            level = A.rng.uniform(0.25, 1.0)
            wing = A.rng.integers(20)
            while at < length - 0.1:
                put(x, flap(wing, own * A.rng.uniform(0.95, 1.05)), at, level * np.sin(np.pi * min(1, at / length + 0.08)) ** 0.7)
                at += step * A.rng.uniform(0.9, 1.12)
                wing += 1
        for i in range(9): put(x, chirp(i + k, A.rng.uniform(0.75, 1.25), 0.5)[:n(0.16)], A.rng.uniform(0.05, length - 0.3), A.rng.uniform(0.15, 0.55))
        for i in range(5): put(x, high(unit(take('BatScreech', i)), 1200), A.rng.uniform(0.1, length - 0.4), A.rng.uniform(0.06, 0.16))
        put(x, rises(high(low(web('wc_Howling_wind', 15, 17, 1.0), 2400), 200)[:n(length)], (0, 0), (0.5, 1), (1, 0)), 0, 0.3)
        out.append(x)
    save('BatSwarm', out, level=0.22, fade=0.4)


@sound('BatDrop')
def bat_drop():
    out = []
    for k in range(3):
        x = blank(0.95)
        put(x, rises(high(web('fsd_243752', (0.14, 1.42, 2.85)[k], (0.42, 1.65, 3.08)[k], 0.72, 0.5), 200), (0, 0), (0.4, 1), (1, 0)), 0, 0.7)
        at = 0.2
        for i in range(8):
            put(x, flap(i + k * 5, 0.95), at, 0.5 + 0.06 * i)
            at += 0.098 * 0.93 ** i
        put(x, chirp(k * 2, 0.95, 0.6)[:n(0.2)], 0.05, 0.6)
        put(x, chirp(k * 2 + 1, 1.1, 0.6)[:n(0.16)], 0.3, 0.35)
        out.append(x)
    save('BatDrop', out, level=0.22, fade=0.12)


@sound('CrystalCrawl')
def crystal_crawl():
    out = []
    for k in range(5):
        length = (0.7, 0.9, 0.6, 1.0, 0.8)[k]
        x = blank(length + 0.4)
        at = 0.0
        i = 0
        while at < length:
            put(x, tap(i + k * 2, A.rng.uniform(1.0, 1.7)), at, A.rng.uniform(0.3, 1.0))
            put(x, high(hit('fsd_164747', (0.55, 1.7, 5.4, 7.35, 9.85, 11.8)[i % 6], 0.09, 1.3), 500), at + 0.004, A.rng.uniform(0.3, 0.7))
            at += A.rng.choice((0.045, 0.06, 0.11, 0.17))
            i += 1
        put(x, rises(shards(k, 1.4), (0, 0), (0.4, 1), (1, 0)), length * 0.4, 0.2)
        out.append(soft(x, 3200, 0.55))
    save('CrystalCrawl', out, level=0.18, fade=0.25)


@sound('CrystalBreak')
def crystal_break():
    out = []
    for k in range(4):
        x = blank(1.3)
        put(x, high(hit('fsd_257642', (0.36, 2.12, 4.8, 6.46)[k], 0.6, (0.9, 0.8, 1.0, 0.72)[k], 0.3), 160), 0, 0.6)
        put(x, shards(k, (0.85, 0.95, 0.8, 0.9)[k]), 0, 0.8)
        put(x, shards(k + 2, 1.15), 0.02, 0.5)
        put(x, icy(k * 3, 0.55, 0.25), 0, 0.8)
        put(x, high(boom(k, 0.9, 0.3, 4200), 100), 0, 1.1)
        put(x, tink(k, (0.8, 0.9, 0.75, 1.0)[k], 1.0), 0.004, 0.45)
        put(x, tink(k + 1, (1.2, 1.35, 1.12, 1.5)[k], 0.8), 0.01, 0.3)
        put(x, scatter(1.2, [shards(i, 1.5) for i in range(6)] + [tink(i, 1.7, 0.3) for i in range(5)], 14, 0.25, (0.8, 1.5), (0.1, 0.4), 0.06), 0, 0.5)
        put(x, thud(0.25, 150, 0.04), 0, 0.5)
        out.append(drive(unit(soft(x, 2600, 0.6)), 1.6))
    save('CrystalBreak', out, level=0.27, fade=0.35)


@sound('CrystalCharge')
def crystal_charge():
    out = []
    for k in range(2):
        length = 1.12
        x = blank(length + 0.3)
        time = t(length)
        base = web('fsd_256222', 4, 16, 1)
        for p, g in ((1.0, 1.0), (1.498, 0.6), (2.0, 0.4)):
            path = np.cumsum(np.interp(time, (0, length), (0.75 * p, 1.45 * p)) * (1 + 0.004 * np.sin(2 * np.pi * 9 * time)))
            put(x, np.interp(path, np.arange(len(base)), base) * (time / length) ** 1.4, 0, g * 0.5)
        at = 0.0
        i = 0
        while at < length - 0.05:
            put(x, tap(i + k, 1.0 + 0.8 * at / length), at, 0.2 + 0.6 * at / length)
            at += 0.13 * (1 - at / length) + 0.02
            i += 1
        put(x, rises(reverse(shards(4 + k, 0.8)), (0, 0), (1, 1)), length - 0.9, 0.35)
        out.append(x)
    save('CrystalCharge', out, level=0.22, fade=0.12)


@sound('FungusPuff')
def fungus_puff():
    out = []
    for k in range(3):
        x = blank(1.7)
        puff = high(tidy('fsd_29610', 0.04, 0.9, (1.2, 2.0), 0.9, pitch=(0.6, 0.7, 0.52)[k]), 60)
        put(x, shape(low(puff, 3200), ((0, 1), (0.3, 0.6), (1, 0)))[:n(1.5)], 0, 1.0)
        put(x, thud(0.35, (92, 104, 84)[k], 0.06), 0, 0.8)
        put(x, low(high(web('fsd_244977', 0.02, 0.4, 0.8), 60), 1800), 0, 0.7)
        put(x, rises(high(low(web('fsd_395396', (2.0, 4.0, 6.0)[k], (2.9, 4.7, 6.7)[k], 0.7), 7000), 1400)[:n(1.4)], (0, 0), (0.08, 1), (0.4, 0.45), (1, 0)), 0.03, 0.42)
        put(x, high(hit('fsd_360793', ticks[k * 2], 0.05, 0.6), 200), 0, 0.3)
        out.append(x)
    save('FungusPuff', out, level=0.24, fade=0.5)


@sound('FungusGrunt')
def fungus_grunt():
    out = []
    for k in range(5):
        a, b = belches[(1, 3, 4, 6, 9)[k]]
        x = blank(1.1)
        body = shape(low(high(web('fsd_334136', a, b, (0.55, 0.5, 0.48, 0.52, 0.46)[k], 0.25), 55), 1900), ((0, 0.3), (0.15, 1), (0.8, 0.8), (1, 0)))
        put(x, body, 0, 1.0)
        frog = tidy('nps_nri-PigFrogEvergladesNP', 0.68, 0.92, (0.2, 0.6), 0.9, pitch=(0.42, 0.36, 0.45, 0.38, 0.33)[k])
        put(x, high(frog, 90), 0.06, 0.65)
        put(x, high(low(web('fsd_233589', 10.6, 11.4, 0.8), 2200), 120)[:n(0.6)], 0.1, 0.25)
        for i in range(3): put(x, high(hit('fsd_360793', ticks[(i + k) % 6], 0.05, 0.5), 150), 0.05 + 0.14 * i, 0.25)
        out.append(room(drive(unit(x), 1.5), 0.4, 0.15, 1800)[:n(1.35)])
    save('FungusGrunt', out, level=0.23, fade=0.3)


@sound('FungusHeal')
def fungus_heal():
    out = []
    for k in range(2):
        length = 2.6
        x = blank(length)
        for i, p in enumerate((0.75, 1.0, 1.125, 1.5)): put(x, rises(glass(1.5, p * (1, 1.06)[k], 2 + i), (0, 0), (0.35, 1), (1, 0)), 0.28 * i, 0.42)
        put(x, rises(low(high(web('fsd_271331', 5 + 3 * k, 7.5 + 3 * k, 0.9), 200), 1800)[:n(2.4)], (0, 0), (0.4, 1), (1, 0)), 0, 0.3)
        put(x, whale(k + 1, 0.6, -0.4), 0.2, 0.3)
        put(x, sparkle(1.4, 9, (0.9, 1.7)), 0.4, 0.22)
        out.append(room(unit(x), 1.4, 0.25, 3600)[:n(3.2)])
    save('FungusHeal', out, level=0.18, fade=0.9)


hisses = ((6.0, 6.55), (8.0, 8.35), (10.05, 10.4), (12.0, 12.35), (2.05, 2.75), (4.0, 4.7))


@sound('SpiderHiss')
def spider_hiss():
    out = []
    for k in range(4):
        a, b = hisses[k]
        x = blank(1.1)
        put(x, shape(high(web('fsd_395396', a, b, (0.72, 0.62, 0.68, 0.6)[k], 0.2), 300), ((0, 0.4), (0.15, 1), (0.7, 0.7), (1, 0))), 0.05, 0.9)
        at = 0.0
        for i in range(12):
            put(x, tap(i + k, A.rng.uniform(1.1, 1.6)), at, A.rng.uniform(0.2, 0.7))
            at += A.rng.uniform(0.03, 0.075)
        rattle = high(web('fsd_197447', (15.75, 17.85, 19.4, 5.0)[k], (16.6, 18.4, 20.4, 6.0)[k], 0.55), 400)
        put(x, rises(rattle[:n(0.8)], (0, 0), (0.3, 1), (1, 0)), 0.05, 0.45)
        out.append(drive(unit(soft(x, 2800, 0.6)), 1.4))
    save('SpiderHiss', out, level=0.22, fade=0.25)


@sound('SpiderWeb')
def spider_web():
    out = []
    for k in range(3):
        x = blank(0.95)
        put(x, high(web('fsd_30654', (0.375, 0.815, 1.21)[k], (0.5, 0.93, 1.43)[k], (0.8, 0.75, 0.9)[k]), 150), 0, 0.7)
        put(x, rises(web('fsd_243752', (0.86, 1.42, 2.86)[k], (1.1, 1.65, 3.08)[k], 0.8, 0.4), (0, 0.2), (0.3, 1), (1, 0)), 0.02, 0.8)
        put(x, unit(take('Spit', k)), 0, 0.55)
        put(x, high(web('fsd_23633', (2.55, 3.8, 14.55)[k], (2.95, 4.15, 14.8)[k], 0.6), 300), 0.25, 0.35)
        out.append(x)
    save('SpiderWeb', out, level=0.24, fade=0.2)
