from AUDIO_sons_web import *
from AUDIO_sons_web_toupeira import blocks, rubble, grit


def vast(x, seconds=3.0, amount=0.3, tone=1600, gap=0.31, echo=0.22):
    out = np.zeros(len(x) + n(seconds + gap * 2))
    put(out, x, 0, 1.0)
    far = low(x, tone, 2)
    put(out, far, gap, echo)
    put(out, low(far, tone * 0.6, 2), gap * 1.83, echo * 0.55)
    tail = room(low(x, tone, 1), seconds, 1.0, tone) - np.pad(x * 0 + low(x, tone, 1), (0, n(seconds) - 1))
    put(out, unit(tail) * np.abs(x).max(), 0.05, amount)
    return out


def trim(x, length, fade=0.4):
    x = x[:n(length)].copy()
    k = min(n(fade), len(x) // 2)
    x[-k:] *= np.cos(np.linspace(0, np.pi / 2, k)) ** 2
    return x


def rises(x, *points):
    return shape(unit(x), points)


def ghost(key, a, b, pitch, bend=0.0, floor=90, tone=2600):
    return low(high(web(key, a, b, pitch, bend, 0.15), floor), tone)


def planks(k, pitch=0.7):
    a, b = ((11.85, 12.75), (18.7, 20.6), (27.4, 29.4), (3.4, 4.5))[k % 4]
    return high(tidy('fsd_411087', a, b, (21.6, 22.8), 0.85, pitch=pitch), 70)


def squeak(k, pitch=0.42):
    a, b = ((0.72, 0.98), (4.2, 4.45), (4.7, 5.1), (5.5, 6.05), (1.3, 1.75))[k % 5]
    return high(web('fsd_159645', a, b, pitch, 0.15, 0.05), 90)


@sound('GalleonRoar')
def galleon_roar():
    out = []
    for k in range(2):
        length = 4.6
        x = blank(length)
        horn = ghost('fsd_352374', (5.75, 12.15)[k], (9.6, 15.4)[k], (0.72, 0.62)[k], 0.12, 45, 4200)
        deep = ghost('fsd_252867', (9.3, 19.4)[k], (11.6, 21.6)[k], 0.5, 0.1, 40, 1500)
        put(x, rises(horn[:n(4.4)], (0, 0), (0.12, 0.9), (0.6, 1), (1, 0)), 0.1, 1.0)
        put(x, rises(deep[:n(4.2)], (0, 0), (0.2, 1), (0.7, 0.8), (1, 0)), 0.15, 0.75)
        put(x, rises(ghost('fsd_59560', (1.0, 5.2)[k], (3.4, 7.6)[k], 0.58, 0.2, 110, 2200), (0, 0), (0.3, 1), (1, 0)), 0.5, 0.75)
        put(x, rises(ghost('wc_Howling_wind', (12, 40)[k], (16, 44)[k], 0.9, 0.0, 200, 5200)[:n(4.4)], (0, 0), (0.4, 1), (1, 0)), 0.0, 0.7)
        put(x, planks(k + 1, 0.6), 0.0, 0.55)
        put(x, squeak(k + 2, 0.34), 1.7, 0.4)
        put(x, thud(1.6, 38, 0.5), 0.12, 0.6)
        out.append(vast(drive(unit(x), 1.7), 3.2, 0.3, 1500)[:n(6.4)])
    save('GalleonRoar', out, level=0.34, fade=1.6)


@sound('GalleonCannon')
def galleon_cannon():
    out = []
    shots = (('fsd_351963', 2.13, 4.6, 0.86), ('fsd_187767', 0.14, 2.9, 0.9), ('fsd_351963', 15.8, 18.6, 0.82), ('fsd_187767', 6.38, 9.0, 0.8))
    for k, (key, a, b, p) in enumerate(shots):
        x = blank(3.2)
        put(x, shape(tight(web(key, a, b, p, 0, 0.8), 0.25, 0.002), ((0, 1), (0.25, 0.6), (1, 0))), 0, 1.0)
        put(x, tight(web('nps_nri-cannon', 0.1, 1.9, (0.8, 0.7, 0.75, 0.85)[k], 0, 0.8), 0.25, 0.002), 0, 0.9)
        put(x, thud(0.9, (46, 43, 48, 41)[k], 0.2), 0, 0.9)
        put(x, high(hit('fsd_124430', (4.0, 6.85, 9.9, 16.65)[k], 0.3, 0.7), 400), 0, 0.25)
        put(x, rises(ghost('wc_Howling_wind', 20 + k * 6, 22 + k * 6, 1.5, 0.8, 500, 5200), (0, 0), (0.1, 1), (1, 0)), 0.05, 0.16)
        out.append(shape(drive(unit(x), 3.0), ((0, 1), (0.4, 0.75), (1, 0))))
    save('GalleonCannon', out, level=0.42, fade=0.8)


def chain(k, length=0.5, pitch=0.6):
    drops = (0.3, 1.05, 1.85, 2.75, 3.6, 4.5, 5.7, 7.6, 8.65, 9.35, 10.2, 10.95, 11.9)
    return web('fsd_147589', drops[k % 13] - 0.12, drops[k % 13] + length * pitch, pitch, 0, 0.12)


drums = (0.21, 0.73, 1.2, 1.67, 2.1, 2.55, 3.02, 3.51, 3.94, 4.42, 4.87, 5.33)
rods = (0.8, 1.38, 2.0, 2.57, 3.13, 3.68, 4.23, 5.82, 6.48)


def link(k, pitch=1.0):
    if k % 3 == 2: return high(hit('fsd_340493', rods[k % 9], 0.11, pitch * 0.9), 260)
    return high(hit('fsd_340533', drums[(k * 5) % 12], 0.1, pitch * 1.25), 240)


def links(length, count, pitch=(0.42, 0.7), k=0, slack=0.0):
    x = blank(length)
    for i in range(count): put(x, chain(k + i, 0.3, A.rng.uniform(*pitch) * 1.3), length * (i / count) ** (1 + slack) * 0.92, A.rng.uniform(0.15, 0.4))
    for i in range(count * 2):
        at = length * ((i + A.rng.uniform(-0.35, 0.35)) / (count * 2)) ** (1 + slack) * 0.94 if i else 0.0
        put(x, link(i + k, A.rng.uniform(*pitch) * 1.6), at, A.rng.uniform(0.35, 1.0))
    return x


@sound('GalleonChain')
def galleon_chain():
    out = []
    for k in range(3):
        x = blank(2.3)
        put(x, hit('fsd_340493', (1.38, 3.13, 5.82)[k], 0.46, 0.45), 0, 0.9)
        put(x, thud(0.5, (66, 61, 70)[k], 0.1), 0, 0.8)
        put(x, chain(k, 0.6, 0.5), 0, 0.7)
        put(x, links(1.9, 18, (0.4, 0.62), k * 5, -0.12), 0.06, 1.0)
        put(x, rises(low(high(web('fsd_336888', (0.6, 3.3, 2.0)[k], (2.2, 4.9, 3.6)[k], 0.9, 0.2), 120), 5200), (0, 0.4), (0.2, 1), (1, 0)), 0.02, 0.35)
        put(x, rises(ghost('wc_Howling_wind', 30 + 7 * k, 31.8 + 7 * k, 0.8, 0.6, 120, 1800), (0, 0), (0.2, 1), (1, 0)), 0.0, 0.45)
        out.append(shape(drive(unit(x), 1.9), ((0, 1), (0.5, 0.75), (1, 0))))
    save('GalleonChain', out, level=0.3, fade=0.5)


@sound('GalleonBell')
def galleon_bell():
    out = []
    for k in range(2):
        length = 6.0
        x = blank(length)
        put(x, trim(web('fsd_353233', 0.115, 4.2, (0.5, 0.5)[k]), 5.6, 3.0), 0, 1.0)
        put(x, trim(web('fsd_144493', 0.0, 5.0, (0.56, 0.56)[k]), 5.8, 3.6), 0, 0.85)
        put(x, trim(web('fsd_353233', 0.115, 4.0, (0.251, 0.253)[k]), 5.9, 4.0), 0.004, 0.6)
        put(x, hit('wc_WWS_ShipSodekshipsbell', (3.0, 6.2)[k], 0.35, 0.5), 0, 0.45)
        x = x * (1 + 0.16 * np.sin(2 * np.pi * 3.1 * t(length)) * np.clip(t(length) / 1.2, 0, 1))
        put(x, rises(ghost('wc_Howling_wind', 12 + 20 * k, 16 + 20 * k, 0.8, 0.2, 160, 1400), (0, 0), (0.35, 1), (1, 0)), 0.2, 0.14)
        out.append(vast(unit(x), 3.0, 0.22, 2200)[:n(7.0)])
    save('GalleonBell', out, level=0.33, fade=2.4)


@sound('GalleonCreak')
def galleon_creak():
    out = []
    for k in range(4):
        x = blank(2.6)
        put(x, rises(planks(k, (0.62, 0.7, 0.66, 0.58)[k])[:n(2.4)], (0, 0), (0.15, 1), (0.8, 0.9), (1, 0)), 0.0, 1.0)
        put(x, squeak(k, (0.36, 0.42, 0.33, 0.4)[k]), (0.5, 0.2, 0.9, 0.35)[k], 0.7)
        put(x, high(hit('fsd_124430', (4.0, 9.9, 12.4, 13.8)[k], 0.35, 0.45), 60), (1.5, 1.7, 0.1, 1.3)[k], 0.35)
        out.append(x)
    save('GalleonCreak', out, level=0.24, fade=0.4)
