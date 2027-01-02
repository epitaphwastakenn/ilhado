import sys, os, glob, uuid
import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfilt, sosfiltfilt, resample, fftconvolve, resample_poly

rate = 44100
here = os.path.dirname(os.path.abspath(__file__))
bank = os.path.join(here, '..', 'Assets', 'Resources', 'FieldAudio')
rng = np.random.default_rng(6)
oggFrom = 5


def n(seconds):
    return int(round(seconds * rate))


def t(seconds):
    return np.arange(n(seconds)) / rate


def white(seconds):
    return rng.standard_normal(n(seconds))


def tilt(seconds, power):
    size = n(seconds)
    spectrum = np.fft.rfft(rng.standard_normal(size))
    freq = np.fft.rfftfreq(size, 1 / rate)
    freq[0] = freq[1]
    x = np.fft.irfft(spectrum * np.maximum(freq, 18) ** (-power / 2), size)
    return x / np.sqrt((x ** 2).mean())


def pink(seconds):
    return tilt(seconds, 1)


def brown(seconds):
    return tilt(seconds, 2)


def low(x, cut, order=2):
    return sosfilt(butter(order, min(cut, 21000), 'low', fs=rate, output='sos'), x)


def high(x, cut, order=2):
    return sosfilt(butter(order, cut, 'high', fs=rate, output='sos'), x)


def band(x, a, b, order=2):
    return sosfilt(butter(order, [a, min(b, 21000)], 'band', fs=rate, output='sos'), x)


def env(seconds, attack, hold, decay, power=2.0):
    time = t(seconds)
    e = np.where(time < attack, time / max(attack, 1e-5), 1.0)
    fall = np.clip(1 - (time - attack - hold) / max(decay, 1e-5), 0, 1) ** power
    return e * np.where(time > attack + hold, fall, 1.0)


def drop(seconds, tau):
    return np.exp(-t(seconds) / tau)


def curve(points, seconds):
    xs, ys = zip(*points)
    return np.interp(t(seconds), xs, ys)


def sweep(freq):
    return np.sin(2 * np.pi * np.cumsum(freq) / rate)


def saw(freq, voices=1, detune=0.004):
    out = 0
    for k in range(voices):
        shift = 1 + detune * (k - (voices - 1) / 2)
        phase = np.cumsum(freq * shift) / rate + rng.random()
        out = out + 2 * (phase % 1) - 1
    return out / voices


def ring(seconds, partials, tau, gain=None, strike=0.0008):
    time = t(seconds)
    out = np.zeros(len(time))
    for i, f in enumerate(partials):
        g = gain[i] if gain else 1 / (1 + 0.6 * i)
        out += g * np.sin(2 * np.pi * f * time + rng.random() * 6.28) * np.exp(-time / (tau / (1 + 0.45 * i)))
    return out * np.clip(time / strike, 0, 1)


def drive(x, amount):
    return np.tanh(x * amount) / np.tanh(amount)


def put(out, x, at, gain=1.0):
    i = n(at)
    end = min(len(out), i + len(x))
    if end > i >= 0:
        out[i:end] += x[:end - i] * gain
    return out


def blank(seconds):
    return np.zeros(n(seconds))


def speed(x, ratio):
    size = max(16, int(len(x) / ratio))
    return np.interp(np.linspace(0, len(x) - 1, size), np.arange(len(x)), x if ratio <= 1 else low(x, 20000 / ratio, 4))


def room(x, seconds, amount, tone=3500):
    tail = low(white(seconds), tone) * np.exp(-t(seconds) / (seconds / 5))
    tail /= np.sqrt((tail ** 2).sum())
    wet = fftconvolve(x, tail)
    dry = np.pad(x, (0, len(wet) - len(x)))
    return dry + wet * amount * np.abs(x).max() / max(1e-9, np.abs(wet).max())


def take(name, index=0):
    files = sorted(f for f in glob.glob(os.path.join(bank, name, '*')) if not f.endswith('.meta'))
    x, r = sf.read(files[index % len(files)])
    if x.ndim > 1:
        x = x.mean(1)
    if r != rate:
        x = resample_poly(x, rate, r)
    return x


def tight(x, share=0.2, lead=0.006):
    e = np.sqrt(np.convolve(x ** 2, np.ones(n(0.006)) / n(0.006), 'same'))
    first = np.argmax(e > e.max() * share)
    return x[max(0, first - n(lead)):]


def loud(x):
    m = x if x.ndim == 1 else x.mean(1)
    k = high(m, 90) + 0.35 * low(m, 90)
    w = n(0.05)
    if len(k) < w * 2:
        return max(1e-9, np.sqrt((k ** 2).mean()))
    e = np.sqrt(np.convolve(k ** 2, np.ones(w) / w, 'valid'))
    return max(1e-9, np.percentile(e, 97))


def finish(x, level=0.26, peak=0.93, fade=0.012, loop=False):
    x = x - x.mean(0)
    x = x * level / loud(x)
    over = np.abs(x).max()
    if over > peak:
        x = np.tanh(x / peak * 0.92) * peak if over < peak * 4 else x * peak / over
        x *= min(1, peak / np.abs(x).max())
    if not loop:
        k = min(n(fade), len(x) // 3)
        ramp = np.linspace(1, 0, k) ** 1.5
        x[-k:] *= ramp if x.ndim == 1 else ramp[:, None]
        k = min(24, len(x) // 8)
        ramp = np.linspace(0, 1, k)
        x[:k] *= ramp if x.ndim == 1 else ramp[:, None]
    return x


def seamless(x, overlap, matched=False):
    k = n(overlap)
    size = len(x) - k
    out = x[:size].copy()
    s = np.linspace(0, 1, k) if matched else np.sqrt(np.linspace(0, 1, k))
    if x.ndim > 1:
        s = s[:, None]
    out[:k] = x[:k] * s + x[size:] * s[::-1]
    return out


meta = '''fileFormatVersion: 2
guid: %s
AudioImporter:
  externalObjects: {}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: 1
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 1
    quality: %s
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {}
  forceToMono: 0
  normalize: 0
  loadInBackground: 0
  ambisonic: 0
  3D: 1
  userData: 
  assetBundleName: 
  assetBundleVariant: 
'''


def ident(path, text):
    if not os.path.exists(path):
        open(path, 'w', newline='\n').write(text)


def save(name, sounds, loop=False, level=0.26, **options):
    folder = os.path.join(bank, name)
    os.makedirs(folder, exist_ok=True)
    ident(folder + '.meta', 'fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % uuid.uuid4().hex)
    if not isinstance(sounds, list):
        sounds = [sounds]
    keep = set()
    for i, x in enumerate(sounds):
        x = finish(np.array(x, dtype=float), level, loop=loop, **options)
        long = len(x) > n(oggFrom)
        file = '%s_%d.%s' % (name.lower(), i + 1, 'ogg' if long else 'wav')
        keep.add(file)
        path = os.path.join(folder, file)
        if long:
            with sf.SoundFile(path, 'w', rate, 1 if x.ndim == 1 else 2, format='OGG', subtype='VORBIS', compression_level=0.35) as out:
                for k in range(0, len(x), 8192):
                    out.write(x[k:k + 8192])
        else:
            sf.write(path, x, rate, subtype='PCM_16')
        ident(path + '.meta', meta % (uuid.uuid4().hex, '0.7' if long else '1'))
    for file in os.listdir(folder):
        base = file[:-5] if file.endswith('.meta') else file
        if base not in keep:
            os.remove(os.path.join(folder, file))
    print(name, len(sounds), ' '.join('%.2f' % (len(x) / rate) for x in sounds), flush=True)


recipes = {}


def sound(*names):
    def mark(f):
        for name in names:
            recipes[name] = f
        return f
    return mark


if __name__ == '__main__':
    sys.modules['AUDIO_sons'] = sys.modules['__main__']
    sys.path.insert(0, here)
    webs = tuple(sorted(os.path.basename(f)[:-3] for f in glob.glob(os.path.join(here, 'AUDIO_sons_web_*.py'))))
    for module in ('AUDIO_sons_armas', 'AUDIO_sons_mundo', 'AUDIO_sons_vozes', 'AUDIO_sons_gravados', 'AUDIO_sons_antigos', 'AUDIO_sons_extras', 'AUDIO_sons_acessorios', 'AUDIO_sons_blindados', 'AUDIO_sons_mascara', 'AUDIO_sons_fundo', 'AUDIO_sons_instituto', 'AUDIO_sons_tundra', 'AUDIO_sons_meridiano', 'AUDIO_sons_aurora') + webs:
        if os.path.exists(os.path.join(here, module + '.py')):
            __import__(module)
    if not sys.argv[1:]: sys.exit('diga os ids, ou tudo')
    wanted = list(recipes) if sys.argv[1:] == ['tudo'] else sys.argv[1:]
    done = set()
    for name in wanted:
        if recipes[name] in done:
            continue
        done.add(recipes[name])
        rng = np.random.default_rng(sum(map(ord, name)))
        recipes[name]()
