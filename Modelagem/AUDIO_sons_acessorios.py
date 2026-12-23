import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import unit, click, scrape, thud


def hush(source, k, length, dull, air):
    time = t(length)
    x = blank(length)
    body = low(take(source, k), dull, 4)[:n(length)]
    put(x, unit(body) * np.exp(-t(len(body) / rate)[:len(body)] / 0.045), 0.0, 0.55)
    puff = band(white(length), 260, 2300) * np.exp(-time / 0.032) * np.clip(time / 0.0012, 0, 1)
    x += unit(puff) * 0.85
    hiss = band(white(length), 2600, 9500) * np.exp(-time / air) * np.clip(time / 0.004, 0, 1)
    x += unit(hiss) * 0.16
    thump = sweep(150 * np.exp(-time / 0.03) + 62) * np.exp(-time / 0.05)
    x += thump * 0.5
    return x


@sound('GunSuppressedClose')
def suppressed_close():
    out = []
    for k in range(4):
        p = [1, 0.95, 1.05, 0.98][k]
        x = speed(hush('GunPistolClose', k, 0.5, 1500, 0.05), p)
        action = blank(len(x) / rate)
        put(action, click(2500 * p, 0.005, 0.4), 0.026, 0.8)
        put(action, scrape(0.035, 1500, 8000), 0.03, 0.4)
        put(action, click(1700 * p, 0.008, 0.7), 0.066, 0.9)
        size = min(len(x), len(action))
        out.append(room(x[:size] + action[:size] * 0.32, 0.22, 0.1, 2600))
    save('GunSuppressedClose', out, level=0.2, fade=0.08)


@sound('GunSuppressedNear')
def suppressed_near():
    out = []
    for k in range(4):
        p = [1, 0.94, 1.06, 0.97][k]
        x = speed(hush('GunPistolNear', k, 0.42, 1100, 0.03), p)
        out.append(room(low(x, 4200), 0.3, 0.16, 1800))
    save('GunSuppressedNear', out, level=0.2, fade=0.1)


@sound('LauncherShot')
def launcher_shot():
    out = []
    for k in range(3):
        p = [1, 0.95, 1.05][k]
        length = 0.75
        time = t(length)
        x = blank(length)
        pop = sweep((310 * np.exp(-time / 0.022) + 88) * p) * np.exp(-time / 0.075)
        x += drive(pop, 2.2) * 0.95
        tube = ring(length, [205 * p, 392 * p, 611 * p, 903 * p], 0.07, [1, 0.6, 0.35, 0.2])
        x += unit(tube) * 0.42
        gust = band(white(length), 180, 1900) * np.exp(-time / 0.06) * np.clip(time / 0.002, 0, 1)
        x += unit(gust) * 0.6
        put(x, low(take('GunShotgunClose', k), 900, 4)[:n(0.3)] * np.exp(-t(0.3) / 0.06), 0.0, 0.5)
        put(x, click(1900 * p, 0.007, 0.6), 0.0, 0.35)
        out.append(room(x, 0.5, 0.16, 2200))
    save('LauncherShot', out, level=0.32, fade=0.15)


@sound('LauncherLoad')
def launcher_load():
    out = []
    for k in range(2):
        p = [1, 0.95][k]
        x = blank(1.0)
        put(x, click(2100 * p, 0.006, 0.6), 0.0, 0.7)
        put(x, scrape(0.14, 700 * p, 3800 * p), 0.02, 0.5)
        put(x, thud(0.12, 210 * p, 0.02), 0.15, 0.5)
        put(x, thud(0.14, 260 * p, 0.03), 0.42, 0.75)
        put(x, scrape(0.09, 500 * p, 2600 * p), 0.42, 0.4)
        put(x, scrape(0.12, 800 * p, 4200 * p), 0.66, 0.5)
        put(x, click(1500 * p, 0.010, 1.0, 0.14), 0.78, 1.0)
        put(x, thud(0.14, 175 * p, 0.026), 0.78, 0.8)
        out.append(room(x, 0.14, 0.12))
    save('LauncherLoad', out, level=0.23)


@sound('AttachOn')
def attach_on():
    out = []
    for k in range(3):
        p = [1, 0.94, 1.07][k]
        x = blank(0.62)
        put(x, scrape(0.11, 1100 * p, 5200 * p), 0.0, 0.42)
        put(x, click(1800 * p, 0.009, 0.8, 0.12), 0.11, 0.9)
        put(x, thud(0.12, 215 * p, 0.02), 0.11, 0.55)
        for i in range(4): put(x, click((3100 + 160 * i) * p, 0.0035, 0.1, 0.04), 0.2 + i * 0.043, 0.36)
        put(x, click(2500 * p, 0.006, 0.4), 0.39, 0.6)
        out.append(room(x, 0.14, 0.11))
    save('AttachOn', out, level=0.21)


@sound('AttachOff')
def attach_off():
    out = []
    for k in range(3):
        p = [1, 0.95, 1.06][k]
        x = blank(0.5)
        put(x, click(2700 * p, 0.006, 0.4), 0.0, 0.7)
        for i in range(3): put(x, click((3300 - 150 * i) * p, 0.0035, 0.1, 0.04), 0.05 + i * 0.045, 0.34)
        put(x, scrape(0.12, 900 * p, 5000 * p), 0.18, 0.5)
        put(x, click(1500 * p, 0.009, 0.7, 0.12), 0.27, 0.55)
        out.append(room(x, 0.12, 0.1))
    save('AttachOff', out, level=0.19)
