from AUDIO_sons_web import *
from AUDIO_sons_web_mortos import voice, body, retch, beastly, angry, gurgle, bite
from AUDIO_sons_web_toupeira import blocks, rubble, grit, steels

throat_ = 'fsd_182811'
splashes = 'fsd_223968'


def gargle(a, length, pitch=0.8, cutoff=2600):
    return low(high(web(throat_, a, a + length * pitch, pitch, 0, 0.08), 110), cutoff)


def drowned(x, a, wetness=0.8):
    g = gargle(a, len(x) / rate + 0.05, 0.85)[:len(x)]
    g = np.pad(g, (0, len(x) - len(g)))
    e = swell(x, 12)
    mod = 0.35 + 0.65 * swell(g, 30)
    return unit(low(x, 1500) + 0.25 * band(x, 1500, 3500)) * mod + unit(g) * e * wetness


def pour(a, length, pitch=0.85):
    return shape(high(web('fsd_162892', a, a + length * pitch, pitch, 0, 0.2), 90), ((0, 0.4), (0.1, 1), (1, 0.2)))


@sound('DrownedIdle')
def drowned_idle():
    out = []
    for k, (key, a, b, p, g) in enumerate((('fsd_196718', 0.2, 1.4, 0.9, 5.3), ('fsd_337092', 1.65, 2.7, 0.75, 2.7), ('fsd_196723', 0.4, 1.7, 0.88, 6.6), ('fsd_426229', 4.35, 5.4, 0.75, 9.5))):
        out.append(shape(drowned(voice(key, a, b, p, 0.1, 0.3, 80, 0.3), g, 0.9), ((0, 0.2), (0.15, 1), (0.8, 0.8), (1, 0)))[:n(1.6)])
    save('DrownedIdle', out, level=0.2, fade=0.2)


@sound('DrownedRise')
def drowned_rise():
    out = []
    for k in range(3):
        x = blank(1.9)
        put(x, unit(take('WaterExit', k)), 0, 0.8)
        put(x, unit(high(web(splashes, (0.05, 2.75, 7.0)[k], (1.6, 4.2, 8.6)[k], 0.8, 0, 0.5), 80)), 0.05, 0.8)
        put(x, pour((3.2, 6.4, 9.0)[k], 1.5), 0.35, 0.4)
        put(x, tight(even(high(web(retch, (1.0, 3.35, 10.35)[k], (2.1, 4.1, 11.2)[k], (0.9, 0.82, 0.86)[k], 0, 0.2), 170), 0.4), 0.3), 0.5, 0.95)
        put(x, gargle((5.3, 2.7, 6.8)[k], 0.7), 1.1, 0.35)
        out.append(drive(unit(x), 1.5))
    save('DrownedRise', out, level=0.32, fade=0.4)


@sound('DrownedAttack')
def drowned_attack():
    out = []
    for k, (key, a, b, p) in enumerate(((angry, 2.6, 3.05, 0.78), (beastly, 1.85, 2.25, 0.75), (angry, 5.75, 6.15, 0.75), (beastly, 13.2, 13.6, 0.8))):
        x = drowned(tight(voice(key, a, b, p, 0.2, 0.3), 0.25, 0.003), (5.4, 2.8, 7.0, 3.2)[k], 0.7)
        x = np.pad(x, (0, n(0.12)))
        put(x, high(hit(splashes, (2.88, 5.12, 7.2, 0.1)[k], 0.35, 1.1), 200), 0.05, 0.4)
        out.append(drive(unit(x), 1.7)[:n(0.78)])
    save('DrownedAttack', out, level=0.27, fade=0.15)


@sound('DrownedSpit')
def drowned_spit():
    out = []
    for k, (a, b) in enumerate(((5.7, 6.45), (12.75, 13.3), (17.6, 18.2))):
        x = blank(1.3)
        put(x, voice(retch, a, b, 0.85, -0.1, 0.4, 90, 0.05)[:n(0.62)], 0, 0.8)
        put(x, gargle((9.5, 5.3, 2.7)[k], 0.6), 0.02, 0.35)
        jet = blank(0.62)
        put(jet, shape(high(web(splashes, (2.88, 5.12, 7.2)[k], (3.5, 5.7, 7.8)[k], 0.8), 110), ((0, 1), (1, 0))), 0, 1.0)
        put(jet, pour((4.4, 7.8, 10.6)[k], 0.6, 0.9), 0, 0.6)
        put(jet, unit(take('SplashBig', k))[:n(0.6)], 0.02, 0.4)
        put(x, unit(jet), 0.63, 1.0)
        out.append(drive(unit(x), 1.5))
    save('DrownedSpit', out, level=0.27, fade=0.2)


@sound('DrownedDeath')
def drowned_death():
    out = []
    for k, (key, a, b, p) in enumerate((('fsd_80438', 3.65, 4.4, 0.62), (beastly, 7.7, 8.9, 0.85), ('fsd_196721', 1.6, 3.2, 0.85))):
        v = drowned(voice(key, a, b, p, 0.6, 0.25, 70, 0.3), (5.3, 2.7, 6.4)[k], 0.9)
        x = blank(2.7)
        put(x, shape(v, ((0, 0.8), (0.1, 1), (0.6, 0.6), (1, 0))), 0, 1.0)
        put(x, unit(take('SplashBig', k)), 0.85, 0.7)
        put(x, unit(high(web(splashes, (0.05, 2.75, 7.0)[k], (1.8, 4.4, 8.8)[k], 0.7, 0, 0.6), 80)), 0.85, 0.7)
        put(x, body(k, 0.9), 0.9, 0.35)
        put(x, shape(low(web('fsd_271331', 3.0 + 4 * k, 4.6 + 4 * k, 0.7), 1500), ((0, 0.8), (1, 0))), 1.1, 0.35)
        out.append(x)
    save('DrownedDeath', out, level=0.27, fade=0.4)


@sound('LureHum')
def lure_hum():
    out = []
    for a, b, p in ((0.15, 4.9, 0.95), (5.2, 9.3, 0.9), (14.1, 18.3, 0.92)):
        x = tidy('fsd_183565', a, b, (19.0, 20.0), 0.95, pitch=p, fade=0.5)
        x = high(low(x, 1700), 150)
        out.append(shape(room(x, 2.0, 0.22, 1700), ((0, 0.5), (0.05, 1), (0.75, 0.9), (1, 0)))[:n(5.2)])
    save('LureHum', out, level=0.13, fade=0.8)


@sound('LureOut')
def lure_out():
    out = []
    for k in range(2):
        x = blank(1.25)
        put(x, high(hit('fsd_92643', (4.05, 6.35)[k], 0.5, (0.85, 0.75)[k]), 150), 0, 1.0)
        put(x, hit('fsd_172364', 6.45, 0.2, 0.8), 0, 0.5)
        hum = low(ramped(web('Aggressive_electric_buzzing', 0.5, 6.0), ((0, 1.6), (0.4, 0.8), (1, 0.15)), 1.1), 900)
        put(x, shape(unit(hum), ((0, 1), (0.4, 0.5), (1, 0))), 0.02, 0.55)
        out.append(x)
    save('LureOut', out, level=0.25, fade=0.3)


@sound('LureScream')
def lure_scream():
    out = []
    for k, (a, b) in enumerate(((10.85, 12.5), (4.0, 5.85), (26.0, 27.6))):
        x = tight(high(even(web('fsd_384213', a, b, 0.86, 0.25, 0.2), 0.5), 250), 0.25, 0.004)
        y = tight(high(web('fsd_384213', a, b, 0.6, 0.3, 0.2), 150), 0.25, 0.004)
        z = tight(high(web('fsd_45199', (0.38, 3.1, 0.38)[k], (1.2, 5.0, 1.2)[k], 0.7, 0.2), 200), 0.25, 0.004)
        g = gargle((5.3, 2.7, 6.4)[k], 1.4, 0.9)
        s = stack((x, 0, 1.0), (unit(y), 0, 0.5), (unit(z), 0, 0.45), (g, 0.05, 0.3))
        out.append(shape(drive(unit(s), 2.4), ((0, 1), (0.6, 0.9), (1, 0)))[:n(2.4)])
    save('LureScream', out, level=0.33, fade=0.35)


@sound('LureDeath')
def lure_death():
    out = []
    for k, (a, b) in enumerate(((10.85, 12.3), (4.75, 5.85))):
        x = blank(3.6)
        cry = high(web('fsd_384213', a, b, 0.72, 1.1, 0.2), 130)
        put(x, shape(drive(unit(cry), 2.0), ((0, 0.9), (0.1, 1), (0.5, 0.6), (1, 0))), 0, 1.0)
        put(x, gargle((5.2, 2.7)[k], 1.4, 0.7), 0.7, 0.5)
        for at in (0.5, 0.75, 1.3): put(x, high(hit('fsd_257642', (0.35, 2.08)[k], 0.08, 1.0), 400), at, 0.25)
        put(x, high(hit('fsd_126465', bulb, 0.8, 0.9), 200), 1.75, 0.5)
        put(x, body(k, 0.8), 1.7, 0.9)
        put(x, unit(take('SplashBig', k)), 1.72, 0.35)
        out.append(x)
    save('LureDeath', out, level=0.3, fade=0.6)


bulb = 1.0


@sound('AnchorSwing')
def anchor_swing():
    out = []
    for k in range(3):
        x = blank(0.8)
        air = speed(take('Whoosh', 0), (0.5, 0.45, 0.56)[k])
        put(x, unit(low(air, 1600))[:n(0.6)], 0.12, 0.6)
        put(x, shape(unit(low(web('fsd_33943', 4.0 + k, 4.7 + k, 0.8), 700)), ((0, 0), (0.45, 1), (1, 0))), 0, 1.0)
        put(x, shape(links(0.7, k, 0.75), ((0, 0.3), (0.5, 1), (1, 0.2))), 0.05, 0.28)
        out.append(x)
    save('AnchorSwing', out, level=0.27, fade=0.15)


chains = (2.48, 3.25, 4.6, 7.3, 10.15, 1.72)


def links(length, k=0, pitch=0.8):
    x = blank(length + 0.05)
    a = chains[k % len(chains)]
    y = high(web('fsd_263619', a, a + length * pitch, pitch, 0, 0.05), 200)
    put(x, y, 0, 1.0)
    return unit(x[:n(length)])


@sound('ChainRattle')
def chain_rattle():
    out = []
    for k in range(3):
        x = blank(0.88)
        put(x, links(0.85, k, 0.62), 0, 1.0)
        put(x, links(0.8, k + 2, 0.75), 0.03, 0.6)
        put(x, shape(high(web('WWS_Bucketchain', 20 + 7 * k, 20.9 + 7 * k, 1.0), 120), ((0, 0.5), (0.3, 1), (1, 0.3))), 0, 0.35)
        out.append(shape(drive(unit(x), 1.6), ((0, 0.6), (0.2, 1), (0.8, 0.8), (1, 0))))
    save('ChainRattle', out, level=0.22, fade=0.12)


@sound('AnchorSlam')
def anchor_slam():
    out = []
    for k in range(2):
        x = blank(2.2)
        put(x, hit('fsd_93959', blocks[k * 4 + 2], 0.8, 0.42), 0, 1.0)
        put(x, hit('fsd_274846', (1.38, 5.45)[k], 1.0, (0.42, 0.38)[k]), 0, 0.8)
        put(x, hit('fsd_400832', 0.9, 2.0, (0.75, 0.68)[k]), 0, 0.8)
        put(x, thud(0.8, 44, 0.17), 0, 0.9)
        x += scatter(2.2, rubble(), 9, 0.25, (0.7, 1.3), (0.12, 0.4), 0.05)
        put(x, links(0.7, k, 0.65), 0.12, 0.3)
        out.append(drive(unit(x), 1.8))
    save('AnchorSlam', out, level=0.37, fade=0.6)


@sound('DiverStep')
def diver_step():
    out = []
    for k in range(4):
        x = blank(0.85)
        put(x, low(hit('fsd_93959', blocks[k], 0.5, 0.5), 1200), 0, 1.0)
        put(x, hit('fsd_400832', 0.9, 0.7, (1.15, 1.05, 1.25, 1.1)[k]), 0, 0.45)
        put(x, low(hit('fsd_340493', steels[k + 2], 0.4, 0.5), 2400), 0, 0.3)
        put(x, links(0.35, k, 0.9), 0.07, 0.14)
        put(x, high(hit(splashes, (2.88, 5.12, 7.2, 0.1)[k], 0.25, 1.2), 300), 0.02, 0.12)
        out.append(x)
    save('DiverStep', out, level=0.27, fade=0.2)


@sound('DiverBreath')
def diver_breath():
    out = []
    for k in range(3):
        x = blank(2.75)
        p = (0.82, 0.76, 0.88)[k]
        put(x, shape(web('fsd_256519', (3.3, 6.9, 10.15)[k], (4.4, 8.0, 11.25)[k], p), ((0, 0), (0.3, 1), (0.8, 0.8), (1, 0))), 0, 0.8)
        put(x, hit('fsd_249159', 5.15, 0.06, 0.7), 1.2, 0.14)
        out_ = web('fsd_256519', (4.65, 8.25, 11.45)[k], (5.55, 9.15, 12.35)[k], p * 0.85)
        put(x, shape(low(out_, 1500), ((0, 0), (0.15, 1), (1, 0))), 1.3, 0.9)
        put(x, shape(low(web('fsd_271331', 2.0 + 4 * k, 3.1 + 4 * k, 0.8), 2200), ((0, 0.3), (0.2, 1), (1, 0))), 1.35, 0.5)
        x = x + 1.1 * band(x, 260, 620) + 0.4 * band(x, 900, 1150)
        out.append(room(low(x, 3200), 0.3, 0.2, 1500)[:n(2.75)])
    save('DiverBreath', out, level=0.19, fade=0.3)


@sound('DiverRoar')
def diver_roar():
    out = []
    for k in range(2):
        v = voice('fsd_35142', (3.3, 10.75)[k], (5.4, 12.9)[k], 0.8, 0.2, 0.4, 60, 0.4)
        h = voice(beastly, (7.7, 5.95)[k], (8.95, 6.75)[k], 0.55, 0.2, 0.4, 60, 0.3)
        x = drowned(stack((v, 0, 1.0), (h, 0, 0.8)), (5.3, 2.7)[k], 0.45)
        x = low(x + 1.0 * band(x, 230, 520), 1900)
        put(x, shape(low(web('fsd_271331', 5 + 6 * k, 7.0 + 6 * k, 0.8), 1500), ((0, 0.4), (0.3, 1), (1, 0))), 0.2, 0.3)
        out.append(shape(drive(room(x, 0.5, 0.25, 1300), 1.8)[:n(3.0)], ((0, 0.8), (0.05, 1), (0.6, 0.9), (1, 0))))
    save('DiverRoar', out, level=0.33, fade=0.6)


@sound('PortholeCrack')
def porthole_crack():
    out = []
    for k in range(3):
        x = blank(0.65)
        put(x, high(hit('fsd_257642', (0.35, 4.78, 6.48)[k], 0.05, 0.62), 200), 0, 0.7)
        put(x, hit('fsd_28658', (2.62, 11.62, 0.62)[k], 0.25, 0.75), 0, 0.9)
        put(x, low(hit('fsd_340493', steels[k], 0.4, 0.8), 2600), 0, 0.4)
        chips = pieces('fsd_28658', (0.62, 2.62, 11.62, 12.5), 0.06, 1.2, 600)
        for i in range(4): put(x, chips[(i + k) % 4], 0.07 + 0.07 * i + A.rng.uniform(0, 0.03), 0.3)
        out.append(x)
    save('PortholeCrack', out, level=0.25, fade=0.15)


@sound('PortholeBreak')
def porthole_break():
    out = []
    for k in range(2):
        x = blank(2.9)
        put(x, hit('fsd_344272', 0.55, 1.6, (0.62, 0.55)[k]), 0, 1.0)
        put(x, high(hit('fsd_320128', (7.3, 11.7)[k], 1.4, 0.75), 200), 0.02, 0.6)
        put(x, hit('fsd_400832', 0.9, 1.0, 1.1), 0, 0.4)
        put(x, unit(take('SplashBig', k)), 0.1, 0.7)
        put(x, shape(high(web('Waterintakepumpingstation', 20 + 8 * k, 22.6 + 8 * k, 1.0), 180), ((0, 0.3), (0.05, 1), (0.5, 0.55), (1, 0))), 0.08, 0.55)
        put(x, shape(pour((3.2, 7.0)[k], 2.4, 0.8), ((0, 0.8), (0.4, 1), (1, 0))), 0.25, 0.7)
        put(x, unit(high(web(splashes, 0.05, 1.8, 0.75, 0, 0.6), 80)), 0.15, 0.6)
        out.append(shape(drive(unit(x), 1.5), ((0, 1), (0.7, 0.7), (1, 0))))
    save('PortholeBreak', out, level=0.35, fade=0.6)


@sound('DrillSpin')
def drill_spin():
    out = []
    for k in range(2):
        length = 1.2
        motor = power(ramped(web('fsd_128607', 14.2, 20.0), ((0, 0.15), (0.6, 0.6), (1, 0.8)), length))
        gear = power(ramped(web('fsd_104817', 3.0, 18.0), ((0, 0.12), (0.7, 0.4), (1, 0.5)), length))
        x = motor * 0.9 + gear * 0.5
        put(x, hit('fsd_340493', steels[k + 1], 0.3, 0.6), 0, 3.0)
        out.append(shape(drive(unit(x), 1.7) * (0.95 + 0.05 * k), ((0, 0.25), (0.3, 0.6), (0.85, 1), (1, 0.4))))
    save('DrillSpin', out, level=0.27, fade=0.12)


@sound('DrillGrind')
def drill_grind():
    size = 4.4
    motor = power(fill(web('fsd_128607', 14.4, 20.0, 0.62), size))
    rock = power(fill(web('fsd_317361', 9.0, 12.8, 0.7), size))
    big = power(fill(web('Tamrock', 3, 14, 0.8), size))
    chew = power(high(fill(web('fsd_164747', 17.0, 25.0, 0.9), size), 150))
    x = motor * 0.7 + rock * 0.6 + big * 0.6 + chew * 0.6
    save('DrillGrind', seamless(drive(unit(x), 1.6), 0.6), loop=True, level=0.24)


@sound('DrillBurst')
def drill_burst():
    out = []
    for k in range(2):
        x = blank(1.85)
        put(x, unit(tight(web('fsd_108641', 0.08, 1.0, (1.0, 0.9)[k], 0, 0.6), 0.3, 0.001)), 0, 0.6)
        put(x, hit('fsd_93959', blocks[k + 1], 0.7, 0.5), 0, 1.0)
        put(x, unit(web('fsd_321143', 0, 1.2, 0.7)), 0, 0.5)
        put(x, thud(0.6, 50, 0.13), 0, 0.8)
        put(x, shape(web('fsd_317361', 4.6 + k, 5.4 + k, 0.85), ((0, 1), (0.6, 0.6), (1, 0))), 0.02, 0.4)
        x += scatter(1.85, rubble(), 26, 0.4, (0.7, 1.3), (0.15, 0.55), 0.06, 0.6)
        x += scatter(1.85, grit(), 28, 0.55, (0.8, 1.5), (0.08, 0.28), 0.12)
        out.append(shape(drive(unit(x), 1.9), ((0, 1), (0.5, 0.6), (1, 0))))
    save('DrillBurst', out, level=0.36, fade=0.4)


@sound('CrabVoice')
def crab_voice():
    from AUDIO_sons_web_deserto import shell, ticks, wet
    out = []
    for k in range(4):
        x = blank(0.95)
        at = 0.0
        for i in range(8 + k):
            put(x, shell(i * 3 + k, (0.62, 0.7, 0.55, 0.66)[k]), at, A.rng.uniform(0.4, 1.0))
            at += A.rng.uniform(0.03, 0.12)
            if at > 0.85: break
        put(x, shape(high(web('fsd_395397', (3.95, 5.95, 0.1, 2.0)[k], (4.7, 6.55, 0.9, 2.8)[k], 0.75), 500), ((0, 0), (0.3, 1), (1, 0))), 0.1, 0.35)
        put(x, ticks(14, 0.05, 0.05, 0.8, 0.8), 0.03, 0.4)
        put(x, wet(6.0 + k, 0.5, 0.7), 0.25, 0.25)
        out.append(x)
    save('CrabVoice', out, level=0.22, fade=0.12)


@sound('CrabDeath')
def crab_death():
    from AUDIO_sons_web_deserto import shell, splat, wet
    x = blank(3.5)
    for i in range(7): put(x, shell(i * 2, 0.5), 0.03 * i, 0.7)
    put(x, splat(1, 0.6, 0.55), 0.05, 0.6)
    motor = ramped(web('fsd_128607', 14.4, 20.0), ((0, 0.75), (0.4, 0.45), (1, 0.05)), 2.1)
    put(x, shape(unit(motor), ((0, 1), (0.6, 0.6), (1, 0))), 0.02, 0.5)
    put(x, hit('fsd_400832', 0.9, 2.2, 0.6), 0.6, 1.0)
    put(x, hit('fsd_93959', blocks[4], 0.8, 0.45), 0.6, 0.8)
    put(x, hit('fsd_340493', steels[3], 0.45, 0.5), 0.62, 0.5)
    put(x, hit('fsd_340493', steels[5], 0.45, 0.6), 0.95, 0.35)
    put(x, thud(0.7, 46, 0.16), 0.6, 0.8)
    put(x, shape(web('fsd_155516', 4.2, 6.2, 0.8), ((0, 0.6), (1, 0))), 0.9, 0.14)
    put(x, wet(9.5, 1.4, 0.6), 1.0, 0.4)
    save('CrabDeath', drive(unit(x), 1.6), level=0.33, fade=0.7)
