from AUDIO_sons_web import *
from AUDIO_sons_web_toupeira import rubble, grit, blocks
from AUDIO_sons_web_deserto import splat

swings = (('fsd_243752', 0.16, 0.42), ('fsd_243752', 0.86, 1.09), ('fsd_243752', 1.42, 1.64), ('fsd_243752', 2.86, 3.08), ('fsd_112155', 1.1, 1.45), ('fsd_112155', 2.34, 2.55), ('fsd_112155', 2.66, 2.9))
clashes = ('fsd_326841', 'fsd_326851', 'fsd_326782', 'fsd_326795', 'fsd_326800', 'fsd_326838')


def swoop(k, length, pitch, lead=0.4, floor=250):
    key, a, b = swings[k % len(swings)]
    x = high(web(key, a, b, pitch, 0, 0.04), floor)
    e = np.convolve(x ** 2, np.ones(n(0.01)) / n(0.01), 'same')
    shift = n(length * lead) - int(np.argmax(e))
    out = np.zeros(n(length))
    y = x if shift >= 0 else x[-shift:]
    put(out, y, max(0, shift) / rate)
    return shape(unit(out), ((0, 0), (0.15, 1), (0.75, 0.9), (1, 0)))


def clash(k, length=0.6, pitch=1.0):
    return unit(tight(web(clashes[k % len(clashes)], 0, length * pitch + 0.02, pitch, 0, 0.1), 0.3, 0.001))


@sound('SwordSwing')
def sword_swing():
    out = []
    for k, (i, p) in enumerate(((1, 1.25), (2, 1.3), (5, 1.3), (3, 1.35))):
        x = swoop(i, 0.27, p)
        edge = high(web('Sword_Swipe_Gravity_Sound', 0.02, 0.17, (1.1, 1.2, 1.0, 1.15)[k]), 900)
        put(x, edge, 0.045, 0.4)
        out.append(x)
    save('SwordSwing', out, level=0.2, fade=0.05)


@sound('SwordHeavy')
def sword_heavy():
    out = []
    for k, (i, p) in enumerate(((4, 0.78), (0, 0.62), (6, 0.68))):
        x = swoop(i, 0.44, p, 0.42, 110)
        x += 0.5 * swoop(i + 1, 0.44, p * 0.85, 0.42, 90)
        put(x, high(web('Sword_Swipe_Gravity_Sound', 0.02, 0.17, 0.75), 600), 0.09, 0.28)
        out.append(x)
    save('SwordHeavy', out, level=0.207, fade=0.08)


@sound('SwordReady')
def sword_ready():
    out = []
    for k in range(2):
        x = blank(0.55)
        put(x, shape(high(web('fsd_387957', 0.62, 0.92, (1.15, 1.25)[k]), 900), ((0, 0.4), (0.8, 1), (1, 0))), 0, 0.5)
        put(x, high(web('fsd_387957', 0.86, 1.6, (1.0, 1.1)[k], 0, 0.3), 1200)[:n(0.5)], 0.0, 0.8)
        out.append(x)
    save('SwordReady', out, level=0.16, fade=0.25)


@sound('SwordHit')
def sword_hit():
    out = []
    for k in range(4):
        x = blank(0.34)
        put(x, unit(take('ImpactFlesh', k)), 0, 0.9)
        put(x, splat(k, 0.22, 1.1), 0, 0.55)
        put(x, tight(high(web('Sword_Swipe_Gravity_Sound', 0.04, 0.16, (1.2, 1.1, 1.3, 1.0)[k]), 1500), 0.4), 0, 0.5)
        put(x, high(clash(k, 0.25, 1.1), 1800), 0, 0.14)
        out.append(drive(unit(x), 1.6))
    save('SwordHit', out, level=0.28, fade=0.1)


@sound('GuardBlock')
def guard_block():
    out = []
    for k in range(3):
        x = blank(0.62)
        put(x, clash(k + 2, 0.55, (0.72, 0.8, 0.66)[k]), 0, 1.0)
        put(x, hit('fsd_340493', (1.38, 2.57, 3.68)[k], 0.2, 0.9), 0, 0.5)
        put(x, thud(0.12, 200, 0.025), 0, 0.35)
        out.append(drive(unit(x), 1.4))
    save('GuardBlock', out, level=0.27, fade=0.2)


@sound('ParryClang')
def parry_clang():
    out = []
    for k in range(2):
        x = blank(1.9)
        put(x, clash((0, 4)[k], 1.1, (0.95, 1.05)[k]), 0, 1.0)
        put(x, unit(tight(web(('Sword_1_Gravity_Sound', 'Sword_Clash_2_Gravity_Sound')[k], 0.03, 0.78, 0.95, 0, 0.3), 0.3, 0.001)), 0, 0.7)
        put(x, high(hit('fsd_274846', (1.38, 4.13)[k], 1.0, 1.3), 900), 0.003, 0.4)
        put(x, shape(high(web('fsd_267547', 1.0, 2.8, 1.1, 0, 0.8), 1500), ((0, 0), (0.05, 1), (1, 0))), 0.01, 0.35)
        put(x, thud(0.14, 230, 0.03), 0, 0.4)
        out.append(room(x, 0.9, 0.16, 7000)[:n(2.2)])
    save('ParryClang', out, level=0.29, fade=0.6)


@sound('HammerBlow')
def hammer_blow():
    out = []
    for k in range(3):
        x = blank(0.55)
        put(x, low(hit('fsd_93959', blocks[k * 2], 0.45, 0.6), 1600), 0, 1.0)
        put(x, unit(take('ImpactFlesh', k)), 0, 0.7)
        put(x, hit('fsd_340493', (2.0, 3.13, 5.82)[k], 0.35, 0.6), 0, 0.3)
        put(x, thud(0.35, (92, 86, 98)[k], 0.05), 0, 0.6)
        out.append(drive(unit(high(x, 55)), 6.0))
    save('HammerBlow', out, level=0.31, fade=0.15)


@sound('SlamGround')
def slam_ground():
    out = []
    for k in range(2):
        x = blank(2.0)
        put(x, hit('fsd_93959', blocks[k * 3 + 1], 0.8, 0.42), 0, 1.0)
        put(x, unit(tight(web('fsd_108641', 0.08, 0.9, (0.9, 0.8)[k], 0, 0.5), 0.3, 0.001)), 0, 0.4)
        put(x, thud(0.8, (62, 57)[k], 0.14), 0, 0.6)
        x += scatter(2.0, rubble(), 18, 0.35, (0.7, 1.3), (0.12, 0.4), 0.06, 0.6)
        x += scatter(2.0, grit(), 30, 0.55, (0.8, 1.6), (0.08, 0.26), 0.1)
        out.append(shape(drive(unit(high(x, 50)), 5.5), ((0, 1), (0.5, 0.55), (1, 0))))
    save('SlamGround', out, level=0.32, fade=0.5)
