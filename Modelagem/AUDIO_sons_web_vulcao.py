from AUDIO_sons_web import *

quake = 'wc_Earthquake'
slide = 'nps_nri-RockslideYOSE'
mud = 'fsd_260101'
steam = 'fsd_352904'


@sound('VolcanoRumble')
def volcano_rumble():
    length = 24.0
    x = power(low(web(quake, 22, 22 + length, 1.0, 0, 0.01), 260))
    y = power(low(web(quake, 70, 70 + length * 0.7, 0.7, 0, 0.01), 130))
    size = min(len(x), len(y))
    z = x[:size] + 0.8 * y[:size]
    z += 0.35 * power(band(web(slide, 0.6, 9.4, 0.5), 60, 700))[np.arange(size) % n(17.0)] * wander(size / rate, 0.3, 0.7, 0.05)[:size]
    save('VolcanoRumble', seamless(high(drive(unit(z), 1.7), 26), 3.0), loop=True, level=0.27)


@sound('VolcanoRoar')
def volcano_roar():
    length = 19.0
    x = power(high(web(quake, 100, 100 + length, 1.35, 0, 0.01), 40))
    size = len(x)
    x += 0.7 * power(band(brown(size / rate + 0.1), 45, 380))[:size] * wander(size / rate + 0.1, 0.7, 0.6, 0.2)[:size]
    x += 0.32 * power(band(pink(size / rate + 0.1), 380, 2400))[:size] * wander(size / rate + 0.1, 1.4, 0.8, 0.05)[:size]
    for at in np.arange(0.8, size / rate - 3.4, 2.3):
        boom = web('fsd_120954', 0, 3.0, A.rng.uniform(0.6, 0.85), 0, 0.8)
        put(x, boom, at + A.rng.uniform(-0.6, 0.6), A.rng.uniform(1.2, 2.6))
    save('VolcanoRoar', seamless(high(drive(unit(x), 1.6), 30), 2.2), loop=True, level=0.27)


@sound('VolcanoBlast')
def volcano_blast():
    x = stack((web('fsd_108641', 0, None, 0.5, 0, 1.2), 0.0, 1.0), (web('fsd_121371', 0, None, 0.62, 0, 1.0), 0.02, 1.1), (web('wc_Explosions_LS100155', 0, None, 0.6, 0, 1.5), 0.05, 0.8), (web('fsd_182797', 0, None, 0.7, 0, 1.0), 0.3, 0.5), tail=1.0)
    size = len(x)
    tail_ = low(web(quake, 40, 40 + size / rate - 0.6, 1.0, 0, 2.0), 420)
    put(x, tail_ * np.linspace(1, 0, len(tail_)) ** 1.3, 0.5, 0.75)
    put(x, thud(1.6, 46, 0.42), 0.0, 1.2)
    save('VolcanoBlast', shape(drive(unit(x), 1.9), ((0, 1), (0.35, 0.8), (1, 0))), level=0.3, fade=2.0)


@sound('VolcanoBomb')
def volcano_bomb():
    out = []
    for k, key in enumerate(('wc_Explosion_LS100155', 'wc_Explosions_LS100150', 'wc_Explosions_LS100152')):
        x = stack((web(key, 0, 1.6 if k == 0 else 2.6, 0.84 + k * 0.05, 0, 0.5), 0.0, 1.0), (thud(0.7, 72, 0.16), 0.0, 0.9), (web(slide, 1.5 + k * 1.7, 3.4 + k * 1.7, 1.1, 0, 0.7), 0.12, 0.5), tail=0.3)
        out.append(shape(drive(unit(x), 1.5), ((0, 1), (0.5, 0.7), (1, 0))))
    save('VolcanoBomb', out, level=0.28, fade=0.4)


@sound('LavaLoop')
def lava_loop():
    length = 13.0
    x = power(low(web(mud, 3, 3 + length * 0.62, 0.62, 0, 0.01), 1500))
    y = power(low(web(steam, 2, 2 + length * 0.7, 0.7, 0, 0.01), 2200))
    size = min(len(x), len(y))
    z = x[:size] + 0.7 * y[:size] + 0.45 * power(low(brown(size / rate + 0.1), 120))[:size]
    crackle = pieces('nps_yell-YELLMapleFire20160814T08ms', (1.0, 2.2, 3.1, 4.4), 0.22, 0.9)
    z += 0.9 * scatter(size / rate, crackle, 26, settle=5.0, gain=(0.1, 0.5))[:size]
    save('LavaLoop', seamless(unit(z), 1.8), loop=True, level=0.25)
