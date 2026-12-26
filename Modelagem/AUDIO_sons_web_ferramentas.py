from AUDIO_sons_web_lume import *


@sound('GeneratorBigLoop')
def generator_big():
    length = 8.0
    size = length + 0.9
    diesel = power(high(fill(web('fsd_328615', 3, 18, 0.72), size), 30))
    ship = power(high(low(fill(web('fsd_253606', 3, 24, 0.62), size), 2400), 30))
    small = power(fill(web('fsd_367175', 3, 17, 0.62), size))
    x = diesel * 0.9 + ship * 0.6 + small * 0.9 + power(high(fill(web('fsd_328615', 3, 18, 1.0), size), 900)) * 0.22
    x += power(low(diesel, 120)) * 0.35
    x += power(high(fill(take('GeneratorLoop'), size + 5)[:n(size)], 500)) * 0.45
    step = length / 32
    for i in range(int(size / step)): put(x, high(hit('fsd_340493', (0.8, 1.38, 2.0, 2.57)[i % 4], 0.12, 0.7), 500), i * step, 0.35 * A.rng.uniform(0.5, 1))
    save('GeneratorBigLoop', seamless(drive(unit(x), 1.2), 0.9), loop=True, level=0.27)


@sound('GeneratorQuietLoop')
def generator_quiet():
    length = 8.0
    size = length + 0.9
    x = power(low(high(fill(web('fsd_367175', 3, 17, 0.78), size), 50), 420, 3)) * 0.8
    x += power(low(high(fill(web('fsd_413566', 1, 15, 0.9), size), 55), 700)) * 0.7
    save('GeneratorQuietLoop', seamless(unit(x), 0.9), loop=True, level=0.22)


@sound('FuelFill')
def fuel_fill():
    length = 5.0
    size = length + 0.7
    x = power(low(high(fill(web('fsd_211504', 2.2, 6.8, 0.9), size), 170), 4200))
    x += power(low(high(fill(web('fsd_233589', 3, 10, 0.8), size), 100), 1500)) * 0.4
    x += power(low(high(fill(web('fsd_384181', 3, 19, 0.7), size), 200), 3000)) * 0.35
    save('FuelFill', seamless(unit(x), 0.7), loop=True, level=0.2)


@sound('MapMark')
def map_mark():
    out = []
    for k in range(3):
        x = blank(0.34)
        a, b = ((0.12, 0.3), (1.57, 1.73), (0.34, 0.54))[k]
        put(x, rises(high(web('fsd_321134', a, b, 1.15), 250), (0, 0.5), (0.3, 1), (1, 0)), 0.0, 0.8)
        put(x, low(hit('fsd_186374', 1.36, 0.06, 1.9), 2200), 0.115, 0.7)
        put(x, high(hit('fsd_257016', (12.98, 16.45, 18.15)[k], 0.05, 1.1), 150), 0.115, 0.5)
        out.append(x)
    save('MapMark', out, level=0.17, fade=0.08)
