import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import thud, click
from AUDIO_sons_mundo import unit, power, snap, wander
from AUDIO_sons_vozes import cut, throat, wetness, layered, beast

squeal = 'Shrieking_squeaking'
growl = 'Monster_growls'
wet = 'Slimy_gurgling_and_retc'


def fit(x, length):
    x = x[:n(length)]
    return np.pad(x, (0, n(length) - len(x)))


def modulated(x, freq, depth=0.7):
    time = np.arange(len(x)) / rate
    return x * (1 - depth + depth * np.sin(2 * np.pi * freq * time + A.rng.random() * 6.28))


def comb(x, freq, amount=0.55, turns=5):
    out = x.copy()
    gap = max(1, int(rate / freq))
    for k in range(1, turns + 1):
        if gap * k < len(x): out[gap * k:] += x[:-gap * k] * amount ** k
    return out


def tick(freq, tau=0.006, length=0.045):
    x = ring(length, [freq, freq * 1.52, freq * 2.37], tau, [1, 0.6, 0.35], 0.0003)
    return unit(x + band(white(length), freq * 0.7, min(15000, freq * 3)) * drop(length, tau * 0.5) * 0.5)


def trill(length, start, end, first, last, tau=0.007, swell=(0.3, 1.0)):
    x = blank(length)
    at = 0.01
    while at < length - 0.05:
        s = at / length
        put(x, tick((start + (end - start) * s) * A.rng.uniform(0.95, 1.05), tau), at, (swell[0] + (swell[1] - swell[0]) * s) * A.rng.uniform(0.7, 1))
        at += (first + (last - first) * s) * A.rng.uniform(0.85, 1.15)
    return x


def chirp(length, a, b, rasp=0.35, wave=1.0):
    path = np.linspace(0, 1, n(length))
    freq = a * (b / a) ** path * (1 + 0.035 * np.sin(2 * np.pi * 38 * t(length)))
    x = sweep(freq) + 0.5 * sweep(freq * 2.01) * wave + 0.3 * sweep(freq * 3.03) * wave
    x = x + unit(band(white(length), min(a, b) * 0.9, min(15000, max(a, b) * 3.2))) * rasp
    return unit(modulated(x, 71, 0.45) * env(length, length * 0.12, length * 0.4, length * 0.45, 1.4))


def smack(length=0.3, pitch=1.0, seed=0):
    spots = ((2.05, 2.45), (8.6, 9.0), (6.65, 7.05), (10.35, 10.75))
    a, b = spots[seed % len(spots)]
    return fit(tight(cut(wet, a, b, pitch)), length)


def gulp(length, a=150, b=420):
    freq = np.interp(t(length), [0, length * 0.55, length], [a, b, a * 0.8])
    x = sweep(freq) * env(length, 0.03, length * 0.4, length * 0.5)
    return unit(x + 0.5 * unit(band(white(length), 300, 1900) * env(length, length * 0.5, 0.0, length * 0.4)))


def rip(length, count=26, tone=1700):
    x = blank(length)
    at = 0.0
    for i in range(count):
        put(x, snap(tone * A.rng.uniform(0.6, 1.8), A.rng.uniform(0.004, 0.012), 0.05), at, A.rng.uniform(0.4, 1))
        at += A.rng.exponential(length / count * 0.8)
        if at > length - 0.06: break
    return unit(x + 0.5 * unit(band(white(length), 500, 3600) * wander(length, 45, 0.9)) * env(length, 0.01, length * 0.5, length * 0.45))


def glass(length, base, partials=(1, 1.498, 2.09, 2.76, 3.61), tau=0.6, beat=5.0):
    time = t(length)
    x = 0
    for i, p in enumerate(partials):
        for shift in (-1, 1): x = x + np.sin(2 * np.pi * (base * p + shift * beat * (0.4 + 0.25 * i)) * time + A.rng.random() * 6.28) / (1 + 0.55 * i)
    return unit(x) * np.exp(-time / tau)


def choir(length, base, rasp=0.12):
    time = t(length)
    x = 0
    for k, p in enumerate((1, 1.189, 1.498, 2.0)):
        wobble = 1 + 0.006 * np.sin(2 * np.pi * (4.2 + 0.7 * k) * time + k)
        tone = saw(base * p * wobble, 3, 0.007)
        x = x + band(tone, 520, 1350) + 0.5 * band(tone, 2300, 3300) + 0.35 * low(tone, 420)
    return unit(x) + rasp * unit(band(white(length), 1200, 6000))


@sound('ParasiteIdle')
def parasite_idle():
    out = []
    for k in range(4):
        p = [1, 1.14, 0.9, 1.05][k]
        x = trill(0.55 + 0.08 * k, 1500 * p, 2100 * p, 0.062, 0.03, 0.006, (0.9, 0.35))
        put(x, chirp(0.13, 900 * p, 1350 * p, 0.3), 0.3 + 0.04 * k, 0.32)
        out.append(comb(layered(x, 5, 0.2), 620 * p, 0.35))
    save('ParasiteIdle', out, level=0.15, fade=0.08)


@sound('ParasiteCall')
def parasite_call():
    out = []
    for k in range(3):
        p = [1, 1.1, 0.92][k]
        x = blank(0.62)
        put(x, trill(0.32, 1200 * p, 2900 * p, 0.036, 0.013, 0.007, (0.4, 1.0)), 0, 0.8)
        put(x, chirp(0.3, 780 * p, 2150 * p, 0.5), 0.24, 1.0)
        out.append(comb(x, 740 * p, 0.4))
    save('ParasiteCall', out, level=0.24, fade=0.08)


@sound('ParasiteLeap')
def parasite_leap():
    out = []
    for k, (a, b) in enumerate(((0.3, 0.8), (1.5, 2.0), (2.6, 3.1))):
        x = blank(0.6)
        put(x, throat(fit(cut(squeal, a, b, 0.86 + 0.08 * k, 0.4), 0.48), 0.4, 0.5, 2.5), 0.0, 0.8)
        put(x, chirp(0.36, 2300, 950, 0.7), 0.02, 0.7)
        put(x, unit(band(white(0.3), 500, 4200) * env(0.3, 0.12, 0.02, 0.15)), 0.02, 0.35)
        out.append(comb(x, 560, 0.35))
    save('ParasiteLeap', out, level=0.27, fade=0.08)


@sound('ParasiteLatch')
def parasite_latch():
    out = []
    for k in range(3):
        x = blank(0.62)
        put(x, smack(0.34, 0.8, k), 0, 1.0)
        put(x, unit(take('ImpactFlesh', k)), 0.0, 0.7)
        for i in range(5): put(x, tick(A.rng.uniform(1700, 3300), 0.004), 0.03 + 0.022 * i, 0.5)
        put(x, chirp(0.26, 1900, 1200, 0.6), 0.12, 0.55)
        put(x, gulp(0.24), 0.32, 0.5)
        out.append(x)
    save('ParasiteLatch', out, level=0.28, fade=0.08)


@sound('ParasiteDrain')
def parasite_drain():
    out = []
    for k in range(4):
        p = [1, 1.12, 0.9, 1.05][k]
        x = blank(0.46)
        put(x, unit(band(white(0.24), 700, 3800) * wander(0.24, 60, 0.9) * env(0.24, 0.16, 0.01, 0.06)), 0, 0.55)
        put(x, gulp(0.26, 130 * p, 380 * p), 0.13, 1.0)
        put(x, smack(0.2, 1.3, k), 0.2, 0.35)
        out.append(layered(x, 6, 0.25))
    save('ParasiteDrain', out, level=0.21, fade=0.08)


@sound('ParasiteTear')
def parasite_tear():
    out = []
    for k in range(3):
        x = blank(0.75)
        put(x, rip(0.26, 30, 1500 + 250 * k), 0, 1.0)
        put(x, smack(0.3, 0.9, k + 1), 0.14, 0.8)
        put(x, throat(fit(cut(squeal, 3.4 + 0.5 * k, 3.85 + 0.5 * k, 0.95, -0.5), 0.45), 0.4, 0.5, 2.5), 0.2, 0.75)
        out.append(x)
    save('ParasiteTear', out, level=0.28, fade=0.1)


@sound('ParasiteHurt')
def parasite_hurt():
    out = []
    for k in range(3):
        p = [1, 1.13, 0.9][k]
        x = blank(0.3)
        put(x, chirp(0.24, 2100 * p, 1150 * p, 0.6), 0, 1.0)
        put(x, trill(0.16, 2600 * p, 1700 * p, 0.018, 0.026, 0.005, (0.8, 0.2)), 0.1, 0.5)
        out.append(comb(x, 690 * p, 0.35))
    save('ParasiteHurt', out, level=0.21, fade=0.06)


@sound('ParasiteDeath')
def parasite_death():
    out = []
    for k in range(3):
        p = [1, 1.1, 0.92][k]
        x = blank(1.15)
        put(x, chirp(0.62, 2400 * p, 480 * p, 0.7), 0, 1.0)
        put(x, throat(fit(cut(squeal, 0.9 + 0.8 * k, 1.5 + 0.8 * k, 0.8, 0.8), 0.6), 0.4, 0.5, 2.5), 0, 0.5)
        put(x, trill(0.55, 1500 * p, 700 * p, 0.03, 0.11, 0.008, (0.8, 0.3)), 0.5, 0.6)
        put(x, smack(0.3, 0.7, k), 0.5, 0.7)
        out.append(layered(x, 12, 0.2))
    save('ParasiteDeath', out, level=0.26, fade=0.15)


def possessed(x, p=1.0):
    low_ = fit(speed(x, 0.62), len(x) / rate)
    high_ = fit(speed(x, 1.36), len(x) / rate)
    return unit(x) + 0.5 * unit(modulated(low_, 33, 0.6)) + 0.28 * unit(modulated(high_, 88 * p, 0.85))


@sound('HostMoan')
def host_moan():
    out = []
    for k, x in enumerate((cut('Zombie_moan', 0.12, 2.0, 1.12), cut(growl, 5.42, 6.13, 1.25, 0.2), cut('Zombie_moan', 0.12, 2.0, 0.92, 0.3), cut(growl, 51.65, 53.03, 1.32, 0.2))):
        y = possessed(throat(x, 0.35, 0.2, 1.5))
        put(y, trill(0.35, 1300, 1900, 0.05, 0.028, 0.006, (0.2, 0.7)), max(0.1, len(x) / rate - 0.6), 0.28)
        out.append(layered(y, 9, 0.12))
    save('HostMoan', out, level=0.19, fade=0.15)


@sound('HostAggro')
def host_aggro():
    out = []
    for k, x in enumerate((cut(growl, 22.62, 24.0, 1.5, -0.3), cut(growl, 38.0, 39.3, 1.55, -0.25), cut(growl, 35.53, 36.8, 1.46, 0.3))):
        y = possessed(throat(tight(x), 0.45, 0.55, 2.6), 1.1)
        put(y, chirp(0.34, 900, 1900, 0.6), 0.1, 0.4)
        out.append(layered(y, 8, 0.12))
    save('HostAggro', out, level=0.27, fade=0.15)


@sound('HostLash')
def host_lash():
    out = []
    for k in range(3):
        p = [1, 0.92, 1.08][k]
        x = blank(0.66)
        path = np.interp(t(0.26), [0, 0.2, 0.26], [500 * p, 2600 * p, 1500 * p])
        put(x, unit(band(white(0.26), 400, 5200) * env(0.26, 0.17, 0.01, 0.07) * (0.6 + 0.4 * np.sin(np.cumsum(path) / rate * 0.4))), 0, 0.7)
        put(x, unit(high(white(0.05), 1800) * drop(0.05, 0.006)), 0.2, 1.0)
        put(x, thud(0.16, 210 * p, 0.03), 0.2, 0.7)
        put(x, smack(0.28, 1.0, k), 0.21, 0.7)
        out.append(room(x, 0.25, 0.12, 3000)[:n(0.7)])
    save('HostLash', out, level=0.29, fade=0.1)


@sound('HostHurt')
def host_hurt():
    out = [possessed(throat(cut(growl, 27.18, 27.52, 1.7, 0.5), 0.5, 0.4, 2.2)), possessed(throat(cut(growl, 9.62, 10.05, 1.75, 0.5), 0.5, 0.4, 2.2)), possessed(throat(cut('Male_pain_grunts', 0.4, 0.95, 0.94), 0.4, 0.3, 2))]
    save('HostHurt', [tight(x) for x in out], level=0.23, fade=0.08)


@sound('HostDeath')
def host_death():
    out = []
    for k, x in enumerate((cut(growl, 20.1, 21.9, 1.5, 0.9), cut(growl, 45.2, 46.9, 1.55, 1.0), cut(growl, 14.0, 15.4, 1.4, 0.8))):
        y = possessed(throat(x, 0.45, 0.35, 2.2) * np.linspace(1, 0.3, len(x)))
        y = np.pad(y, (0, n(0.4)))
        put(y, thud(0.4, 70, 0.08), len(x) / rate - 0.1, 0.8)
        put(y, smack(0.3, 0.8, k), len(x) / rate - 0.1, 0.4)
        out.append(layered(y, 12, 0.14))
    save('HostDeath', out, level=0.25, fade=0.15)


@sound('HostBirth')
def host_birth():
    out = []
    for k in range(2):
        x = blank(1.25)
        put(x, layered(blank(0.7), 22, 0.6), 0, 1.0)
        put(x, rip(0.42, 40, 1100), 0.34, 0.9)
        put(x, smack(0.34, 0.65, k), 0.7, 1.0)
        put(x, chirp(0.34, 700, 2300, 0.55), 0.8, 0.8)
        out.append(x)
    save('HostBirth', out, level=0.28, fade=0.12)


@sound('SeerVoice')
def seer_voice():
    out = []
    for k, base in enumerate((174, 155, 196)):
        length = 1.9
        x = choir(length, base) * env(length, 0.5, 0.5, 0.9, 1.3)
        put(x, glass(1.4, base * 4.02, tau=0.5) * env(1.4, 0.2, 0.2, 1.0), 0.4, 0.35)
        out.append(room(modulated(x, 5.5, 0.35), 0.8, 0.3, 4500)[:n(2.3)])
    save('SeerVoice', out, level=0.18, fade=0.4)


@sound('SeerCharge')
def seer_charge():
    out = []
    for k in range(2):
        p = [1, 1.06][k]
        length = 1.2
        s = np.linspace(0, 1, n(length))
        freq = 210 * p * 4.2 ** (s ** 1.4)
        x = sweep(freq) + 0.6 * sweep(freq * 1.498) + 0.4 * sweep(freq * 2.76)
        x = x * (0.55 + 0.45 * np.sin(2 * np.pi * np.cumsum(9 + 26 * s) / rate)) * s ** 0.9
        x = x + 0.4 * unit(band(white(length), 2500, 9500)) * s ** 2.2
        out.append(unit(x))
    save('SeerCharge', out, level=0.24, fade=0.03)


@sound('SeerCast')
def seer_cast():
    out = []
    for k in range(3):
        p = [1, 1.08, 0.93][k]
        x = blank(0.8)
        s = np.linspace(0, 1, n(0.34))
        put(x, unit(sweep(1700 * p * 0.16 ** s)) * drop(0.34, 0.1), 0, 1.0)
        put(x, glass(0.7, 880 * p, tau=0.14), 0, 0.6)
        put(x, thud(0.3, 95, 0.06), 0, 0.7)
        put(x, unit(band(white(0.3), 1200, 8000) * drop(0.3, 0.05)), 0, 0.5)
        out.append(room(x, 0.4, 0.18, 4200)[:n(0.95)])
    save('SeerCast', out, level=0.3, fade=0.15)


@sound('SeerBurst')
def seer_burst():
    out = []
    for k in range(3):
        p = [1, 0.92, 1.07][k]
        x = blank(0.95)
        put(x, thud(0.6, 74 * p, 0.12), 0, 1.0)
        put(x, unit(band(white(0.4), 500, 7000) * drop(0.4, 0.07)), 0, 0.8)
        put(x, glass(0.8, 620 * p, tau=0.12), 0.0, 0.5)
        for i in range(10): put(x, snap(A.rng.uniform(1800, 6500), A.rng.uniform(0.003, 0.01)), 0.05 + A.rng.exponential(0.12), A.rng.uniform(0.15, 0.45))
        out.append(room(drive(unit(x), 1.8), 0.4, 0.15, 3000)[:n(1.1)])
    save('SeerBurst', out, level=0.32, fade=0.2)


@sound('SeerBlink')
def seer_blink():
    out = []
    for k in range(3):
        p = [1, 1.1, 0.9][k]
        x = blank(0.85)
        put(x, (glass(0.32, 760 * p, tau=0.09) + 0.6 * unit(band(white(0.32), 900, 7000) * drop(0.32, 0.08)))[::-1], 0, 0.9)
        put(x, thud(0.22, 130, 0.04), 0.31, 0.9)
        put(x, unit(high(white(0.04), 1500) * drop(0.04, 0.006)), 0.31, 0.6)
        put(x, glass(0.5, 1180 * p, tau=0.1), 0.32, 0.35)
        out.append(room(x, 0.35, 0.2, 4500)[:n(0.95)])
    save('SeerBlink', out, level=0.27, fade=0.15)


@sound('SeerHurt')
def seer_hurt():
    out = []
    for k, base in enumerate((330, 370, 311)):
        x = choir(0.42, base * 1.3, 0.3) * env(0.42, 0.008, 0.08, 0.32) + 0.7 * fit(glass(0.42, base * 3.3, (1, 1.41, 1.89, 2.7), 0.1, 14), 0.42)
        out.append(modulated(unit(x), 62, 0.5))
    save('SeerHurt', out, level=0.22, fade=0.08)


@sound('SeerDeath')
def seer_death():
    out = []
    for k in range(2):
        length = 2.2
        s = np.linspace(0, 1, n(length))
        tone = 0
        for p in (1, 1.189, 1.414, 2.0): tone = tone + band(saw(320 * p * (0.95 + 0.1 * k) * 0.28 ** s, 3, 0.012), 380, 2800)
        x = modulated(unit(tone), 17, 0.45) * env(length, 0.02, 0.7, 1.4, 1.3)
        for i in range(26): put(x, fit(glass(0.3, A.rng.uniform(1500, 5200), tau=0.05), 0.3), 0.5 + A.rng.exponential(0.35), A.rng.uniform(0.08, 0.3))
        put(x, thud(0.5, 80, 0.1), 0.95, 0.8)
        out.append(room(x, 0.8, 0.25, 4000)[:n(2.6)])
    save('SeerDeath', out, level=0.27, fade=0.4)


@sound('BulwarkVoice')
def bulwark_voice():
    out = []
    for k, x in enumerate((cut('Zombie_moan', 0.12, 2.0, 0.5), cut(growl, 8.26, 9.0, 0.5), cut(growl, 33.55, 34.5, 0.52))):
        y = beast(x, 0.7, 0.18)
        put(y, trill(0.6, 420, 300, 0.05, 0.09, 0.014, (0.5, 0.2)), 0.3, 0.3)
        out.append(y)
    save('BulwarkVoice', out, level=0.24, fade=0.35)


@sound('BulwarkRoar')
def bulwark_roar():
    out = []
    for k, x in enumerate((cut(growl, 28.0, 30.15, 0.72, -0.2), cut('Monster_growls_2', 19.8, 22.4, 0.7, 0.3))):
        y = beast(x, 0.65, 0.2)
        put(y, comb(chirp(0.9, 420, 260, 0.6), 140, 0.5), 0.05, 0.35)
        out.append(drive(unit(y), 1.7))
    save('BulwarkRoar', out, level=0.38, fade=0.4)


@sound('BulwarkStep')
def bulwark_step():
    out = []
    for k in range(3):
        x = blank(0.5)
        put(x, thud(0.4, [62, 56, 67][k], 0.08), 0, 1.0)
        put(x, speed(take('ImpactStone', k), 0.6), 0, 0.4)
        put(x, speed(take('ImpactFlesh', k), 0.6), 0.01, 0.4)
        for i in range(3): put(x, tick(A.rng.uniform(500, 900), 0.01), 0.05 + 0.05 * i, 0.16)
        out.append(x)
    save('BulwarkStep', out, level=0.27, fade=0.12)


@sound('BulwarkClang')
def bulwark_clang():
    out = []
    for k in range(4):
        p = [1, 1.13, 0.9, 1.05][k]
        x = blank(0.4)
        put(x, ring(0.36, [410 * p, 733 * p, 1190 * p, 1870 * p, 2960 * p], 0.045, [1, 0.8, 0.6, 0.45, 0.3], 0.0003), 0, 1.0)
        put(x, unit(high(white(0.03), 2200) * drop(0.03, 0.004)), 0, 0.8)
        put(x, thud(0.12, 240 * p, 0.02), 0, 0.6)
        out.append(x)
    save('BulwarkClang', out, level=0.24, fade=0.1)


@sound('BulwarkSlam')
def bulwark_slam():
    out = []
    for k in range(2):
        x = blank(1.35)
        put(x, thud(1.0, [46, 41][k], 0.2), 0, 1.0)
        put(x, speed(take('ImpactStone', k), 0.45), 0, 0.8)
        put(x, ring(0.6, [260, 455, 740, 1130], 0.09, None, 0.0005), 0, 0.45)
        at = 0.06
        for i in range(16):
            at += A.rng.exponential(0.04)
            put(x, speed(take('ImpactStone', i), A.rng.uniform(0.8, 1.9)), at, 0.4 * np.exp(-at / 0.4) * A.rng.uniform(0.4, 1))
        out.append(room(drive(unit(x), 2.2), 0.7, 0.16, 2000)[:n(1.7)])
    save('BulwarkSlam', out, level=0.38, fade=0.35)


@sound('BulwarkSac')
def bulwark_sac():
    out = []
    for k in range(2):
        x = blank(1.1)
        put(x, thud(0.4, 120, 0.06), 0, 0.9)
        put(x, unit(take('KillGoo', k)), 0, 0.8)
        put(x, smack(0.36, 0.55, k), 0.02, 1.0)
        put(x, unit(band(white(0.7), 700, 5200) * drop(0.7, 0.2) * wander(0.7, 30, 0.8)), 0.03, 0.5)
        out.append(layered(x, 26, 0.3))
    save('BulwarkSac', out, level=0.33, fade=0.2)


@sound('BulwarkHurt')
def bulwark_hurt():
    out = [beast(cut(growl, 27.18, 27.52, 0.72, 0.4), 0.6, 0.1), beast(cut(growl, 6.81, 7.34, 0.7, 0.3), 0.6, 0.1), beast(cut(growl, 9.58, 10.16, 0.68, 0.3), 0.6, 0.1)]
    save('BulwarkHurt', out, level=0.28, fade=0.15)


@sound('BulwarkDeath')
def bulwark_death():
    out = []
    for k, x in enumerate((cut(growl, 45.2, 47.12, 0.62, 0.9), cut(growl, 14.0, 15.44, 0.55, 0.8))):
        y = beast(x * np.linspace(1, 0.45, len(x)), 0.75, 0.2)
        y = np.pad(y, (0, n(0.7)))
        put(y, thud(0.9, 44, 0.18), len(x) / rate - 0.15, 1.2)
        put(y, speed(take('ImpactStone', k), 0.5), len(x) / rate - 0.15, 0.6)
        put(y, layered(blank(0.8), 24, 0.5), len(x) / rate, 0.6)
        out.append(y)
    save('BulwarkDeath', out, level=0.35, fade=0.4)
