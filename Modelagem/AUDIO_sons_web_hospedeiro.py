from AUDIO_sons_web import *
from AUDIO_sons_web_deserto import wet, splat, ticks, tears
from AUDIO_sons_web_mortos import voice, body, retch, gurgle

moans = 'fsd_337092'
injured = 'fsd_128227'


@sound('HostMoan')
def host_moan():
    out = []
    for k, (key, a, b, p) in enumerate(((moans, 5.05, 6.4, 0.9), (moans, 1.65, 2.8, 0.85), (moans, 11.45, 12.6, 0.88), ('fsd_59560', 6.3, 7.8, 0.95))):
        x = voice(key, a, b, p, 0.15, 0.3, 110, 0.3)
        x = low(x, 3600)
        put(x, wet(3.0 + 1.5 * k, 0.5, 0.85), 0.2, 0.3)
        put(x, ticks(8, 0.06, 0.04, 0.5, 1.0), max(0.1, len(x) / rate - 0.65), 0.22)
        out.append(x[:n(1.8)])
    save('HostMoan', out, level=0.19, fade=0.25)


@sound('HostAggro')
def host_aggro():
    out = []
    for k in range(3):
        x = blank(1.05)
        put(x, shape(high(web('fsd_171942', (3.85, 9.15, 1.45)[k], (4.25, 9.55, 1.8)[k], 0.92), 150), ((0, 0.8), (0.3, 1), (1, 0))), 0, 0.6)
        put(x, shape(voice(('fsd_220289', 'fsd_427972', 'fsd_220293')[k], (0.1, 9.1, 0.1)[k], (0.85, 9.55, 0.9)[k], (0.82, 0.72, 0.85)[k], -0.2, 0.3), ((0, 0.4), (0.3, 1), (1, 0))), 0.22, 1.0)
        put(x, ticks(12, 0.05, 0.03, 0.6, 1.1), 0.25, 0.25)
        put(x, wet(9.0 + k, 0.5, 0.9), 0.3, 0.3)
        out.append(drive(unit(x), 1.9))
    save('HostAggro', out, level=0.27, fade=0.2)


@sound('HostHurt')
def host_hurt():
    out = []
    for a, b in ((2.15, 2.5), (9.8, 10.2), (4.15, 4.5)):
        x = tight(voice(injured, a, b, 0.92, 0.2, 0.2, 100), 0.3, 0.003)[:n(0.42)]
        put(x, wet(4.0 + a * 0.7, 0.2, 1.1), 0.02, 0.3)
        out.append(x)
    save('HostHurt', out, level=0.23, fade=0.12)


@sound('HostDeath')
def host_death():
    out = []
    for k, (key, a, b, p) in enumerate((('fsd_80438', 3.65, 4.4, 0.85), (moans, 10.65, 11.45, 0.8), ('fsd_80438', 7.28, 7.95, 0.8))):
        x = blank(1.65)
        put(x, shape(voice(key, a, b, p, 0.5, 0.2), ((0, 0.9), (0.1, 1), (0.6, 0.5), (1, 0))), 0, 1.0)
        put(x, shape(high(web('fsd_389998', 0.4, 1.5, 1.0), 220), ((0, 0), (0.2, 1), (1, 0))), 0.4, 0.35)
        put(x, body(k, 1.0), 0.85, 0.7)
        put(x, wet(5.0 + 2 * k, 0.5, 0.8), 0.9, 0.35)
        out.append(x)
    save('HostDeath', out, level=0.25, fade=0.25)


@sound('HostBirth')
def host_birth():
    out = []
    for k in range(2):
        x = blank(1.3)
        put(x, wet((9.4, 10.4)[k], 0.65, 0.8), 0, 0.7)
        put(x, shape(high(web('fsd_174627', tears[k + 1], tears[k + 1] + 0.3, 0.7), 110), ((0, 0.3), (0.7, 1), (1, 0.2))), 0.32, 0.8)
        put(x, splat(k, 0.45, 0.65), 0.7, 1.0)
        put(x, high(web('fsd_197447', (3.4, 13.8)[k], (4.0, 14.5)[k], 1.15, -0.4), 300), 0.78, 0.75)
        put(x, wet(11.8, 0.4, 0.9), 0.75, 0.5)
        out.append(drive(unit(x), 1.5))
    save('HostBirth', out, level=0.28, fade=0.15)
