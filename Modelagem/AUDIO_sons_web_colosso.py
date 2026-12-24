from AUDIO_sons_web import *
from AUDIO_sons_web_tundra import chest, grizzly, bison
from AUDIO_sons_web_toupeira import blocks, rubble, grit

lion = 'fsd_223978'
king = 'fsd_97380'
elephant = 'fsd_35142'
tiger = 'fsd_149190'
pride = 'fsd_69571'


def growl(key, a, b, pitch, bend=0.0, floor=45, hold=0.35):
    x = even(high(web(key, a, b, pitch, bend, 0.05), floor), hold)
    k = min(n(0.25), len(x) // 3)
    x[-k:] *= np.linspace(1, 0, k)
    return x


def fall(k, heavy=1.0):
    x = blank(1.4)
    put(x, hit('fsd_93959', blocks[k], 0.6, 0.4), 0, 0.8 * heavy)
    put(x, thud(0.9, 44, 0.18), 0, 1.0 * heavy)
    put(x, low(hit('fsd_321143', 0.0, 0.7, 0.42), 1200), 0.01, 0.4)
    return x


@sound('MutantRoar')
def mutant_roar():
    out = []
    for k, (a, b, p, c, d, q, bend) in enumerate(((3.25, 5.9, 0.88, 3.75, 5.35, 0.62, 0.1), (3.9, 7.0, 0.95, 7.1, 8.7, 0.6, 0.25), (10.7, 13.2, 0.8, 10.55, 12.2, 0.6, 0.1), (3.6, 6.2, 0.75, 13.75, 15.0, 0.55, 0.2))):
        x = blank(3.5)
        put(x, growl(elephant, a, b, p, bend), 0.03, 0.9)
        put(x, growl(lion, c, d, q, bend), 0.0, 1.0)
        put(x, high(web(tiger, 5.95, 6.5, 0.6, 0, 0.2), 90), 0.0, 0.5)
        x = chest(tight(x, 0.15), 0.6)
        out.append(shape(drive(unit(x), 2.0)[:n(3.3)], ((0, 0.7), (0.05, 1), (0.6, 0.9), (1, 0))))
    save('MutantRoar', out, level=0.36, fade=0.5)


@sound('BruteVoice')
def brute_voice():
    out = []
    for key, a, b, p in ((elephant, 11.6, 13.0, 0.8), (lion, 17.0, 18.4, 0.72), (grizzly, 17.6, 19.4, 0.9), (elephant, 0.9, 2.3, 0.72)):
        x = low(growl(key, a, b, p, 0.1), 2600)
        air = high(web(grizzly, 1.3, 1.3 + len(x) / rate * 0.8, 0.8, 0, 0.3), 120)
        out.append(shape(stack((chest(x, 0.4), 0.05, 1.0), (unit(air), 0, 0.35)), ((0, 0), (0.2, 1), (0.7, 0.8), (1, 0))))
    save('BruteVoice', out, level=0.24, fade=0.35)


@sound('BruteAttack')
def brute_attack():
    out = []
    for k, (key, a, b, p) in enumerate(((tiger, 5.95, 6.45, 0.78), (pride, 12.55, 13.0, 0.72), (king, 8.32, 8.75, 0.75), (lion, 17.0, 17.5, 0.8))):
        x = blank(0.72)
        put(x, tight(growl(key, a, b, p, 0.3), 0.3, 0.003), 0, 1.0)
        put(x, high(web(grizzly, 88.45, 88.8, 0.75), 90), 0.0, 0.4)
        put(x, low(hit('fsd_93959', blocks[k], 0.3, 0.55), 700), 0.16, 0.5)
        out.append(drive(chest(x, 0.4), 1.8))
    save('BruteAttack', out, level=0.31, fade=0.15)


@sound('BruteWindup')
def brute_windup():
    out = []
    for key, a, b, p in ((grizzly, 41.2, 42.2, 1.05), (elephant, 3.2, 4.2, 0.95), (lion, 10.45, 11.3, 0.8)):
        x = growl(key, a, b, p, -0.55, 45, 0.6)[:n(0.86)]
        air = high(web(grizzly, 55.0, 56.1, 1.1, -0.4), 150)[:len(x)]
        x = unit(x) + 0.45 * unit(np.pad(air, (0, len(x) - len(air))))
        out.append(shape(drive(chest(x, 0.4), 1.5), ((0, 0.12), (0.25, 0.35), (0.9, 1), (1, 0.2))))
    save('BruteWindup', out, level=0.28, fade=0.05)


@sound('BruteSlam')
def brute_slam():
    out = []
    heavy, small = rubble(), grit()
    for k in range(3):
        x = blank(1.75)
        put(x, fall(k * 3), 0, 1.0)
        put(x, unit(tight(web('fsd_108641', 0.08, 1.0, (0.9, 0.8, 1.0)[k], 0, 0.6), 0.3, 0.001)), 0, 0.5)
        put(x, hit('fsd_28658', (2.62, 11.62, 13.5)[k], 0.4, 0.45), 0.02, 0.5)
        x += scatter(1.75, heavy, 15, 0.3, (0.6, 1.1), (0.15, 0.5), 0.08, 0.6)
        x += scatter(1.75, small, 26, 0.5, (0.8, 1.5), (0.08, 0.28), 0.12)
        out.append(shape(drive(unit(x), 2.0), ((0, 1), (0.5, 0.6), (1, 0))))
    save('BruteSlam', out, level=0.37, fade=0.4)


@sound('MutantStep')
def mutant_step():
    out = []
    small = grit()
    for k in range(5):
        x = blank(0.68)
        put(x, low(hit('fsd_93959', blocks[k + 1], 0.55, 0.38), 900), 0, 1.0)
        put(x, low(hit('fsd_369981', (0.45, 4.55, 7.02, 13.08, 18.72)[k], 0.3, 0.45), 1500), 0, 0.55)
        put(x, thud(0.45, (46, 42, 50, 44, 48)[k], 0.1), 0, 0.8)
        x += scatter(0.68, small, 7, 0.13, (0.8, 1.4), (0.05, 0.18), 0.05)
        out.append(drive(unit(x), 1.5))
    save('MutantStep', out, level=0.3, fade=0.15)


@sound('BruteCrash')
def brute_crash():
    out = []
    heavy, small = rubble(), grit()
    for k in range(2):
        x = blank(1.6)
        put(x, fall(k * 4 + 1), 0, 1.0)
        put(x, unit(web('fsd_321143', 0, 1.0, 0.55)), 0, 0.45)
        x += scatter(1.6, heavy, 12, 0.25, (0.6, 1.1), (0.15, 0.45), 0.06)
        x += scatter(1.6, small, 18, 0.4, (0.8, 1.5), (0.08, 0.25), 0.1)
        put(x, growl((lion, pride)[k], (17.9, 16.55)[k], (18.6, 17.4)[k], 0.75, 0.5), 0.55, 0.55)
        out.append(shape(drive(unit(x), 1.8), ((0, 1), (0.7, 0.8), (1, 0))))
    save('BruteCrash', out, level=0.36, fade=0.35)


@sound('BruteHurt')
def brute_hurt():
    out = []
    for key, a, b, p in ((king, 9.35, 9.85, 0.72), (pride, 7.45, 8.1, 0.85), (lion, 19.6, 20.35, 0.95), (bison, 9.6, 10.4, 0.95)):
        out.append(drive(chest(tight(growl(key, a, b, p, 0.45, 130), 0.25), 0.25), 2.6))
    save('BruteHurt', out, level=0.29, fade=0.2)


@sound('BruteDeath')
def brute_death():
    out = []
    for k, (a, b, c, d) in enumerate(((3.9, 6.9, 13.75, 15.0), (10.7, 13.4, 3.75, 5.35))):
        x = blank(3.4)
        cry = stack((growl(elephant, a, b, 0.85, 0.8), 0, 0.9), (growl(lion, c, d, 0.58, 0.7), 0, 0.9))
        put(x, shape(chest(cry, 0.5), ((0, 0.7), (0.05, 1), (0.3, 0.8), (0.7, 0.25), (1, 0))), 0, 0.8)
        put(x, fall(k * 2 + 3, 1.2), 1.05, 1.0)
        put(x, low(hit('fsd_93959', blocks[k + 6], 0.8, 0.45), 800), 1.28, 0.5)
        put(x, shape(high(web(grizzly, 1.0, 2.4, 0.7), 80), ((0, 0), (0.2, 1), (1, 0))), 1.5, 0.35)
        out.append(drive(unit(x), 1.7))
    save('BruteDeath', out, level=0.35, fade=0.5)


@sound('BulwarkVoice')
def bulwark_voice():
    out = []
    for a, b, c, d in ((4.4, 6.2, 1.2, 3.2), (10.9, 12.9, 54.4, 56.4), (18.9, 20.6, 81.0, 83.0)):
        air = high(web(grizzly, c, d, 0.72, 0, 0.5), 70)
        deep = low(web('AlligatorEVER1', a, b, 0.75, 0, 0.5), 700)
        x = stack((shape(unit(low(air, 2400)), ((0, 0), (0.3, 1), (1, 0))), 0, 0.8), (shape(unit(deep), ((0, 0), (0.3, 1), (1, 0))), 0.1, 0.8))
        out.append(x[:n(3.0)])
    save('BulwarkVoice', out, level=0.24, fade=0.5)


@sound('BulwarkRoar')
def bulwark_roar():
    out = []
    for k, (a, b, p) in enumerate(((3.2, 6.3, 0.68), (3.8, 7.2, 0.74))):
        x = growl(elephant, a, b, p, 0.2)
        y = growl(bison, (6.15, 9.6)[k], (7.35, 10.8)[k], 0.5, 0.2)
        z = stack((chest(x, 0.8), 0, 1.0), (unit(y), 0.0, 0.7))[:n(3.2)]
        out.append(shape(drive(unit(z), 2.0), ((0, 0.5), (0.08, 1), (0.6, 0.9), (1, 0))))
    save('BulwarkRoar', out, level=0.38, fade=0.6)


@sound('BulwarkHurt')
def bulwark_hurt():
    out = []
    for a, b, p in ((1.65, 2.45, 0.7), (5.6, 6.2, 0.62), (9.3, 9.95, 0.66)):
        out.append(drive(chest(tight(growl('MM8K2005914Bison', a, b, p, 0.45), 0.25), 0.4), 1.7)[:n(1.05)])
    save('BulwarkHurt', out, level=0.28, fade=0.2)


@sound('BulwarkDeath')
def bulwark_death():
    out = []
    for k in range(2):
        x = blank(3.5)
        cry = stack((growl(elephant, (3.2, 10.7)[k], (6.0, 13.3)[k], 0.75, 0.9), 0, 1.0), (growl(bison, 23.0, 24.7, 0.55, 0.6), 0.1, 0.6))
        put(x, shape(chest(cry, 0.6), ((0, 0.6), (0.06, 1), (0.4, 0.6), (1, 0))), 0, 0.9)
        put(x, fall(k * 5, 1.2), 2.0, 1.0)
        put(x, hit('fsd_369981', (9.5, 21.72)[k], 0.5, 0.6), 2.02, 0.5)
        put(x, low(hit('fsd_93959', blocks[k + 3], 0.8, 0.45), 900), 2.3, 0.45)
        out.append(drive(unit(x), 1.7))
    save('BulwarkDeath', out, level=0.35, fade=0.5)
