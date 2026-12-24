from AUDIO_sons_web import *
from AUDIO_sons_web_deserto import wet, splat, shell, tears
from AUDIO_sons_web_toupeira import blocks
from AUDIO_sons_web_tundra import chest, grizzly, teeth

beastly = 'fsd_218893'
angry = 'fsd_218895'
bones = ('fsd_403642', 'fsd_403643', 'fsd_403644', 'fsd_403645', 'fsd_403646')


def voice(key, a, b, pitch=1.0, bend=0.0, hold=0.35, floor=75, fade=0.12):
    x = even(high(web(key, a, b, pitch, bend, 0.03), floor), hold)
    k = min(n(fade), len(x) // 3)
    x[-k:] *= np.linspace(1, 0, k)
    return unit(x)


def bite(k, pitch=1.0):
    return high(hit(grizzly, teeth[k % 5], 0.09, pitch, 0.4), 350)


def snapbone(k, pitch=1.0):
    return web(bones[k % 5], 0.02, (0.55, 0.62, 0.44, 0.42, 0.76)[k % 5], pitch)


def body(k=0, pitch=1.0):
    x = blank(0.8)
    put(x, hit('fsd_346693', falls[k % len(falls)], 0.6, pitch), 0, 1.0)
    put(x, thud(0.4, 72 * pitch, 0.08), 0, 0.6)
    put(x, low(hit('fsd_93959', blocks[k + 1], 0.35, 0.6 * pitch), 500), 0, 0.4)
    return x


falls = (0.86, 0.8, 0.86)


@sound('ZombieIdle')
def zombie_idle():
    out = []
    for k, (key, a, b, p, bend) in enumerate((('fsd_196718', 0.2, 2.0, 0.98, 0.1), ('fsd_196723', 0.35, 1.95, 0.95, 0.15), ('fsd_315845', 1.5, 2.75, 0.95, 0.1), ('fsd_169843', 1.25, 2.6, 0.9, 0.0), ('fsd_196723', 2.0, 3.3, 0.88, 0.2), ('fsd_426229', 4.3, 5.4, 0.8, 0.0))):
        x = low(voice(key, a, b, p, bend, 0.3, 80, 0.35), 3800)
        breath = high(web('fsd_426229', (1.6, 7.0, 4.35, 1.6, 7.0, 5.85)[k], (2.6, 8.0, 5.4, 2.6, 8.0, 6.85)[k], 0.85, 0, 0.3), 250)
        x = stack((shape(x, ((0, 0), (0.12, 1), (0.7, 0.8), (1, 0))), 0, 1.0), (shape(unit(breath), ((0, 0), (0.3, 1), (1, 0))), 0.1, 0.35))
        for j in range(3): put(x, high(hit('fsd_162892', (0.55, 2.8, 4.45, 7.9, 9.35, 10.75)[(k + j * 2) % 6], 0.12, 0.8), 200), 0.2 + 0.35 * j, 0.14)
        out.append(x[:n(2.2)])
    save('ZombieIdle', out, level=0.2, fade=0.3)


@sound('ZombieAggro')
def zombie_aggro():
    out = []
    for k, (key, a, b, p) in enumerate(((beastly, 3.5, 4.25, 0.85), (beastly, 5.95, 6.75, 0.88), (beastly, 7.68, 9.0, 1.1), ('fsd_251279', 0.5, 1.9, 1.25), (beastly, 0.02, 0.75, 0.72))):
        x = voice(key, a, b, p, -0.3, 0.45)
        y = voice('fsd_196721', 1.4, 1.4 + len(x) / rate * 0.95, 1.0, -0.35)[:len(x)]
        x = stack((x, 0, 1.0), (y, 0, 0.45))
        out.append(drive(shape(chest(x, 0.25), ((0, 0.35), (0.15, 0.8), (0.7, 1), (1, 0))), 1.8)[:n(1.3)])
    save('ZombieAggro', out, level=0.26, fade=0.18)


@sound('ZombieAttack')
def zombie_attack():
    out = []
    for k, (key, a, b, p) in enumerate(((beastly, 1.85, 2.2, 0.85), (beastly, 10.95, 11.25, 0.85), (angry, 2.62, 3.0, 0.82), (angry, 5.75, 6.1, 0.8), (beastly, 13.2, 13.55, 0.88))):
        x = blank(0.6)
        put(x, tight(voice(key, a, b, p, 0.15, 0.2), 0.3, 0.003), 0, 1.0)
        put(x, bite(k, 0.95), 0.2, 0.6)
        put(x, wet(2.0 + k, 0.2, 0.9, 200), 0.05, 0.2)
        out.append(drive(unit(x), 1.6))
    save('ZombieAttack', out, level=0.27, fade=0.1)


@sound('ZombieHurt')
def zombie_hurt():
    out = []
    for key, a, b, p in ((angry, 8.32, 8.62, 0.92), (angry, 4.2, 4.5, 0.95), (beastly, 15.4, 15.75, 1.0), (angry, 6.95, 7.25, 0.9), (beastly, 17.5, 17.85, 1.05)):
        out.append(tight(drive(voice(key, a, b, p, 0.3, 0.2), 1.5), 0.3, 0.003)[:n(0.36)])
    save('ZombieHurt', out, level=0.23, fade=0.1)


@sound('ZombieDeath')
def zombie_death():
    out = []
    for k, (key, a, b, p) in enumerate(((beastly, 7.7, 9.0, 0.95), ('fsd_80438', 3.65, 4.35, 0.68), ('fsd_196718', 0.2, 1.6, 0.85), ('fsd_80438', 1.8, 2.5, 0.66))):
        x = blank(1.75)
        put(x, shape(voice(key, a, b, p, 0.6, 0.2)[:n(1.2)], ((0, 0.8), (0.08, 1), (0.5, 0.5), (1, 0))), 0, 1.0)
        put(x, shape(high(web('fsd_389998', 0.4, 1.7, 0.9), 200), ((0, 0), (0.2, 1), (1, 0))), 0.25, 0.35)
        put(x, body(k, (0.95, 0.88, 1.0, 0.92)[k]), 0.6, 0.75)
        out.append(x)
    save('ZombieDeath', out, level=0.26, fade=0.3)


retch = 'fsd_157835'
woman = 'fsd_384213'
catfight = 'fsd_45199'
belch = 'fsd_334136'
rumble = 'fsd_189313'


def gurgle(a, length, pitch=0.8):
    return shape(low(high(web('fsd_233589', a, a + length * pitch, pitch, 0, 0.05), 80), 2600), ((0, 0.5), (0.1, 1), (0.85, 0.9), (1, 0)))


def cloth(length, k=0):
    return shape(low(high(web('fsd_174627', tears[k % 3], tears[k % 3] + 0.3, 0.3)[:n(length)], 90), 1800), ((0, 0), (0.3, 1), (1, 0)))


@sound('ZombieRise')
def zombie_rise():
    out = []
    for k, (a, b, p) in enumerate(((1.0, 2.25, 0.88), (3.35, 4.1, 0.72), (10.35, 11.25, 0.8))):
        x = blank(1.75)
        put(x, snapbone(k, 0.8), 0.0, 0.6)
        put(x, shape(even(high(web(retch, a, b, p, -0.25, 0.1), 160), 0.5), ((0, 0.2), (0.35, 1), (0.85, 0.9), (1, 0))), 0.12, 1.0)
        put(x, cloth(0.7, k), 0.25, 0.4)
        put(x, snapbone(k + 2, 0.9), 0.75, 0.55)
        put(x, voice(beastly, 7.7, 8.6, 0.85, -0.2, 0.3), 1.0, 0.45)
        out.append(x)
    save('ZombieRise', out, level=0.27, fade=0.3)


@sound('ZombieMutate')
def zombie_mutate():
    out = []
    for k in range(2):
        x = blank(1.35)
        for i in range(4): put(x, snapbone(i + k, 0.7 + 0.08 * i), 0.0 + 0.11 * i, 0.7)
        put(x, shape(high(web('fsd_174627', tears[k], tears[k] + 0.4, 0.7), 100), ((0, 0.4), (0.7, 1), (1, 0.1))), 0.1, 0.55)
        put(x, splat(k * 2, 0.6, 0.6), 0.5, 1.0)
        put(x, thud(0.3, 90, 0.05), 0.5, 0.6)
        put(x, gurgle((11.4, 10.6)[k], 0.7, 0.7), 0.52, 0.6)
        put(x, shape(voice(beastly, (7.68, 3.5)[k], (8.9, 4.25)[k], (0.95, 0.7)[k], -0.3, 0.4), ((0, 0.2), (0.4, 1), (1, 0))), 0.05, 0.6)
        out.append(drive(unit(x), 1.6))
    save('ZombieMutate', out, level=0.31, fade=0.25)


@sound('RipperIdle')
def ripper_idle():
    out = []
    for k in range(4):
        x = blank((0.75, 1.0, 1.15, 0.85)[k])
        put(x, shape(high(web('fsd_172230', (9.05, 10.45, 12.1, 14.0)[k], (9.4, 10.8, 12.45, 14.4)[k], 1.35), 200), ((0, 0.6), (0.2, 1), (1, 0))), 0, 0.8)
        put(x, high(web('fsd_395397', (8.0, 10.05, 14.05, 18.0)[k], (8.35, 10.35, 14.35, 18.4)[k], 1.15), 400), 0.3, 0.5)
        for i in range(4): put(x, bite(i + k, 1.25), 0.22 + (0.07 + 0.02 * k) * i, 0.35)
        put(x, shape(high(web('fsd_377337', (13.8, 14.4, 13.8, 14.4)[k], (14.15, 14.85, 14.15, 14.85)[k], 1.2), 250), ((0, 0), (0.2, 1), (1, 0))), 0.42, 0.45)
        out.append(x)
    save('RipperIdle', out, level=0.19, fade=0.15)


@sound('RipperShriek')
def ripper_shriek():
    out = []
    for k, (key, a, b, p) in enumerate(((woman, 0.68, 1.12, 0.92), (catfight, 0.38, 1.1, 1.05), (woman, 17.45, 18.05, 1.0), ('fsd_220293', 0.12, 1.0, 1.32))):
        x = tight(high(web(key, a, b, p, 0.2, 0.05), 380), 0.35, 0.003)[:n(0.8)]
        y = tight(high(web('fsd_197447', (5.05, 15.7, 8.6, 19.45)[k], (6.0, 16.6, 9.6, 20.5)[k], 1.1, 0.25), 400), 0.25, 0.002)[:n(0.7)]
        z = stack((even(x, 0.4), 0, 1.0), (unit(y), 0, 0.65))
        out.append(shape(drive(unit(z), 2.6), ((0, 1), (0.5, 0.9), (1, 0))))
    save('RipperShriek', out, level=0.29, fade=0.15)


@sound('RipperAttack')
def ripper_attack():
    out = []
    for k in range(4):
        x = blank(0.46)
        put(x, tight(high(web('fsd_332975', (2.95, 8.5, 11.85, 13.5)[k], (3.3, 8.9, 12.15, 13.85)[k], 0.85), 250), 0.35, 0.003), 0, 0.8)
        put(x, tight(voice(angry, (11.1, 12.45, 8.3, 9.65)[k], (11.45, 12.75, 8.6, 9.95)[k], 1.25, 0.2, 0.2, 200), 0.3, 0.003), 0, 0.8)
        put(x, high(web('fsd_174627', tears[k % 3] + 0.05, tears[k % 3] + 0.2, 1.0), 300), 0.05, 0.6)
        put(x, unit(take('ImpactFlesh', k)), 0.06, 0.35)
        out.append(drive(unit(x), 1.7))
    save('RipperAttack', out, level=0.26, fade=0.1)


@sound('RipperHurt')
def ripper_hurt():
    out = []
    for key, a, b, p in ((woman, 11.95, 12.3, 1.0), (catfight, 1.95, 2.25, 0.95), ('fsd_319104', 3.95, 4.2, 1.45), (woman, 23.0, 23.35, 1.1)):
        out.append(tight(drive(high(web(key, a, b, p, 0.5, 0.08), 330), 2.0), 0.3, 0.003)[:n(0.3)])
    save('RipperHurt', out, level=0.22, fade=0.08)


@sound('RipperDeath')
def ripper_death():
    out = []
    for k, (key, a, b, p) in enumerate((('fsd_220293', 0.1, 1.3, 1.25), (woman, 4.75, 5.8, 1.0), (catfight, 0.4, 1.15, 0.85))):
        x = blank(1.4)
        y = shape(even(high(web(key, a, b, p, 1.0, 0.1), 250), 0.3)[:n(1.0)], ((0, 0.9), (0.1, 1), (0.55, 0.6), (0.8, 0.2), (1, 0)))
        put(x, drive(unit(y), 1.8), 0, 1.0)
        put(x, shape(high(web('fsd_172230', 10.45, 10.95, 1.0), 180), ((0, 0.4), (0.3, 1), (1, 0))), 0.55, 0.45)
        put(x, body(k, 1.2), 0.72, 0.55)
        out.append(x)
    save('RipperDeath', out, level=0.26, fade=0.2)


@sound('BloaterIdle')
def bloater_idle():
    out = []
    for k in range(4):
        x = blank((1.6, 1.8, 1.4, 1.7)[k])
        put(x, low(web(('fsd_426954', 'fsd_217432')[k % 2], (0.05, 0.24, 1.0, 0.24)[k], (0.75, 0.62, 1.28, 0.62)[k], (0.6, 0.45, 0.45, 0.55)[k]), 1200), 0.0, 0.9)
        put(x, gurgle((3.0, 5.0, 7.0, 8.5)[k], 0.9, 0.55), 0.35, 0.45)
        put(x, low(shape(web('fsd_426229', (1.6, 4.35, 7.05, 1.6)[k], (2.5, 5.3, 8.0, 2.5)[k], 0.65), ((0, 0), (0.3, 1), (1, 0))), 1800), 0.15, 0.6)
        out.append(x)
    save('BloaterIdle', out, level=0.22, fade=0.3)


@sound('BloaterAggro')
def bloater_aggro():
    out = []
    for k, (key, a, b, p) in enumerate(((belch, 9.42, 10.1, 0.62), (belch, 25.95, 26.7, 0.66), (rumble, 4.55, 5.6, 0.85))):
        x = voice(key, a, b, p, 0.1, 0.4, 45)
        y = voice(beastly, (7.7, 5.95, 3.5)[k], (8.8, 6.75, 4.25)[k], 0.62, -0.2, 0.4, 45)
        out.append(drive(chest(stack((x, 0, 1.0), (shape(y, ((0, 0), (0.4, 1), (1, 0))), 0.15, 0.7)), 0.4)[:n(1.35)], 1.6))
    save('BloaterAggro', out, level=0.29, fade=0.25)


@sound('BloaterAttack')
def bloater_attack():
    out = []
    for k, (key, a, b, p) in enumerate(((beastly, 0.02, 0.4, 0.62), (belch, 3.58, 3.95, 0.7), (beastly, 10.95, 11.25, 0.6))):
        x = blank(0.6)
        put(x, tight(voice(key, a, b, p, 0.2, 0.2, 45), 0.3, 0.003), 0, 1.0)
        put(x, gurgle(9.0 + k, 0.25, 0.7), 0.04, 0.3)
        out.append(drive(chest(x, 0.4), 1.6))
    save('BloaterAttack', out, level=0.28, fade=0.12)


@sound('BloaterPuff')
def bloater_puff():
    out = []
    for k in range(3):
        length = 1.05
        air = even(ramped(high(web(retch, (1.0, 3.35, 10.4)[k], (2.0, 4.05, 11.2)[k]), 110), ((0, 0.5), (1, 0.85)), length), 0.6)
        x = unit(air) * np.linspace(0.08, 1, n(length)) ** 1.2
        x += gurgle((9.5, 10.5, 11.2)[k], length + 0.05, 0.8)[:n(length)] * np.linspace(0.05, 0.6, n(length))
        x += unit(low(ramped(web('fsd_426954', 0.1, 0.7), ((0, 0.5), (1, 1.1)), length), 700)) * np.linspace(0.1, 0.5, n(length))
        x[-n(0.02):] *= np.linspace(1, 0, n(0.02))
        out.append(drive(unit(x), 1.4))
    save('BloaterPuff', out, level=0.28, fade=0.02)


@sound('BloaterSpit')
def bloater_spit():
    out = []
    for k, (a, b, p) in enumerate(((6.05, 6.5, 0.75), (17.7, 18.1, 0.7), (12.85, 13.2, 0.72))):
        x = blank(0.68)
        put(x, tight(voice(retch, a, b, p, 0.3, 0.3, 60), 0.35, 0.003), 0, 1.0)
        put(x, voice(belch, 24.4, 24.8, 0.7, 0.3, 0.3, 50), 0, 0.5)
        put(x, shape(high(web('fsd_223968', (2.9, 5.1, 7.18)[k], (3.4, 5.6, 7.7)[k], 0.9), 200), ((0, 0.4), (0.2, 1), (1, 0))), 0.05, 0.5)
        put(x, gurgle(11.0 + 0.4 * k, 0.4, 0.9), 0.08, 0.45)
        out.append(drive(unit(x), 1.7))
    save('BloaterSpit', out, level=0.29, fade=0.15)


@sound('AcidSplat')
def acid_splat():
    out = []
    for k in range(3):
        x = blank(1.2)
        put(x, splat(k, 0.5, 0.6), 0, 1.0)
        put(x, shape(high(web('fsd_223968', (2.88, 5.12, 7.2)[k], (3.6, 5.8, 7.9)[k], 0.75), 120), ((0, 1), (1, 0))), 0, 0.6)
        put(x, shape(high(web('fsd_334672', 0.4 + k, 1.6 + k), 1200), ((0, 0), (0.2, 1), (0.5, 0.6), (1, 0))), 0.05, 0.38)
        put(x, gurgle(8.0 + k, 0.5, 0.7), 0.15, 0.35)
        out.append(x)
    save('AcidSplat', out, level=0.25, fade=0.35)


@sound('BloaterSwell')
def bloater_swell():
    out = []
    length = 1.38
    rise = np.linspace(0, 1, n(length))
    for k in range(2):
        boil = unit(ramped(high(web('fsd_233589', 8.0 + k, 12.5), 90), ((0, 0.55), (1, 1.9)), length))
        gut = unit(low(ramped(web(rumble, 4.55, 5.6), ((0, 0.5), (0.6, 0.8), (1, 1.5)), length), 1500))
        skin = unit(high(ramped(web('fsd_330247', 0.4, 1.25), ((0, 0.5), (1, 1.6)), length), 300))
        cry = unit(ramped(web(beastly, 7.7, 8.9), ((0, 0.5), (1, 1.35)), length))
        x = boil * (0.3 + 0.9 * rise ** 1.4) + gut * (0.5 + 0.4 * rise) + skin * 0.5 * rise ** 1.5 + cry * 0.7 * rise
        x *= 0.3 + 0.7 * rise
        out.append(drive(unit(x), 1.9))
    save('BloaterSwell', out, level=0.31, fade=0.015)


@sound('BloaterBurst')
def bloater_burst():
    out = []
    chunks = [splat(i, 0.3, 0.9) for i in range(4)] + pieces('fsd_162892', (0.55, 1.4, 2.8, 4.45, 7.9), 0.15, 0.8, 90)
    for k in range(3):
        x = blank(1.8)
        put(x, unit(tight(web('fsd_108641', 0.08, 0.9, (0.95, 0.85, 1.05)[k], 0, 0.5), 0.3, 0.001)), 0, 0.75)
        put(x, thud(0.5, (62, 56, 68)[k], 0.1), 0, 0.9)
        put(x, splat(k, 0.8, 0.45), 0, 1.0)
        put(x, unit(take('KillGoo', k)), 0, 0.5)
        put(x, shape(high(web('fsd_223968', (0.05, 2.75, 7.2)[k], (1.2, 4.0, 8.4)[k], 0.75), 80), ((0, 1), (1, 0))), 0.02, 0.7)
        put(x, gurgle(11.0 + 0.3 * k, 0.8, 0.6), 0.1, 0.55)
        x += scatter(1.8, chunks, 13, 0.45, (0.7, 1.2), (0.15, 0.45), 0.25)
        out.append(shape(drive(unit(x), 1.9), ((0, 1), (0.6, 0.6), (1, 0))))
    save('BloaterBurst', out, level=0.38, fade=0.4)


@sound('BloaterHurt')
def bloater_hurt():
    out = []
    for key, a, b, p in ((angry, 1.2, 1.6, 0.62), (angry, 13.55, 13.95, 0.65), (rumble, 7.95, 8.35, 0.85), (belch, 5.38, 5.7, 0.75)):
        out.append(low(tight(drive(voice(key, a, b, p, 0.25, 0.3, 50), 1.6), 0.3, 0.003), 2200)[:n(0.52)])
    save('BloaterHurt', out, level=0.25, fade=0.15)


@sound('BruteChange')
def brute_change():
    out = []
    for k in range(2):
        x = blank(2.4)
        for i in range(6): put(x, snapbone(i + k, 0.55 + 0.04 * i), 0.02 + 0.15 * i, 0.6 + 0.06 * i)
        put(x, shape(high(web('fsd_174627', 24.1 + 0.05 * k, 24.65, 0.5), 70), ((0, 0.2), (0.7, 1), (1, 0))), 0.55, 0.9)
        put(x, splat(k + 1, 0.8, 0.45), 0.92, 1.0)
        put(x, gurgle(11.0 + k * 0.4, 0.9, 0.55), 0.92, 0.6)
        roar_ = voice('fsd_35142', (3.3, 10.7)[k], (4.9, 12.2)[k], 0.9, 0.2, 0.4, 45)
        put(x, shape(chest(roar_, 0.6), ((0, 0.2), (0.2, 1), (1, 0))), 0.75, 1.1)
        put(x, voice('fsd_223978', 7.1, 8.4, 0.65, 0.2, 0.4, 60), 0.85, 0.6)
        out.append(drive(unit(x), 1.8))
    save('BruteChange', out, level=0.35, fade=0.4)


def lash(k, pitch):
    x = blank(0.7)
    whip = web('Whip_sound', 0.02, 0.7, pitch)
    crack = int(np.argmax(np.abs(whip)))
    return whip, crack


@sound('BruteLash')
def brute_lash():
    out = []
    for k in range(3):
        x = blank(0.75)
        whip, crack = lash(k, (0.62, 0.7, 0.56)[k])
        put(x, unit(take('Whoosh', 0)) if k == 0 else unit(speed(take('Whoosh', 0), 0.8 + 0.1 * k)), 0.08, 0.5)
        at = 0.35 - crack / rate
        put(x, whip[max(0, -n(at)):], max(0, at), 1.0)
        put(x, splat(k, 0.3, 0.8), 0.352, 0.7)
        put(x, thud(0.2, 110, 0.03), 0.35, 0.5)
        out.append(drive(unit(x), 1.5))
    save('BruteLash', out, level=0.3, fade=0.15)


@sound('HostLash')
def host_lash():
    out = []
    for k in range(3):
        x = blank(0.62)
        whip, crack = lash(k, (0.9, 0.8, 1.0)[k])
        at = 0.03 - crack / rate
        put(x, whip[max(0, -n(at)):], max(0, at), 1.0)
        put(x, splat(k + 1, 0.3, 1.0), 0.032, 0.55)
        put(x, thud(0.14, 190, 0.025), 0.03, 0.4)
        out.append(x)
    save('HostLash', out, level=0.29, fade=0.15)
