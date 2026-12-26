import os, subprocess, sys
import numpy as np
from scipy.signal import butter, fftconvolve, resample_poly, sosfilt, sosfiltfilt

rate = 48000
arguments = [a for a in sys.argv[1:] if a != '--']
tool = arguments[0]
source = arguments[1]
target = arguments[2]
only = arguments[3].split(',') if len(arguments) > 3 else None
rng = np.random.default_rng(823)
cache = {}


def load(name):
    if name in cache: return cache[name].copy()
    raw = subprocess.run([tool, '-v', 'error', '-i', os.path.join(source, name), '-f', 'f32le', '-ac', '1', '-ar', str(rate), '-'], capture_output=True).stdout
    wave = np.frombuffer(raw, np.float32).astype(float)
    if len(wave) == 0: raise SystemExit('sem som: ' + name)
    cache[name] = wave
    return wave.copy()


def seconds(t): return int(round(t * rate))


def level(db): return 10 ** (db / 20)


def low(wave, hertz, order=2): return sosfilt(butter(order, min(hertz, rate * 0.49), 'low', fs=rate, output='sos'), wave, axis=-1)


def high(wave, hertz, order=2): return sosfilt(butter(order, hertz, 'high', fs=rate, output='sos'), wave, axis=-1)


def band(wave, bottom, top, order=2): return high(low(wave, top, order), bottom, order)


def pitch(wave, factor):
    step = 200
    return resample_poly(wave, step, max(1, int(round(step * factor))))


def ramp(points, length):
    t = np.arange(length) / rate
    return np.interp(t, [p[0] for p in points], [p[1] for p in points])


def curve(points, length):
    t = np.arange(length) / rate
    return 10 ** (np.interp(t, [p[0] for p in points], [p[1] for p in points]) / 20)


def edge(wave, start=0.002, end=0.02):
    wave = wave.copy()
    a, b = min(seconds(start), wave.shape[-1] // 2), min(seconds(end), wave.shape[-1] // 2)
    if a > 0: wave[..., :a] *= np.sin(np.linspace(0, np.pi / 2, a)) ** 2
    if b > 0: wave[..., -b:] *= np.cos(np.linspace(0, np.pi / 2, b)) ** 2
    return wave


def blank(length): return np.zeros((2, seconds(length)))


def put(bed, wave, at, db=0.0, pan=0.0):
    first = seconds(at)
    if first >= bed.shape[1]: return
    if wave.ndim == 1:
        angle = (np.clip(pan, -1, 1) + 1) * np.pi / 4
        wave = np.stack([wave * np.cos(angle), wave * np.sin(angle)]) * np.sqrt(2) * 0.85
    count = min(wave.shape[1], bed.shape[1] - first)
    bed[:, first:first + count] += wave[:, :count] * level(db)


def hall(decay, bright=4200, deep=1.25, before=0.022, width=1.0):
    length = seconds(decay * 1.25)
    t = np.arange(length) / rate
    out = np.zeros((2, length))
    shared = rng.standard_normal(length)
    for side in range(2):
        noise = rng.standard_normal(length) * width + shared * (1 - width)
        parts = [(30, 180, deep), (180, 700, 1.0), (700, 2400, 0.72), (2400, 9000, 0.42)]
        for bottom, top, share in parts:
            if bottom > bright: continue
            out[side] += band(noise, bottom, min(top, bright)) * 10 ** (-3 * t / (decay * share))
        for k in range(9):
            at = seconds(before + 0.011 * k ** 1.35 + rng.uniform(0, 0.006))
            if at < length: out[side, at] += rng.choice([-1, 1]) * 2.4 / (1 + k * 0.55)
    out *= 1 - np.exp(-t / 0.012)
    pad = np.zeros((2, seconds(before)))
    out = np.concatenate([pad, out], axis=1)
    return out / np.sqrt(np.sum(out ** 2) / 2)


def wet(wave, room, share, tail=None):
    if wave.ndim == 1: wave = np.stack([wave, wave])
    long = np.stack([fftconvolve(wave[k], room[k]) for k in range(2)])
    out = long * share
    out[:, :wave.shape[1]] += wave
    if tail is not None: out = out[:, :seconds(tail)]
    return edge(out, 0.0, 0.25)


def slide(wave, points, order=2):
    size = 2048
    hop = size // 4
    window = np.hanning(size)
    length = wave.shape[-1]
    out = np.zeros((2, length + size))
    gain = np.zeros(length + size)
    padded = np.concatenate([wave, np.zeros((2, size))], axis=1)
    f = np.fft.rfftfreq(size, 1 / rate)
    for first in range(0, length, hop):
        cut = 2 ** np.interp(first / rate, [p[0] for p in points], [np.log2(p[1]) for p in points])
        mask = 1 / np.sqrt(1 + (f / cut) ** (2 * order))
        chunk = np.fft.rfft(padded[:, first:first + size] * window, axis=1) * mask
        out[:, first:first + size] += np.fft.irfft(chunk, size, axis=1) * window
        gain[first:first + size] += window ** 2
    return out[:, :length] / np.maximum(gain[:length], 1e-3)


def tone(hertz, length, phase=0.0): return np.sin(2 * np.pi * hertz * np.arange(seconds(length)) / rate + phase)


def boom(start, end, fall, length):
    t = np.arange(seconds(length)) / rate
    sweep = end + (start - end) * np.exp(-t / 0.35)
    return np.sin(2 * np.pi * np.cumsum(sweep) / rate) * np.exp(-t / fall) * (1 - np.exp(-t / 0.006))


def peak(wave, db=-1.0): return wave * (level(db) / max(1e-9, np.abs(wave).max()))


def loop(wave, cross):
    n = seconds(cross)
    body = wave[:, :-n].copy()
    fade = np.linspace(0, 1, n)
    body[:, :n] = wave[:, :n] * np.sqrt(fade) + wave[:, -n:] * np.sqrt(1 - fade)
    return body


def save(name, wave):
    if wave.ndim == 1: wave = np.stack([wave, wave])
    top = np.abs(wave).max()
    if top > 0.985: wave = wave * (0.985 / top)
    path = os.path.join(target, name + '.ogg')
    subprocess.run([tool, '-y', '-v', 'error', '-f', 'f32le', '-ac', '2', '-ar', str(rate), '-i', '-', '-c:a', 'libvorbis', '-q:a', '6', path], input=wave.T.astype(np.float32).tobytes(), check=True)
    rms = 20 * np.log10(np.sqrt(np.mean(wave ** 2)) + 1e-9)
    print(f'{name:12s} {wave.shape[1] / rate:5.2f} s  pico {20 * np.log10(top + 1e-9):6.1f} dB  media {rms:6.1f} dB')


void_room = hall(3.4, 3600, 1.3, 0.030)
wide_room = hall(5.2, 2600, 1.35, 0.045)


def quebra():
    bed = blank(6.0)
    cracks = [f'IceCrack/icecrack_{i}.wav' for i in (1, 2, 3)] + [f'MoleCrack/molecrack_{i}.wav' for i in (1, 2, 3, 4)] + [f'RockBreak/rockbreak_{i}.wav' for i in (1, 2, 3)]
    put(bed, pitch(load('RockBreak/rockbreak_1.wav'), 0.62), 0.0, -4)
    put(bed, pitch(load('IceCrack/icecrack_2.wav'), 0.74), 0.012, -5, -0.1)
    put(bed, pitch(low(load('BreakStone/breakstone_1.wav'), 1400), 0.55), 0.0, -5)
    put(bed, boom(74, 29, 1.15, 4.6), 0.015, -2.5)
    put(bed, low(load('MoleBlastFar/moleblastfar_1.ogg'), 130), 0.02, -14)
    count = 34
    for i in range(count):
        share = (i + 0.5) / count
        at = 0.07 + 1.75 * share ** 0.8 + rng.uniform(-0.03, 0.03)
        grain = pitch(load(cracks[rng.integers(len(cracks))]), rng.uniform(0.62, 1.05))
        grain = edge(grain[:seconds(rng.uniform(0.25, 0.8))], 0.001, 0.12)
        grain = low(grain, 12000 * (1 - share) ** 1.3 + 1600)
        put(bed, grain, at, -6 - 10 * share + rng.uniform(-3, 2), rng.uniform(-1, 1) * min(1, 0.25 + share * 1.4))
    mass = pitch(load('MoleDebris/moledebris_1.wav'), 0.52)
    mass = low(mass, 620) * curve([(0, -40), (0.5, -9), (1.8, -3), (3.6, -14), (5.5, -60)], len(mass))
    put(bed, mass, 0.35, -5, -0.25)
    mass = pitch(load('MoleDebris/moledebris_2.wav'), 0.46)
    mass = low(mass, 520) * curve([(0, -40), (0.8, -9), (2.0, -4), (3.8, -16), (5.5, -60)], len(mass))
    put(bed, mass, 0.45, -6, 0.3)
    for i in range(16):
        glass = pitch(load(f'PortholeBreak/portholebreak_{1 + i % 2}.wav')[seconds(0.25):seconds(1.4)], rng.uniform(0.8, 1.35))
        put(bed, high(edge(glass, 0.01, 0.4), 1900), 0.7 + i * 0.17 + rng.uniform(0, 0.1), -27 - i * 0.5, rng.uniform(-1, 1))
    dry = bed * curve([(0, 0), (1.6, -1), (3.0, -7), (4.6, -24), (5.6, -70)], bed.shape[1])
    out = wet(dry, wide_room, 0.17, 6.6)
    out = slide(out, [(0, 20000), (1.2, 16000), (2.6, 4200), (4.0, 900), (5.4, 260), (6.6, 160)])
    out *= curve([(0, 0), (4.2, -2), (5.2, -14), (6.4, -70)], out.shape[1])
    save('quebra', peak(out, -1.2))


def sumiu():
    length = 2.75
    seed = blank(3.6)
    put(seed, pitch(load('MoleDebris/moledebris_1.wav'), 0.7)[:seconds(1.2)], 0.0, -4)
    put(seed, pitch(load('IceCrack/icecrack_1.wav'), 0.7), 0.0, -6, 0.4)
    put(seed, pitch(load('IceCrack/icecrack_3.wav'), 0.6), 0.05, -7, -0.5)
    put(seed, band(rng.standard_normal(seconds(0.35)), 120, 5200) * 0.25, 0.0, -8)
    tail = wet(seed, wide_room, 1.0, 3.6)
    back = tail[:, ::-1][:, -seconds(length):]
    back = slide(back, [(0, 260), (1.2, 700), (2.2, 3200), (2.75, 11000)])
    rise = curve([(0, -46), (1.0, -26), (2.1, -8), (2.68, 0), (2.75, 0)], back.shape[1])
    air = np.stack([band(rng.standard_normal(back.shape[1]), 90, 900) for _ in range(2)])
    sub = boom(26, 52, 9, length)[::1] * curve([(0, -60), (1.4, -20), (2.7, -6)], seconds(length))
    out = peak(back, -3) * rise + air * 0.10 * rise + np.stack([sub, sub]) * 0.55
    out = edge(out, 0.2, 0.012)
    save('sumiu', peak(out, -2.0))


def vazio():
    length = 16.0
    n = seconds(length + 2)
    deep = np.stack([band(rng.standard_normal(n), 26, 70, 3) for _ in range(2)])
    deep = 0.6 * deep + 0.4 * deep[::-1]
    deep /= np.sqrt(np.mean(deep ** 2))
    air = np.stack([band(rng.standard_normal(n), 180, 420, 2) for _ in range(2)])
    air /= np.sqrt(np.mean(air ** 2))
    t = np.arange(n) / rate
    drone = 0.55 * np.sin(2 * np.pi * 43.0 * t) + 0.42 * np.sin(2 * np.pi * 43.25 * t + 1.0) + 0.16 * np.sin(2 * np.pi * 86.5 * t)
    out = deep * 0.055 + np.stack([drone, np.roll(drone, seconds(0.004))]) * 0.085 + air * 0.0022
    save('vazio', loop(out, 2.0))


def passos():
    for i in range(6):
        heel = load(f'StepHard/boots{i % 5}.wav')
        toe = load(f'StepHard/boots{(i + 2) % 5}.wav')
        t = np.arange(len(heel)) / rate
        tap = band(heel, 900, 5200) * np.exp(-t / 0.018)
        dry = np.zeros(seconds(0.34))
        dry[:len(heel)] += low(high(pitch(heel, 1.0)[:len(heel)], 70), 3400) * 0.9 + tap * 1.5
        at = seconds(0.085 + 0.008 * (i % 3))
        soft = low(high(pitch(toe, 1.12), 160), 2600)[:len(dry) - at]
        dry[at:at + len(soft)] += soft * level(-11 - (i % 2))
        knock = boom(150, 92, 0.028, 0.16) * 0.5
        dry[:len(knock)] += knock
        dry = edge(dry, 0.0005, 0.05)
        out = wet(np.stack([dry, dry]) * 0.8, void_room, 0.15, 3.6)
        save(f'passo_{i + 1}', peak(out, -3.5 - 0.5 * (i % 2)))


def chuva():
    length = 12.0
    n = seconds(length + 1.5)
    roof = load('RainRoof/rainroof_1.ogg')
    left, right = roof[seconds(1):seconds(1) + n], roof[seconds(8):seconds(8) + n]
    bed = np.stack([left, right])
    bed = band(bed, 300, 2600) * 0.16
    drops = np.zeros((2, n + seconds(0.2)))
    for _ in range(int(46 * (length + 1.5))):
        at = rng.integers(0, n)
        body = rng.uniform(380, 1250)
        fall = rng.uniform(0.004, 0.011)
        t = np.arange(seconds(0.05)) / rate
        pop = np.sin(2 * np.pi * body * t * (1 - 1.5 * t)) * np.exp(-t / fall) + 0.35 * rng.standard_normal(len(t)) * np.exp(-t / 0.0022)
        force = rng.uniform(0.15, 1.0) ** 2.2 * 0.5
        pan = rng.uniform(-0.8, 0.8)
        angle = (pan + 1) * np.pi / 4
        drops[0, at:at + len(t)] += pop * force * np.cos(angle)
        drops[1, at:at + len(t)] += pop * force * np.sin(angle)
    drops = low(drops[:, :n], 5200)
    out = bed + drops * 0.8
    save('chuva', loop(peak(out, -4), 1.5))


def porta_abre():
    bed = blank(4.6)
    n = bed.shape[1]
    t = np.arange(seconds(0.05)) / rate
    put(bed, band(rng.standard_normal(len(t)), 1500, 7000) * np.exp(-t / 0.004), 0.0, -16, 0.3)
    put(bed, high(load('IceCrack/icecrack_3.wav')[:seconds(0.12)], 1200), 0.0, -24, 0.3)
    thin = blank(4.6)
    for hertz, gain in ((1318.5, 0.5), (1975.5, 0.32), (2637.0, 0.2), (3951.0, 0.09)):
        for side in range(2):
            thin[side] += tone(hertz * (1 + 0.0009 * (side - 0.5)), 4.6, side) * gain
    thin *= curve([(0, -60), (0.12, -24), (0.5, -20), (1.7, -25), (3.4, -70)], n)
    bed += thin * 0.5
    air = np.stack([rng.standard_normal(n) for _ in range(2)])
    air = slide(band(air, 140, 9000), [(0, 260), (0.5, 420), (1.3, 2300), (1.9, 3400), (2.8, 1500), (4.4, 500)])
    bed += air * curve([(0, -80), (0.42, -52), (0.95, -23), (1.55, -17), (2.1, -24), (3.4, -46), (4.6, -80)], n) * 1.4
    leaf = low(pitch(load('VaultOpen/vaultopen_1.ogg')[seconds(4.62):seconds(5.9)], 0.62), 420)
    put(bed, edge(leaf, 0.12, 0.5), 0.40, -13)
    push = boom(38, 47, 1.0, 2.6) * curve([(0, -40), (0.7, -9), (1.4, -8), (2.6, -50)], seconds(2.6))
    put(bed, push, 0.35, -3)
    out = wet(bed, wide_room, 0.24, 5.6)
    save('porta_abre', peak(out, -3.0))


def porta_luz():
    length = 10.0
    n = seconds(length + 2)
    t = np.arange(n) / rate
    out = np.zeros((2, n))
    for hertz, gain in ((98.0, 0.30), (147.0, 0.20), (196.0, 0.16), (294.0, 0.07), (587.0, 0.022), (1318.5, 0.007)):
        for side in range(2):
            out[side] += gain * np.sin(2 * np.pi * hertz * (1 + (side - 0.5) * 0.0011) * t + side * 1.3) * (0.82 + 0.18 * np.sin(2 * np.pi * t * (0.13 + hertz * 0.0003) + side))
    air = np.stack([band(rng.standard_normal(n), 1800, 9000) for _ in range(2)])
    out = out * 0.20 + air * 0.0045
    save('porta_luz', loop(out, 2.0))


def porta_fecha():
    hit = 0.72
    bed = blank(3.2)
    n = bed.shape[1]
    air = np.stack([rng.standard_normal(n) for _ in range(2)])
    air = slide(band(air, 120, 8000), [(0, 2400), (0.45, 1500), (0.72, 420), (1.0, 200)])
    bed += air * curve([(0, -40), (0.25, -22), (0.6, -13), (0.70, -11), (0.76, -40), (1.0, -80)], n) * 1.3
    slam = load('VaultClose/vaultclose_1.ogg')[seconds(3.08):seconds(4.6)]
    slam = low(pitch(slam, 0.72), 900)
    put(bed, edge(slam, 0.004, 0.7), hit - 0.01, -5)
    put(bed, boom(88, 34, 0.34, 1.8), hit, -1.5)
    put(bed, low(pitch(load('BreakStone/breakstone_2.wav'), 0.6), 420), hit, -10)
    out = wet(bed, wide_room, 0.13, 3.6)
    out = slide(out, [(0, 9000), (0.8, 5000), (1.3, 900), (2.2, 260), (3.6, 120)])
    out *= curve([(0, 0), (1.1, 0), (1.9, -14), (2.9, -40), (3.6, -90)], out.shape[1])
    save('porta_fecha', peak(out, -1.5))


def queda():
    length = 9.0
    first = load('WellSkyWind/wellskywind_1.ogg')
    second = load('RoofWind/roofwind_1.ogg')
    n = seconds(length + 1.5)
    a = np.stack([first[seconds(6):seconds(6) + n], first[seconds(24):seconds(24) + n]])
    fast = pitch(second, 1.7)
    b = np.stack([fast[seconds(3):seconds(3) + n], fast[seconds(16):seconds(16) + n]])
    hiss = np.stack([band(rng.standard_normal(n), 900, 5200) for _ in range(2)])
    gust = np.convolve(np.abs(b).mean(axis=0), np.ones(9600) / 9600, 'same')
    b = b + hiss * gust * 0.9
    a = low(a, 2600, 4)
    out = high(a[0] * np.ones((2, 1)) * 0.3 + a * 0.8, 90) * 0.8 + band(b, 260, 6500) * 0.5
    save('queda', loop(peak(out, -5), 1.5))


def pano():
    cloth = low(load('InventoryMove/cloth-heavy.wav'), 2600)
    dry = blank(1.4)
    put(dry, pitch(cloth, 0.8), 0.05, -8, -0.1)
    put(dry, pitch(cloth, 0.68), 0.42, -13, 0.15)
    save('pano', peak(wet(dry, void_room, 0.10, 2.6), -12))


makers = {'quebra': quebra, 'sumiu': sumiu, 'vazio': vazio, 'passos': passos, 'chuva': chuva, 'porta_abre': porta_abre, 'porta_luz': porta_luz, 'porta_fecha': porta_fecha, 'queda': queda, 'pano': pano}
os.makedirs(target, exist_ok=True)
for name, maker in makers.items():
    if only is None or name in only: maker()
