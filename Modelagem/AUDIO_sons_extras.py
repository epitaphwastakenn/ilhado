import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import thud, click
from AUDIO_sons_mundo import unit, power, snap, wander, embers
from AUDIO_sons_vozes import cut, source, throat, wetness

tub = 'Bathtub_water_splashes'
bones = 'Bones_breaking_wood_fire_ice_crackling'


def piece(name, a, b, pitch=1.0, cutoff=60, share=0.15):
    return tight(unit(high(cut(name, a, b, pitch), cutoff)), share, 0.012)


@sound('WolfHowl')
def wolf_howl():
    m = 'Man_howls_like_wolf'
    out = []
    for a, b, p in ((16.85, 24.4, 1.62), (7.75, 15.5, 1.78), (0.1, 6.4, 1.5)):
        x = unit(high(cut(m, a, b, p), 200))
        x = x * curve([(0, 0.6), (0.4, 1), (len(x) / rate * 0.7, 0.9), (len(x) / rate, 0)], len(x) / rate + 0.001)[:len(x)]
        out.append(room(x, 2.4, 0.4, 2600)[:len(x) + n(1.3)])
    save('WolfHowl', out, level=0.24, fade=1.0)


@sound('ShootBow')
def shoot_bow():
    m = 'Deep_twang_of_loose_bow_string'
    out = []
    for a, p in ((0.42, 1.75), (4.08, 1.85), (6.5, 1.7), (9.22, 1.8)):
        x = blank(0.6)
        put(x, piece(m, a, a + 1.0, p) * 1.0, 0, 0.8)
        put(x, thud(0.16, 140, 0.026), 0, 0.5)
        put(x, unit(band(white(0.3), 900, 5200) * env(0.3, 0.02, 0.02, 0.24)), 0.008, 0.32)
        put(x, snap(1700, 0.004), 0, 0.35)
        out.append(x * curve([(0, 1), (0.2, 0.8), (0.6, 0)], 0.6))
    save('ShootBow', out, level=0.24, fade=0.1)


@sound('Eat')
def eat():
    m = 'Crunching_munching_grinding'
    out = []
    for spots in (((8.0, 8.35), (8.75, 9.05)), ((10.75, 11.15), (9.3, 9.6)), ((5.0, 5.35), (6.85, 7.2)), ((14.4, 14.75), (13.0, 13.3))):
        x = blank(1.0)
        for i, (a, b) in enumerate(spots):
            put(x, unit(low(high(cut(m, a, b, 0.95), 160), 6500)), 0.40 * i, 0.9 - 0.15 * i)
            for k in range(5):
                put(x, snap(A.rng.uniform(700, 2400), 0.004, 0.04), 0.40 * i + A.rng.random() * 0.12, 0.4)
        out.append(x)
    save('Eat', out, level=0.2, fade=0.1)


@sound('BatScreech')
def bat_screech():
    m = 'Shrieking_squeaking'
    out = []
    for a, b, p in ((0.28, 0.9, 1.9), (3.12, 3.55, 1.6), (5.75, 6.62, 2.2)):
        x = piece(m, a, b, p, 700)
        y = blank(0.7)
        put(y, x, 0, 0.9)
        put(y, speed(x, 1.25), len(x) / rate * 0.8, 0.55)
        out.append(room(drive(y, 1.6), 0.5, 0.15, 5000)[:n(1.0)])
    save('BatScreech', out, level=0.2, fade=0.25)


@sound('FoxYelp')
def fox_yelp():
    m = 'Shrieking_squeaking'
    out = []
    for p in (0.95, 1.06, 1.16):
        x = piece(m, 3.12, 3.42, p, 350)
        x = x[:n(0.17)] * env(0.17, 0.008, 0.05, 0.11)[:len(x[:n(0.17)])]
        y = blank(0.72)
        for i, at in enumerate((0.0, 0.19, 0.36)):
            put(y, speed(x, 1 + 0.09 * i), at, [0.8, 1, 0.9][i])
        out.append(y)
    save('FoxYelp', out, level=0.2, fade=0.08)


@sound('WarHorn')
def war_horn():
    m = 'WWS_Signalhorn'
    out = []
    for a, p in ((2.2, 0.52), (6.8, 0.49)):
        x = unit(cut(m, a, a + 1.35, p))
        y = x + unit(speed(x, 0.5)[:len(x)]) * 0.55 + unit(speed(x, 1.007)[:len(x)] if len(speed(x, 1.007)) >= len(x) else np.pad(speed(x, 1.007), (0, len(x) - len(speed(x, 1.007))))) * 0.4
        out.append(room(drive(unit(low(y, 3200)), 1.6), 2.2, 0.35, 1700)[:len(x) + n(1.1)])
    save('WarHorn', out, level=0.3, fade=1.0)


@sound('BoneBreak')
def bone_break():
    out = []
    for a in (8.1, 10.15, 21.4, 24.2):
        x = blank(0.6)
        put(x, piece(bones, a, a + 0.6, 0.8, 200, 0.62), 0, 0.95)
        put(x, thud(0.3, 92, 0.05), 0.0, 0.7)
        put(x, take('ImpactFlesh', len(out)), 0.01, 0.55)
        out.append(x)
    save('BoneBreak', out, level=0.28, fade=0.12)


@sound('FireCrackle')
def fire_crackle():
    length = 14.0
    x = embers(length, 6)
    real = high(source(bones)[n(56.0):n(70.0)], 500)
    x += np.clip(unit(real), -0.6, 0.6) * 0.9
    save('FireCrackle', seamless(x, 1.2), loop=True, level=0.16)


def pour(name, spots, length, level, pitch=(0.8, 1.05), top=9000, sub=0.4, lead=0.14):
    out = []
    for i, a in enumerate(spots):
        x = blank(length)
        p = A.rng.uniform(*pitch)
        put(x, low(piece(tub, a, a + 1.5, p, 120, lead), top), 0, 0.95)
        if sub:
            put(x, thud(0.35, 105, 0.07), 0.01, sub)
        out.append(x * curve([(0, 1), (length * 0.5, 0.9), (length, 0)], length))
    save(name, out, level=level, fade=0.15)


@sound('Splash')
def splash():
    pour('Splash', (3.45, 17.0, 20.8, 41.9), 0.85, 0.22, (0.95, 1.15), 9000, 0.25, 0.5)


@sound('SplashBig')
def splash_big():
    pour('SplashBig', (6.5, 24.8, 30.2, 37.5), 1.7, 0.3, (0.62, 0.74), 8000, 0.8)


@sound('SwimStroke')
def swim_stroke():
    pour('SwimStroke', (12.2, 20.9, 25.0, 30.4, 42.0), 0.75, 0.19, (0.82, 0.98), 5200, 0.0, 0.1)


@sound('DiveIn')
def dive_in():
    pour('DiveIn', (24.8, 37.5), 1.2, 0.26, (0.7, 0.78), 3600, 0.7)


@sound('WaterExit')
def water_exit():
    pour('WaterExit', (6.6, 12.1, 30.2), 1.1, 0.22, (0.9, 1.05), 8000, 0.0)


@sound('Bubbles')
def bubbles():
    m = 'Water_bubbles_chortling'
    save('Bubbles', [low(piece(m, a, a + 1.1, p), 2200) for a, p in ((0.2, 0.8), (3.8, 0.75), (8.2, 0.8), (10.7, 0.72))], level=0.2, fade=0.2)


def veranda(length, shift):
    x = seamless(high(source('Rain_on_a_veranda_and_t')[n(0.3):n(12.7)], 140), 1.2)
    x = np.tile(x, int(np.ceil(length / (len(x) / rate))))[:n(length)]
    return power(np.roll(x, n(shift)))


@sound('RainLoop')
def rain_loop():
    from AUDIO_sons_mundo import drops
    size = len(seamless(np.zeros(n(12.4)), 1.2)) * 2 / rate

    def side(shift):
        extra = 2.0
        bed = power(band(pink(size + extra), 500, 9500)) * 0.22 + power(band(white(size + extra), 3000, 12000)) * 0.16
        near = drops(size + extra, 3600, 1100, 5200, 0.0012, 0.004, 0.30) + drops(size + extra, 700, 500, 1500, 0.004, 0.011, 0.26)
        made = seamless(bed * wander(size + extra, 0.4, 0.14) + near, extra)
        real = veranda(size, shift)[:len(made)]
        return made[:len(real)] + real * 0.5
    save('RainLoop', np.stack([side(0), side(4.7)], 1), loop=True, level=0.2)


@sound('RainRoof')
def rain_roof():
    from AUDIO_sons_mundo import drops
    size = len(seamless(np.zeros(n(12.4)), 1.2)) * 2 / rate

    def side(shift):
        extra = 1.8
        knock = drops(size + extra, 4200, 260, 900, 0.004, 0.012, 0.34) + drops(size + extra, 1800, 900, 2600, 0.0015, 0.004, 0.18)
        made = seamless(knock * wander(size + extra, 0.5, 0.16), extra)
        real = low(np.tile(veranda(size, shift), 2), 2600)[n(size):][:len(made)]
        whole = made[:len(real)] + real * 0.55
        return low(np.tile(whole, 2), 3800)[len(whole):]
    save('RainRoof', np.stack([side(2.1), side(7.3)], 1), loop=True, level=0.19)


@sound('FlamerLoop')
def flamer_loop():
    from AUDIO_sons_armas import roar
    length = 4.6
    torch = power(high(source('WWS_Goldsmithweldingwithablowtorch')[n(30.0):n(30.0 + length)], 500))
    save('FlamerLoop', seamless(roar(length) + torch * 0.16, 0.6), loop=True, level=0.24)


@sound('HornLoop')
def horn_loop():
    x = unit(source('WWS_CarPrinzNSU1200C8211horn')[n(2.98):n(3.52)])
    best = min(range(n(0.14), n(0.2)), key=lambda k: float(np.abs(x[:n(0.03)] - x[len(x) - k:len(x) - k + n(0.03)]).sum()))
    save('HornLoop', seamless(x, best / rate, True), loop=True, level=0.27)
