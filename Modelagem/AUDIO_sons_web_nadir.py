from AUDIO_sons_web_castelo import *


def mask(x, amount=0.7):
    return hollow(low(high(x, 150), 2600), 0.95, amount)


@sound('MinerMoan')
def miner_moan():
    out = []
    for k, (key, a, b, p, bend) in enumerate((('fsd_59560', 0.9, 2.4, 0.72, 0.2), ('fsd_196718', 0.2, 2.0, 0.72, 0.15), ('fsd_59560', 5.0, 6.6, 0.66, 0.1), ('fsd_315845', 1.5, 2.9, 0.68, 0.2))):
        x = blank(2.6)
        voiced = even(high(web(key, a, b, p, bend, 0.2), 80), 0.3)
        put(x, rises(mask(voiced)[:n(2.3)], (0, 0), (0.15, 1), (0.7, 0.8), (1, 0)), 0.05, 1.0)
        put(x, rises(high(web('fsd_273979', (0.2, 2.2)[k % 2], (1.8, 4.6)[k % 2], 0.8), 500)[:n(1.8)], (0, 0), (0.4, 1), (1, 0)), 0.1, 0.22)
        for i in range(5): put(x, tap(i + k, A.rng.uniform(0.8, 1.2)), A.rng.uniform(0.2, 1.8), A.rng.uniform(0.08, 0.2))
        put(x, rises(low(fill(web('fsd_341609', 1, 7, 0.9), 2.2), 420), (0, 0), (0.4, 1), (1, 0)), 0.05, 0.16)
        out.append(x)
    save('MinerMoan', out, level=0.21, fade=0.4)


@sound('MinerPick')
def miner_pick():
    out = []
    anvils = (4.13, 2.38, 5.72, 13.75, 15.4)
    for k in range(4):
        x = blank(1.0)
        put(x, high(hit('fsd_434339', anvils[k], 0.6, (0.72, 0.66, 0.78, 0.7)[k]), 180), 0, 0.75)
        put(x, boom(k * 2 + 1, 0.75, 0.6, 3400), 0, 1.0)
        put(x, unit(take('MineRock', k)), 0, 0.6)
        put(x, thud(0.35, (84, 78, 90, 80)[k], 0.06), 0, 0.8)
        put(x, scatter(0.9, grit() + [shards(i, 1.4) for i in range(6)], 12, 0.2, (0.8, 1.5), (0.1, 0.4), 0.05), 0, 0.5)
        put(x, tink(k, 0.7, 0.7), 0.003, 0.18)
        out.append(drive(unit(x), 2.0))
    save('MinerPick', out, level=0.29, fade=0.25)


speech = ((0.42, 0.64), (0.74, 1.14), (1.36, 1.62), (1.7, 2.0))


@sound('NadirEcho')
def nadir_echo():
    out = []
    for k in range(4):
        x = blank(3.0)
        a, b = speech[k]
        word = low(high(web('fsd_174955', a, b, (0.5, 0.42, 0.46, 0.4)[k], (-0.3, 0.3, -0.4, 0.4)[k], 0.09), 130), 3400)
        inhale = rises(reverse(room(word, 1.4, 1.0, 2600)[:n(1.2)]), (0, 0), (0.9, 1), (1, 0.2))
        put(x, inhale, 0, 0.6)
        for i, at in enumerate((1.05, 1.42, 1.79, 2.16)): put(x, low(speed(word, 0.97 ** i), 3400 * 0.66 ** i), at, 0.9 * 0.55 ** i)
        neigh = high(web('fsd_321697', (1.1, 1.9, 2.4, 1.5)[k], (1.9, 2.7, 3.2, 2.3)[k], 0.45, 0.3), 200)
        put(x, rises(low(neigh, 3000)[:n(1.7)], (0, 0), (0.6, 1), (1, 0)), 0.1, 0.3)
        put(x, rises(glass(2.4, 0.944) + glass(2.4, 1.0), (0, 0), (0.5, 1), (1, 0)), 0.1, 0.14)
        out.append(room(unit(x), 1.4, 0.22, 2600)[:n(3.8)])
    save('NadirEcho', out, level=0.24, fade=0.9)


@sound('NadirPulse')
def nadir_pulse():
    out = []
    for k in range(3):
        x = blank(2.2)
        for at, g, f in ((0.0, 1.0, 52), (0.27, 0.7, 47)):
            put(x, thud(0.6, f * (1, 0.94, 1.05)[k] * 1.35, 0.085), at, 0.75 * g)
            put(x, low(clang(k + 3, 0.42, 0.8), 1500), at, 0.75 * g)
        put(x, rises(high(low(fill(web('fsd_341609', 1, 7, (0.5, 0.47, 0.53)[k]), 1.9), 1700), 60), (0, 0.2), (0.12, 1), (1, 0)), 0.0, 0.5)
        put(x, rises(glass(1.8, 0.63) + glass(1.8, 0.667), (0, 0), (0.2, 1), (1, 0)), 0.02, 0.2)
        put(x, shape(high(web('fsd_396240', (0.74, 1.55, 2.4)[k], (1.2, 2.3, 3.2)[k], 0.7), 700)[:n(0.7)], ((0, 1), (0.4, 0.5), (1, 0))), 0.02, 0.2)
        out.append(drive(unit(x), 1.9))
    save('NadirPulse', out, level=0.28, fade=0.6)


@sound('ForemanRoar')
def foreman_roar():
    out = []
    for k in range(3):
        x = blank(3.6)
        put(x, rises(hollow(web('fsd_223978', (4.0, 10.6, 7.1)[k], (5.5, 12.0, 8.7)[k], (0.5, 0.46, 0.53)[k], 0.2), 0.62), (0, 0), (0.12, 1), (0.7, 0.8), (1, 0)), 0.0, 1.0)
        put(x, rises(low(high(web('nps_nri-AlligatorEVER1', (3.55, 7.05, 14.7)[k], (4.8, 8.4, 16.0)[k], 0.6), 50), 1300), (0, 0.2), (0.15, 1), (1, 0)), 0.0, 0.75)
        put(x, rises(high(web('fsd_390188', (2.0, 6.0, 9.0)[k], (4.2, 8.2, 11.2)[k], 0.7), 200)[:n(3.0)], (0, 0), (0.4, 1), (1, 0)), 0.2, 0.32)
        put(x, links(1.2, 7, (0.45, 0.65), k * 3), 0.3, 0.25)
        put(x, thud(1.0, 48, 0.25), 0, 0.5)
        out.append(room(drive(unit(x), 2.4), 1.6, 0.2, 1900)[:n(4.6)])
    save('ForemanRoar', out, level=0.33, fade=1.0)


@sound('ForemanSlam')
def foreman_slam():
    out = []
    for k in range(3):
        x = blank(2.0)
        put(x, thud(1.0, (46, 43, 49)[k], 0.2), 0, 1.0)
        put(x, clang(k + 5, (0.42, 0.38, 0.45)[k], 1.4), 0, 0.85)
        put(x, boom(k * 3, 0.45, 1.2, 2400), 0, 0.9)
        put(x, hit('fsd_340493', (2.57, 5.82, 6.48)[k], 0.5, 0.5), 0, 0.6)
        put(x, links(0.8, 7, (0.45, 0.7), k * 2), 0.12, 0.4)
        put(x, scatter(1.8, rubble() + grit(), 18, 0.35, (0.7, 1.4), (0.1, 0.45), 0.08), 0, 0.6)
        out.append(shape(drive(unit(high(x, 28)), 2.8), ((0, 1), (0.45, 0.65), (1, 0))))
    save('ForemanSlam', out, level=0.36, fade=0.5)
