from AUDIO_sons_web import *
from AUDIO_sons_web_toupeira import blocks, rubble, grit
from AUDIO_sons_web_colosso import fall

spider = 'fsd_197447'
gecko = 'fsd_351301'
cat = 'fsd_332975'
piglet = 'fsd_344972'
gore = 'fsd_233589'
nuts = (0.22, 0.6, 0.83, 1.12, 3.24, 3.93, 4.28, 9.55, 9.76, 11.78, 12.0)
splats = (0.02, 1.7, 3.78, 6.2)


def wet(a, length, pitch=1.0, floor=90):
    return shape(high(web(gore, a, a + length, pitch, 0, 0.05), floor), ((0, 0.5), (0.1, 1), (0.8, 0.8), (1, 0)))


def splat(k, length=0.35, pitch=1.0):
    return hit('fsd_204026', splats[k % 4], length, pitch)


def shell(k, pitch=1.0):
    return hit('fsd_379010', nuts[k % len(nuts)], 0.08, pitch)


def ticks(count, first, last, length, pitch=1.2):
    x = blank(length)
    at = 0.0
    for i in range(count):
        if at > length - 0.08: break
        put(x, hit('fsd_201228', (0.98, 1.17, 1.55, 3.4, 3.62, 3.82, 5.35, 6.05, 7.25)[(i * 4) % 9], 0.05, pitch * A.rng.uniform(0.92, 1.1)), at, A.rng.uniform(0.5, 1))
        at += (first + (last - first) * i / max(1, count - 1)) * A.rng.uniform(0.85, 1.15)
    return high(x, 500)


@sound('ParasiteIdle')
def parasite_idle():
    out = []
    for k in range(4):
        x = ticks(9 + 2 * k, 0.075, 0.04, 0.75, 1.35)
        chirr = high(web(gecko, (1.52, 4.15, 6.78, 1.52)[k], (1.8, 4.45, 7.05, 1.75)[k], (1.5, 1.7, 1.35, 1.9)[k], 0, 0.08), 400)
        put(x, shape(unit(chirr), ((0, 0), (0.2, 1), (1, 0))), 0.22 + 0.05 * k, 0.55)
        put(x, wet(2.2 + k * 0.6, 0.25, 1.3), 0.1, 0.25)
        out.append(x[:n((0.62, 0.7, 0.78, 0.66)[k])])
    save('ParasiteIdle', out, level=0.15, fade=0.12)


@sound('ParasiteCall')
def parasite_call():
    out = []
    for k, (a, b, p) in enumerate(((8.6, 9.7, 1.25), (5.05, 6.0, 1.15), (15.7, 16.6, 1.3))):
        x = blank(0.68)
        put(x, shape(high(web(spider, a, b, p, -0.5, 0.05), 350)[:n(0.62)], ((0, 0.35), (0.5, 0.7), (0.9, 1), (1, 0))), 0, 1.0)
        put(x, shape(high(web(cat, (2.95, 8.55, 13.5)[k], (3.35, 9.0, 13.9)[k], 0.95, -0.4), 600)[:n(0.6)], ((0, 0.3), (0.8, 1), (1, 0))), 0.02, 0.6)
        put(x, ticks(12, 0.05, 0.022, 0.5, 1.4), 0, 0.35)
        out.append(drive(unit(x), 1.5))
    save('ParasiteCall', out, level=0.24, fade=0.06)


@sound('ParasiteLeap')
def parasite_leap():
    out = []
    for k, (a, b, p) in enumerate(((0.45, 0.78, 0.9), (17.8, 18.25, 0.95), (1.72, 2.05, 0.92))):
        x = blank(0.56)
        put(x, tight(high(web(spider, a, b, p, 0.3), 300), 0.25), 0, 1.0)
        put(x, tight(high(web(piglet, (5.62, 6.2, 3.1)[k], (5.95, 6.55, 3.45)[k], 1.7, -0.3), 500), 0.25), 0, 0.5)
        put(x, unit(take('Whoosh', 0))[:n(0.4)], 0.02, 0.35)
        out.append(drive(unit(x), 1.6))
    save('ParasiteLeap', out, level=0.27, fade=0.1)


@sound('ParasiteLatch')
def parasite_latch():
    out = []
    for k in range(3):
        x = blank(0.65)
        put(x, splat(k, 0.35, 0.8), 0, 1.0)
        put(x, unit(take('ImpactFlesh', k)), 0.0, 0.6)
        for i in range(5): put(x, shell(k + i * 2, 1.2), 0.03 + 0.024 * i, 0.4)
        put(x, high(web(spider, (3.42, 13.85, 11.95)[k], (3.7, 14.15, 12.2)[k], 1.2, -0.2), 350), 0.12, 0.5)
        put(x, wet((8.0, 9.0, 10.2)[k], 0.3, 0.9), 0.3, 0.45)
        out.append(x)
    save('ParasiteLatch', out, level=0.28, fade=0.12)


@sound('ParasiteDrain')
def parasite_drain():
    out = []
    for k in range(4):
        x = blank(0.48)
        put(x, shape(wet((10.4, 11.0, 11.5, 9.6)[k], 0.24, 1.25, 200), ((0, 0), (0.85, 1), (1, 0.2))), 0, 0.5)
        put(x, high(hit('fsd_418853', gulp_at[k], 0.24, (1.15, 1.25, 1.05, 1.2)[k], 0.2), 90), 0.17, 1.0)
        out.append(low(x, 5000))
    save('ParasiteDrain', out, level=0.21, fade=0.1)


@sound('ParasiteTear')
def parasite_tear():
    out = []
    for k in range(3):
        x = blank(0.78)
        put(x, shape(high(web('fsd_174627', tears[k], tears[k] + 0.26, 0.75), 120), ((0, 0.6), (0.3, 1), (1, 0.2))), 0, 0.7)
        put(x, wet((11.3, 10.7, 12.0)[k], 0.32, 0.8), 0.02, 0.8)
        put(x, splat(k + 1, 0.3, 0.85), 0.2, 0.7)
        put(x, high(web(piglet, (3.25, 4.75, 6.3)[k], (3.7, 5.2, 6.75)[k], 1.75, 0.35), 500), 0.22, 0.7)
        out.append(drive(unit(x), 1.4))
    save('ParasiteTear', out, level=0.28, fade=0.12)


@sound('ParasiteHurt')
def parasite_hurt():
    out = []
    for k, (a, p) in enumerate(((1.15, 1.2), (3.8, 1.4), (6.42, 1.05))):
        x = blank(0.32)
        put(x, high(hit(gecko, a, 0.16, p), 350), 0, 1.0)
        put(x, tight(high(web(spider, (2.2, 1.75, 0.48)[k], (2.45, 1.98, 0.7)[k], 1.25, 0.3), 350), 0.25), 0, 0.6)
        out.append(x)
    save('ParasiteHurt', out, level=0.21, fade=0.08)


@sound('ParasiteDeath')
def parasite_death():
    out = []
    for k, (a, b) in enumerate(((19.45, 20.6), (5.05, 6.1), (15.75, 16.7))):
        x = blank(1.2)
        put(x, shape(tight(high(web(spider, a, b, 1.15, 0.9), 220), 0.2)[:n(0.95)], ((0, 0.9), (0.1, 1), (0.6, 0.5), (1, 0))), 0, 1.0)
        put(x, shape(high(web(piglet, (3.2, 5.0, 6.25)[k], (3.9, 5.55, 6.9)[k], 1.5, 0.9), 350), ((0, 0.8), (0.1, 1), (1, 0))), 0, 0.5)
        put(x, splat(k + 2, 0.4, 0.75), 0.52, 0.6)
        put(x, wet((9.2, 10.1, 8.4)[k], 0.45, 0.75), 0.6, 0.45)
        put(x, ticks(6, 0.06, 0.14, 0.6, 1.0), 0.45, 0.25)
        out.append(x)
    save('ParasiteDeath', out, level=0.26, fade=0.25)


@sound('BulwarkStep')
def bulwark_step():
    out = []
    for k in range(3):
        x = blank(0.52)
        put(x, low(hit('fsd_93959', blocks[k + 3], 0.4, 0.45), 900), 0, 1.0)
        put(x, thud(0.35, (58, 52, 62)[k], 0.08), 0, 0.8)
        for i in range(3): put(x, shell(k * 3 + i, 0.5), 0.05 + 0.055 * i, 0.3)
        out.append(x)
    save('BulwarkStep', out, level=0.27, fade=0.12)


@sound('BulwarkClang')
def bulwark_clang():
    out = []
    for k in range(4):
        x = blank(0.36)
        put(x, hit('fsd_369981', (0.45, 4.55, 9.5, 24.5)[k], 0.25, (0.85, 1.0, 0.75, 0.92)[k]), 0, 1.0)
        put(x, shell(k * 2, 0.62), 0, 0.8)
        put(x, high(hit('fsd_93959', blocks[k + 1], 0.2, 1.2), 200), 0, 0.6)
        out.append(drive(unit(high(x, 170)), 1.5))
    save('BulwarkClang', out, level=0.24, fade=0.12)


@sound('BulwarkSlam')
def bulwark_slam():
    out = []
    shards = rubble() + [shell(i, 0.5) for i in range(8)]
    for k in range(2):
        x = blank(1.65)
        put(x, fall(k * 4 + 2), 0, 1.1)
        put(x, unit(web('fsd_321143', 0, 1.0, 0.6)), 0, 0.4)
        for i in range(4): put(x, shell(i + k * 4, 0.45), 0.006 * i, 0.6)
        x += scatter(1.65, shards, 26, 0.32, (0.7, 1.3), (0.15, 0.5), 0.06, 0.5)
        x += scatter(1.65, grit(), 24, 0.45, (0.8, 1.5), (0.08, 0.25), 0.1)
        out.append(shape(drive(unit(x), 2.0), ((0, 1), (0.5, 0.6), (1, 0))))
    save('BulwarkSlam', out, level=0.38, fade=0.4)


@sound('BulwarkSac')
def bulwark_sac():
    out = []
    for k in range(2):
        x = blank(1.1)
        put(x, thud(0.35, 110, 0.05), 0, 0.7)
        put(x, splat(k * 2, 0.7, 0.55), 0, 1.0)
        put(x, unit(take('KillGoo', k)), 0.0, 0.5)
        put(x, unit(high(web('fsd_223968', (2.88, 5.12)[k], (3.7, 5.9)[k], 0.7, 0, 0.3), 90)), 0.02, 0.6)
        put(x, wet((11.2, 11.9)[k], 0.6, 0.6), 0.18, 0.7)
        out.append(drive(unit(x), 1.6))
    save('BulwarkSac', out, level=0.33, fade=0.25)


gulp_at = (0.14, 1.15, 1.96, 2.97)
tears = (7.1, 14.18, 19.6)
