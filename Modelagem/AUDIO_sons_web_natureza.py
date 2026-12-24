from AUDIO_sons_web import *
from AUDIO_sons_web_deserto import splat, wet


@sound('WaveBreak')
def wave_break():
    out = []
    for key, a, b, p in (('fsd_376799', 0.3, 3.4, 1.0), ('fsd_376799', 18.7, 22.0, 1.05), ('fsd_376799', 5.0, 8.2, 1.0)):
        x = high(web(key, a, b, p, 0, 1.2), 70)
        out.append(shape(unit(x), ((0, 0), (0.2, 1), (0.45, 0.8), (1, 0))))
    save('WaveBreak', out, level=0.18, fade=1.0)


@sound('DiveStroke')
def dive_stroke():
    out = []
    for key, a, b in (('fsd_316594', 0.5, 1.35), ('fsd_316579', 0.4, 1.25), ('fsd_316593', 0.25, 1.1)):
        x = low(high(web(key, a, b, 0.62, 0, 0.3), 60), 850, 3)[:n(0.95)]
        out.append(shape(unit(x), ((0, 0), (0.22, 1), (0.5, 0.8), (1, 0))))
    save('DiveStroke', out, level=0.17, fade=0.3)


@sound('SlideWind')
def slide_wind():
    x = power(low(high(web('fsd_162415', 0.3, 3.0, 0.9, 0, 0.4)[:n(2.6)], 170), 1800))
    y = power(high(web('fsd_213037', 5.4, 8.0, 1.0, 0, 0.4)[:n(2.6)], 150))
    save('SlideWind', shape(x * 0.7 + y * 0.5, ((0, 0), (0.08, 1), (0.48, 0.9), (1, 0))), level=0.16, fade=0.6)


@sound('FrogCroak')
def frog_croak():
    out = []
    for k in range(2):
        x = blank(0.62)
        put(x, high(web('fsd_354132', 0.64, 0.88, (0.55, 0.62)[k]), 90), 0, 1.0)
        put(x, web('PigFrog', (0.68, 0.96)[k], (0.88, 1.16)[k], 0.62), 0.05, 0.7)
        put(x, low(web('fsd_334136', (3.58, 24.38)[k], (3.95, 24.75)[k], 0.85), 1400), 0.0, 0.5)
        out.append(drive(unit(x), 1.5))
    save('FrogCroak', out, level=0.25, fade=0.15)


@sound('VenomBite')
def venom_bite():
    out = []
    for k in range(3):
        x = blank(0.44)
        put(x, unit(take('ImpactFlesh', k)), 0, 0.8)
        put(x, splat(k, 0.3, 0.95), 0, 0.6)
        put(x, shape(high(web('fsd_334672', 0.5 + k, 0.95 + k), 2500), ((0, 0), (0.12, 1), (1, 0))), 0.03, 0.35)
        put(x, wet(9.0 + k, 0.3, 1.1), 0.06, 0.35)
        out.append(drive(unit(x), 1.5))
    save('VenomBite', out, level=0.325, fade=0.12)


@sound('VenomBurst')
def venom_burst():
    x = blank(1.8)
    put(x, thud(0.35, 105, 0.06), 0, 0.8)
    put(x, splat(1, 0.7, 0.6), 0, 1.0)
    put(x, unit(take('KillGoo', 0)), 0, 0.5)
    put(x, shape(high(web('fsd_334672', 0.6, 2.3), 1400), ((0, 0.2), (0.06, 1), (0.4, 0.5), (1, 0))), 0.02, 0.6)
    put(x, wet(11.0, 1.1, 0.8), 0.1, 0.55)
    save('VenomBurst', drive(unit(x), 1.6), level=0.29, fade=0.5)
