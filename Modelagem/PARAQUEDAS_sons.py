import sys
from AUDIO_sons import *


def cloth(seconds, count, tau, start=0.0, end=None, gain=(1.0, 0.4), tone=(500, 3800)):
    out = blank(seconds)
    end = seconds - 0.05 if end is None else end
    spots = np.sort(rng.uniform(start, end, count))
    for i, at in enumerate(spots):
        size = rng.uniform(0.03, 0.09)
        k = rng.uniform(0.8, 1.35)
        flap = band(white(size), tone[0] * k, tone[1] * k) * env(size, 0.004, 0.006, size - 0.012, 2.4)
        flap += low(white(size), 420) * drop(size, tau) * 0.8
        share = (at - start) / max(1e-6, end - start)
        put(out, flap, at, (gain[0] + (gain[1] - gain[0]) * share) * rng.uniform(0.6, 1.0))
    return out


def opening():
    out = []
    for k in range(3):
        x = blank(1.9)
        rip = band(white(0.34), 1500, 7800) * curve([(0, 0), (0.03, 1), (0.2, 0.7), (0.34, 0)], 0.34)
        rip *= 0.6 + 0.4 * np.sign(np.sin(2 * np.pi * np.cumsum(np.linspace(38, 95, len(rip))) / rate))
        put(x, rip, 0.0, 0.42)
        rush = band(pink(0.75), 220, 2600) * curve([(0, 0), (0.42, 1), (0.52, 0.5), (0.75, 0)], 0.75)
        put(x, rush, 0.06, 0.5)
        boom = sweep(np.linspace(118 + k * 7, 46, n(0.42))) * drop(0.42, 0.1)
        put(x, boom, 0.47, 1.0)
        put(x, low(white(0.3), 900) * drop(0.3, 0.06), 0.47, 1.0)
        put(x, band(white(0.16), 900, 5200) * drop(0.16, 0.025), 0.468, 0.75)
        creak = band(white(0.35), 300, 1500) * curve([(0, 0), (0.05, 1), (0.35, 0)], 0.35)
        put(x, creak, 0.62, 0.22)
        put(x, cloth(1.2, 15 + k, 0.02, 0, 1.1, (0.75, 0.12)), 0.6, 0.5)
        out.append(x)
    save('ParachuteOpen', out, level=0.3, fade=0.3)


def folding():
    out = []
    for k in range(2):
        x = blank(1.6)
        sigh = band(pink(1.0), 260, 2200) * curve([(0, 0), (0.12, 1), (0.6, 0.45), (1.0, 0)], 1.0)
        put(x, sigh, 0.0, 0.4)
        put(x, cloth(1.5, 26, 0.014, 0.05, 1.35, (0.8, 0.45), (900, 5200)), 0, 0.5)
        put(x, low(white(0.2), 600) * drop(0.2, 0.05), 0.42, 0.5)
        put(x, band(white(0.05), 1800, 7000) * drop(0.05, 0.008), 1.36, 0.5)
        put(x, ring(0.12, [2350, 3900, 5200], 0.02), 1.37, 0.2)
        out.append(x)
    save('ParachuteFold', out, level=0.2, fade=0.15)


def tearing():
    out = []
    for k in range(2):
        x = blank(1.3)
        grains = np.repeat(rng.uniform(0.2, 1, n(0.62) // 180 + 1), 180)[:n(0.62)]
        rip = band(white(0.62), 1100, 8600) * grains * curve([(0, 0.2), (0.08, 1), (0.45, 0.8), (0.62, 0)], 0.62)
        put(x, rip, 0, 0.9)
        put(x, low(white(0.25), 700) * drop(0.25, 0.05), 0.0, 0.7)
        put(x, cloth(1.2, 22, 0.018, 0.1, 1.1, (1, 0.5)), 0.08, 0.6)
        out.append(x)
    save('ParachuteTear', out, level=0.28, fade=0.2)


def wind():
    length, over = 6.0, 0.8
    total = length + over
    time = t(total)
    gust = 0.72 + 0.16 * np.sin(2 * np.pi * time / length * 2 + 0.7) + 0.12 * np.sin(2 * np.pi * time / length * 5 + 2.1)
    x = band(pink(total), 110, 1500) * gust
    x += band(white(total), 1500, 5200) * gust ** 2 * 0.07
    flutter = 0.5 + 0.5 * np.sin(2 * np.pi * np.cumsum(9.5 + 2.2 * np.sin(2 * np.pi * time / length * 3)) / rate)
    x += band(white(total), 380, 2400) * flutter ** 4 * 0.16
    save('ParachuteWind', seamless(x, over), loop=True, level=0.22)


if __name__ == '__main__':
    makers = {'abre': opening, 'dobra': folding, 'rasga': tearing, 'vento': wind}
    for name in sys.argv[1:] or makers: makers[name]()
