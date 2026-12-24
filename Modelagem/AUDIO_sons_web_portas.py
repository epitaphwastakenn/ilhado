from AUDIO_sons_web import *


def beep(pitch, length=0.09):
    x = web('fsd_110133', 0.12, 0.5, pitch)[:n(length)]
    return shape(drive(unit(x), 1.5), ((0, 0), (0.04, 1), (0.9, 1), (1, 0)))


def leaves(length, pitch=0.72):
    gate = power(high(fill(web('fsd_336888', 2.3, 5.3, pitch), length), 35))
    lift = power(low(fill(web('fsd_176037', 9.5, 14.3, 0.8), length), 700))
    motor = power(fill(web('fsd_118717', 0.5, 2.38, 0.6), length))
    rail = power(high(fill(web('fsd_192062', 1.5, 3.05, 0.6), length), 80))
    x = gate * 0.8 + lift * 0.8 + motor * 0.55 + rail * 0.5
    pace = np.interp(np.linspace(0, 1, n(length)), (0, 0.16, 0.84, 1), (0.55, 1, 1, 0.55))
    return np.interp(np.cumsum(pace) / pace.mean() * pace.mean(), np.arange(len(x)), x) * np.interp(np.linspace(0, 1, n(length)), (0, 0.1, 0.85, 1), (0.2, 1, 0.95, 0.5))


def steam(length, gain):
    return shape(web('fsd_390188', 5.6, 5.6 + length, 1.0), ((0, 0.8), (0.06, 1), (1, 0))) * gain


def slam(pitch):
    x = blank(2.6)
    put(x, hit('fsd_336888', 5.5, 3.4, pitch), 0, 0.8)
    put(x, hit('fsd_151121', 0.3, 1.4, pitch * 0.8), 0, 1.0)
    put(x, hit('fsd_214232', 1.58, 1.3, pitch * 0.75), 0, 0.6)
    put(x, thud(0.7, 52 * pitch, 0.14), 0, 0.8)
    return x


def bolt(pitch=1.0):
    x = blank(0.9)
    put(x, hit('fsd_214232', 3.57, 0.9, 0.8 * pitch), 0, 0.8)
    put(x, hit('fsd_400832', 0.9, 0.9, 0.9 * pitch), 0, 0.7)
    put(x, hit('fsd_340493', 2.57, 0.4, 0.5 * pitch), 0.012, 0.4)
    return x


def servo(length):
    x = web('fsd_118715', 0.0, 2.8, 1.0)
    head = np.concatenate([x[:n(0.45)], x[n(2.38):]])[:n(length)]
    return np.pad(head, (0, max(0, n(length) - len(head))))


@sound('VaultOpen')
def vault_open():
    x = blank(6.4)
    put(x, beep(0.55, 0.08), 0.0, 0.3)
    put(x, beep(0.74, 0.1), 0.11, 0.3)
    put(x, hit('fsd_368450', 3.25, 0.22), 0.2, 0.35)
    put(x, hit('fsd_172364', 6.45, 0.25, 1.1), 0.29, 0.4)
    put(x, servo(0.75), 0.45, 0.5)
    put(x, steam(1.05, 0.42), 0.55)
    put(x, bolt(1.0), 1.15, 0.7)
    put(x, unit(leaves(2.95)), 1.3, 0.75)
    put(x, slam(0.85), 4.2, 1.0)
    save('VaultOpen', shape(drive(unit(x), 1.5), ((0, 1), (0.8, 1), (1, 0))), level=0.32, fade=0.8)


@sound('VaultClose')
def vault_close():
    x = blank(5.2)
    for k in range(3): put(x, beep(0.4, 0.13), 0.24 * k, 0.32)
    put(x, unit(leaves(2.42, 0.78)), 0.15, 0.7)
    put(x, slam(0.72), 2.55, 1.15)
    put(x, steam(0.8, 0.4), 2.75)
    put(x, servo(0.45), 2.85, 0.35)
    put(x, bolt(0.85), 3.2, 0.9)
    put(x, bolt(0.95), 3.36, 0.5)
    save('VaultClose', shape(drive(unit(x), 1.5), ((0, 1), (0.8, 1), (1, 0))), level=0.33, fade=0.8)


@sound('CardDeny')
def card_deny():
    out = []
    for k in range(2):
        x = blank(0.75)
        for at in (0.0, 0.2): put(x, drive(band(beep((0.17, 0.155)[k], 0.14), 150, 2600), 2.5), at, 0.8)
        put(x, hit('fsd_368450', (3.25, 3.36)[k], 0.2, 0.85), 0.42, 0.7)
        out.append(x)
    save('CardDeny', out, level=0.2, fade=0.12)


@sound('PaperOpen')
def paper_open():
    out = []
    for key, a, p in (('fsd_332112', 0.42, 1.0), ('fsd_332112', 1.0, 0.95), ('fsd_211246', 0.42, 0.85)):
        x = blank(0.58)
        put(x, high(web(key, a, a + 0.55, p, 0, 0.15), 160), 0, 1.0)
        put(x, high(web('fsd_181908', 13.2 + a, 13.6 + a, 0.9, 0, 0.1), 200), 0.12, 0.25)
        out.append(shape(np.clip(unit(x) * 1.8, -1, 1), ((0, 0.3), (0.12, 1), (0.7, 0.7), (1, 0))))
    save('PaperOpen', out, level=0.17, fade=0.12)


@sound('PaperClose')
def paper_close():
    out = []
    for k, a in enumerate((2.1, 5.52, 12.85)):
        x = blank(0.45)
        put(x, shape(high(web('fsd_211246', (0.62, 1.36, 0.45)[k], (0.9, 1.6, 0.72)[k], 0.95), 160), ((0, 0.3), (0.5, 1), (1, 0.3))), 0, 0.6)
        put(x, high(hit('fsd_319154', a, 0.2, 0.75), 120), 0.17, 0.8)
        out.append(x)
    save('PaperClose', out, level=0.17, fade=0.1)


@sound('PaperFound')
def paper_found():
    x = blank(6.0)
    bowl = web('fsd_415138', 0.0, 9.0, 0.5, 0, 4.0)
    put(x, shape(low(bowl[:n(5.9)], 900), ((0, 0), (0.05, 1), (1, 0.25))), 0.05, 0.8)
    put(x, shape(low(web('fsd_415138', 0.0, 7.0, 0.375, 0, 3.0)[:n(5.0)], 500), ((0, 0), (0.12, 1), (1, 0.2))), 0.9, 0.55)
    put(x, shape(low(web('fsd_262439', 0.1, 6.0, 0.6, 0, 3.0)[:n(5.5)], 420), ((0, 0), (0.2, 1), (1, 0))), 0.0, 0.35)
    for at, a, g in ((1.55, 9.3, 0.22), (3.4, 18.02, 0.16), (4.35, 13.7, 0.1)):
        put(x, room(shape(high(hit('fsd_343741', a, 0.05, 0.8), 300), ((0, 1), (0.4, 0.5), (1, 0))), 1.6, 0.6, 3000), at, g)
    save('PaperFound', shape(x, ((0, 1), (0.7, 0.8), (1, 0))), level=0.13, fade=1.5)
