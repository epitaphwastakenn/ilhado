import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import thud, click, roar
from AUDIO_sons_mundo import unit, power, snap, wander, engine, exhaust, mechanics, rotor, gale
from AUDIO_sons_vozes import cut, source, throat, wetness


def rumbling(x, amount=0.35):
    return unit(x) + unit(low(x, 160)) * amount


@sound('CarHorn')
def car_horn():
    m = 'WWS_CarPrinzNSU1200C8211horn'
    save('CarHorn', [tight(x) for x in (cut(m, 2.8, 3.62), cut(m, 13.92, 14.42), cut(m, 1.42, 2.12))], level=0.28, fade=0.05)


@sound('Siren')
def siren():
    x = source('WWS_Handcranksiren')
    rise = x[n(0.5):n(8.5)].copy()
    fall = x[n(51.0):n(63.0)].copy()
    k = n(0.8)
    s = np.sqrt(np.linspace(0, 1, k))
    rise *= loud(fall[:n(2)]) / loud(rise[-n(2):])
    y = np.concatenate([rise[:-k], rise[-k:] * s[::-1] + fall[:k] * s, fall[k:]])
    y = low(high(y, 150), 3800)
    save('Siren', room(y, 2.4, 0.4, 1800)[:len(y) + n(1.0)], level=0.24, fade=3.0)


@sound('EngineStart')
def engine_start():
    m = 'WWS_VolkswagenBeetle8211engine'
    first = rumbling(source(m)[n(0.25):n(2.75)], 0.3)
    v = 'WWS_FSRTarpan239Dvanstarting'
    second = rumbling(source(v)[n(0.35):n(3.0)], 0.3)
    second[n(0.6):] *= 1.0
    save('EngineStart', [first, second], level=0.26, fade=0.5)


@sound('EngineIdle')
def engine_idle():
    x = rumbling(source('WWS_VolkswagenBeetle8211engine')[n(18.9):n(23.6)], 0.5)
    save('EngineIdle', seamless(x, 0.7), loop=True, level=0.22)


@sound('EngineDrive')
def engine_drive():
    rpm = 2500
    period = 120 / rpm
    length = period * 63
    overlap = period * 9
    size = n(length + overlap)
    x = exhaust(engine(rpm, length + overlap, 1.0), 2.3)
    x = low(x, 3200) + mechanics(rpm, length + overlap, 0.05)
    x = unit(seamless(x, overlap, True))
    real = speed(source('WWS_VolkswagenBeetle8211engine')[n(44.6):n(53.4)], 2.35)
    real = seamless(real[:size], overlap)
    save('EngineDrive', x[:len(real)] * 0.72 + unit(high(real, 110)) * 0.6, loop=True, level=0.25)


@sound('RotorLoop')
def rotor_loop():
    beats = 48
    pace = 11.5
    length = beats / pace
    over = 6 / pace
    x = rotor(length + over, np.full(n(length + over), pace), 1.0)
    x = seamless(drive(x * 0.45, 1.4), over, True)
    real = seamless(high(source('Helicopter_over_a_lake')[n(10.0):n(10.0 + length + over)], 260), over)
    beat = np.arange(len(x)) / rate * pace % 1
    real = power(real) * (0.6 + 0.8 * np.exp(-beat * 5))[:len(real)]
    save('RotorLoop', unit(x) + unit(real) * 0.42, loop=True, level=0.27)


@sound('PlayerHurt')
def player_hurt():
    m = 'Male_pain_grunts'
    spots = ((1.6, 2.2), (2.78, 3.3), (3.95, 4.36), (4.97, 5.47), (8.82, 9.45), (23.54, 24.15), (27.45, 27.93))
    save('PlayerHurt', [tight(unit(high(cut(m, a, b), 80)), 0.35, 0.02) for a, b in spots], level=0.26, fade=0.08)


@sound('PlayerDeath')
def player_death():
    m = 'Male_pain_grunts'
    out = []
    for a, b, bend in ((5.98, 7.08, 0.25), (15.88, 16.92, 0.3), (24.68, 25.55, 0.3)):
        x = high(cut(m, a, b, 0.96, bend), 80)
        x = tight(x, 0.3, 0.02)
        y = np.pad(unit(x), (0, n(0.5)))
        put(y, thud(0.45, 72, 0.08), len(x) / rate + 0.02, 0.7)
        cloth = band(white(0.3), 300, 2200) * env(0.3, 0.01, 0.04, 0.24)
        put(y, unit(cloth), len(x) / rate + 0.02, 0.22)
        out.append(y)
    save('PlayerDeath', out, level=0.26, fade=0.15)


@sound('BlizzardLoop')
def blizzard():
    def side(at):
        real = power(low(high(source('Howling_wind')[n(at):n(at + 24)], 180), 6000))
        return gale(24.0, ((330, 0.6, 0.16), (1050, 0.5, 0.07)), 520, 0.17, 0.42) + real * 0.42
    save('BlizzardLoop', seamless(np.stack([side(29.0), side(62.0)], 1), 2.5), loop=True, level=0.2)


slime = 'Slimy_gurgling_and_retc'


@sound('KillGoo')
def kill_goo():
    out = []
    for i, (a, b) in enumerate(((0.6, 1.3), (8.08, 8.8), (9.75, 10.5), (16.97, 17.7))):
        x = blank(0.85)
        put(x, tight(unit(cut(slime, a, b, 0.8)), 0.25), 0, 0.85)
        put(x, sweep((85 + 380 * np.exp(-t(0.25) / 0.035)) * (1 + 0.08 * i)) * drop(0.25, 0.055), 0, 0.5)
        splat = low(white(0.22), 2600) * env(0.22, 0.003, 0.02, 0.19, 2.4)
        put(x, unit(splat), 0.004, 0.5)
        out.append(x)
    save('KillGoo', out, level=0.26, fade=0.18)


@sound('Spit')
def spit():
    out = []
    for a, b in ((0.22, 0.47), (11.8, 12.2), (15.6, 15.95), (12.76, 12.96)):
        y = tight(unit(cut(slime, a, b, 1.1)), 0.3)
        air = unit(band(white(0.12), 800, 5000) * env(0.12, 0.01, 0.01, 0.1))
        out.append(put(np.pad(y, (0, n(0.05))), air, 0, 0.35))
    save('Spit', out, level=0.24, fade=0.06)


@sound('StepHop')
def step_hop():
    out = []
    for i, (a, b) in enumerate(((5.36, 5.62), (12.0, 12.2), (15.8, 16.05), (4.3, 4.55))):
        x = blank(0.28)
        put(x, sweep(150 + 200 * np.exp(-t(0.2) / 0.03)) * drop(0.2, 0.04), 0, 0.55)
        put(x, tight(unit(cut(slime, a, b, 1.05 + 0.04 * i)), 0.3), 0, 0.6)
        out.append(x)
    save('StepHop', out, level=0.2, fade=0.07)


def body(x, r):
    k = sosfilt(butter(2, 150, 'high', fs=r, output='sos'), x)
    w = int(r * 0.05)
    if len(k) < w * 2:
        return np.sqrt((k ** 2).mean())
    return np.percentile(np.sqrt(np.convolve(k ** 2, np.ones(w) / w, 'valid')), 95)


@sound('Nivelar')
def level_steps():
    goals = dict(Footstep=-20, StepWood=-19, StepHard=-18, StepGravel=-18.5, StepMetal=-18.5, StepWater=-18.5, StepPaw=-20.5, ImpactStone=-17, ImpactDirt=-15, ImpactWood=-13.5, HammerHit=-14.5, MineRock=-15.5)
    for name, goal in goals.items():
        for path in sorted(glob.glob(os.path.join(bank, name, '*.wav'))):
            x, r = sf.read(path)
            if x.ndim > 1:
                x = x.mean(1)
            x = sosfilt(butter(4, 110 if name == 'StepWood' else 60, 'high', fs=r, output='sos'), x)
            for i in range(6):
                x = x * 10 ** (goal / 20) / body(x, r)
                top = np.abs(x).max()
                if top > 0.93:
                    x = np.tanh(x / 0.93) * 0.93 if top < 1.8 else x * 0.93 / top
            sf.write(path, x, r, subtype='PCM_16')
        print(name)


def bolt(a, b, ratio, top, crack):
    x = source('Storm_thunderbolts')[n(a):n(b)].copy()
    x = speed(x, ratio)
    x = unit(low(high(x, 28), top)) + unit(low(x, 130)) * 0.8
    if crack:
        head = unit(high(white(0.16), 700) * drop(0.16, 0.022))
        put(x, head, 0.0, 0.55)
        put(x, thud(0.9, 46, 0.24), 0.02, 0.8)
    k = n(0.02 if crack else 0.5)
    x[:k] *= np.linspace(0, 1, k)
    return drive(unit(x), 2.2)


@sound('ThunderNear')
def thunder_near():
    save('ThunderNear', [bolt(6.15, 14.5, 1.0, 9000, True), bolt(67.55, 76.5, 1.0, 9000, True), bolt(67.55, 74.0, 0.86, 7000, True)], level=0.4, peak=0.84, fade=3.0)
    save('Thunder', [bolt(6.15, 12.5, 0.94, 9000, True), bolt(67.55, 74.5, 1.06, 9000, True)], level=0.4, peak=0.84, fade=2.5)


@sound('ThunderFar')
def thunder_far():
    save('ThunderFar', [bolt(34.2, 44.5, 0.85, 700, False), bolt(52.3, 61.5, 0.8, 600, False), bolt(8.5, 17.5, 0.8, 500, False)], level=0.3, peak=0.84, fade=3.5)


@sound('EngineStop')
def engine_stop():
    x = source('255126_ylearkisto_henkiloauto_tulo_asfaltilla_a_car_approaching_stopping_shutting_down_lada_1500_combi_a_1981_model')[n(26.5):n(28.2)]
    save('EngineStop', rumbling(x, 0.4), level=0.23, fade=0.35)
