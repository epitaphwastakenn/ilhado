import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import thud
from AUDIO_sons_mundo import unit, power, wander

folder = os.environ.get('SOM_WEB', '')
held = {}
used = set()


def web(key, a=0.0, b=None, pitch=1.0, bend=0.0, fade=0.02):
    if key not in held:
        files = sorted(glob.glob(os.path.join(folder, key + '.wav'))) or sorted(glob.glob(os.path.join(folder, '*' + key + '*.wav')))
        held[key], r = sf.read(files[0])
        held[key + '?'] = os.path.basename(files[0])[:-4]
        assert r == rate
    used.add(held[key + '?'])
    x = held[key][n(a):None if b is None else n(b)].copy()
    k = min(n(0.004), len(x) // 4)
    x[:k] *= np.linspace(0, 1, k)
    k = min(n(fade), len(x) // 3)
    x[-k:] *= np.linspace(1, 0, k)
    if bend:
        steps = pitch * 2 ** (np.linspace(bend / 2, -bend / 2, len(x)))
        path = np.cumsum(steps)
        path = path[path < len(x) - 1]
        return unit(np.interp(path, np.arange(len(x)), x))
    return unit(speed(x, pitch)) if pitch != 1 else unit(x)


def fsd(key, *args, **options):
    return web('fsd_%d' % key, *args, **options)


def gate(x, noise, amount=0.9, size=2048):
    hop = size // 4
    window = np.hanning(size)
    floor = np.zeros(size // 2 + 1)
    count = 0
    for i in range(0, max(1, len(noise) - size), hop):
        floor += np.abs(np.fft.rfft(np.pad(noise[i:i + size], (0, max(0, size - len(noise[i:i + size])))) * window))
        count += 1
    floor /= max(1, count)
    y = np.pad(x, (size, size))
    out = np.zeros(len(y))
    last = np.ones(size // 2 + 1)
    for i in range(0, len(y) - size, hop):
        s = np.fft.rfft(y[i:i + size] * window)
        g = np.clip(1 - 1.8 * floor / (np.abs(s) + 1e-9), 1 - amount, 1)
        g = np.convolve(np.pad(g, 2, 'edge'), np.ones(5) / 5, 'valid')
        last = np.maximum(g, last * 0.72)
        out[i:i + size] += np.fft.irfft(s * last, size) * window
    return (out / 1.5)[size:size + len(x)]


def tidy(key, a, b, quiet, amount=0.9, **options):
    x = web(key, a, b, **options)
    whole = held[key]
    peak = np.abs(whole[n(a):n(b)]).max()
    noise = whole[n(quiet[0]):n(quiet[1])] / max(1e-9, peak)
    pitch = options.get('pitch', 1.0)
    return unit(gate(x, speed(noise, pitch) if pitch != 1 else noise, amount))


def stack(*layers, tail=0.0):
    size = max(len(x) + n(at) for x, at, gain in layers) + n(tail)
    out = np.zeros(size)
    for x, at, gain in layers:
        put(out, x, at, gain)
    return out


def shape(x, points):
    length = len(x) / rate
    return x * np.interp(np.linspace(0, 1, len(x)), *zip(*points))


def swell(x, cutoff=20):
    e = np.sqrt(np.maximum(0, low(x ** 2, cutoff, 1)))
    return e / (e.max() + 1e-9)


def even(x, share=0.6, cutoff=3):
    return unit(x / (swell(x, cutoff) + 0.12) ** share)


def scatter(length, grains, count, settle=0.4, pitch=(0.8, 1.3), gain=(0.3, 1.0), start=0.0, shrink=0.0):
    x = blank(length)
    for i in range(count):
        at = start + A.rng.exponential(settle)
        if at > length - 0.05: continue
        share = (at - start) / max(0.01, length - start)
        y = speed(grains[A.rng.integers(len(grains))], A.rng.uniform(*pitch) * (1 + shrink * share))
        put(x, y, at, A.rng.uniform(*gain) * np.exp(-share * 1.6))
    return x


def pieces(key, spots, length=0.3, pitch=1.0, floor=60):
    return [unit(high(tight(web(key, a, a + length, pitch), 0.15, 0.003), floor)) for a in spots]


def loops(key, a, b, overlap, pitch=1.0):
    return seamless(web(key, a, b, pitch, 0, 0.004), overlap)


def fill(x, length):
    size = n(length)
    k = min(n(0.4), len(x) // 4)
    out = x.copy()
    s = np.sqrt(np.linspace(0, 1, k))
    while len(out) < size:
        out = np.concatenate([out[:-k], out[-k:] * s[::-1] + x[:k] * s, x[k:]])
    return out[:size]


def ramped(x, points, length):
    steps = np.interp(np.linspace(0, 1, n(length)), *zip(*points))
    path = np.cumsum(steps) % (len(x) - 2)
    return np.interp(path, np.arange(len(x)), x)


def hit(key, a, length=0.45, pitch=1.0, share=0.3):
    return unit(tight(web(key, max(0, a - 0.08), a + length, pitch), share, 0.002))
