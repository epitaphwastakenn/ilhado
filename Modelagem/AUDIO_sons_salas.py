import sys, os, re, uuid
import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfiltfilt
import av
from AUDIO_sons import rate, n, room, speed

sources = os.environ.get('SOM_ESCOLHIDOS', '')
here = os.path.dirname(os.path.abspath(__file__))
resources = os.path.join(here, '..', 'Assets', 'Resources')


def stereo(name, a, b):
    box = av.open(os.path.join(sources, name))
    pull = av.AudioResampler(format='fltp', layout='stereo', rate=rate)
    parts, got = [], 0
    for frame in box.decode(box.streams.audio[0]):
        for block in pull.resample(frame):
            parts.append(block.to_ndarray())
            got += parts[-1].shape[1]
        if got > (b + 1) * rate: break
    return np.concatenate(parts, 1).astype(float).T[n(a):n(b)]


def each(x, change):
    return np.stack([change(x[:, k]) for k in range(2)], 1)


def cut(x, low=None, high=None):
    if low: x = sosfiltfilt(butter(2, low, 'high', fs=rate, output='sos'), x, axis=0)
    if high: x = sosfiltfilt(butter(2, high, 'low', fs=rate, output='sos'), x, axis=0)
    return x


def envelope(x, seconds):
    w = n(seconds)
    p = np.pad((x ** 2).mean(1), (w, w), 'reflect')
    c = np.cumsum(np.pad(p, (1, 0)))
    m = (c[w:] - c[:-w]) / w
    return np.sqrt(np.maximum(m[w // 2:w // 2 + len(x)], 1e-12))


def calm(x, seconds, share):
    e = envelope(x, seconds)
    e = np.maximum(e, np.median(e) * 0.12)
    return x * ((np.median(e) / e) ** share)[:, None]


def join(a, b, over):
    k = n(over)
    s = np.linspace(0, np.pi / 2, k)[:, None]
    return np.concatenate([a[:-k], a[-k:] * np.cos(s) + b[:k] * np.sin(s), b[k:]])


def circle(x, over):
    k = n(over)
    s = np.linspace(0, np.pi / 2, k)[:, None]
    return np.concatenate([x[-k:] * np.cos(s) + x[:k] * np.sin(s), x[k:-k]])


def even(x):
    return x / np.sqrt((cut(x, 60) ** 2).mean())


def crystal():
    a = calm(even(stereo('sala_1_fonte.mp3', 4, 76)), 5, 0.8)
    b = calm(even(stereo('sala_1_fonte.mp3', 252, 350)), 5, 0.8)
    return circle(cut(join(a, b, 14), 60, 2600), 14)


def mast():
    a = calm(even(stereo('sala_2_fonte.wav', 10, 100)), 6, 0.8)
    b = calm(even(stereo('sala_2_fonte.wav', 139, 189)), 6, 0.8)
    return circle(cut(join(a, b, 16), 50, 3000), 16)


def whale():
    length = 168.0
    x = cut(stereo('sala_3_fonte.mp3', 92, 190), 90)
    e = envelope(x, 0.5)
    loud = e > np.percentile(e, 90) * 0.3
    edges = np.flatnonzero(np.diff(np.pad(loud.astype(int), 1)))
    spans = [(a, b) for a, b in zip(edges[::2], edges[1::2]) if n(0.9) < b - a < n(5)]
    out = np.zeros((n(length), 2))
    spots = [9.0, 33.0, 52.0, 84.0, 107.0, 139.0]
    picks = [spans[i] for i in np.linspace(0, len(spans) - 1, len(spots)).astype(int)]
    for at, (a, b) in zip(spots, picks):
        call = x[max(0, a - n(0.5)):b + n(0.8)]
        call = each(call, lambda y: speed(y, 0.52))
        k = n(2.2)
        call[:k] *= np.sin(np.linspace(0, np.pi / 2, k))[:, None] ** 2
        call[-k:] *= np.cos(np.linspace(0, np.pi / 2, k))[:, None] ** 2
        call = each(call / np.sqrt((call ** 2).mean()), lambda y: room(y, 9.0, 2.0, 1100))
        call = cut(call, 60, 1300)
        where = (n(at) + np.arange(len(call))) % len(out)
        out[where] += call / envelope(call, 0.5).max() * 1.0
    print('chamados', len(spans), [round((b - a) / rate, 1) for a, b in picks])
    return out


def harp():
    return circle(cut(calm(even(stereo('sala_7_fonte.wav', 24, 126)), 6, 0.8), 70, 3800), 16)


def guitars():
    x = stereo('menu_4_fonte.flac', 0, 112.17)
    k = n(3.5)
    x[-k:] *= np.cos(np.linspace(0, np.pi / 2, k))[:, None] ** 2
    x[:n(0.02)] *= np.linspace(0, 1, n(0.02))[:, None]
    return x


def ident(path, text):
    if os.path.exists(path): return
    open(path, 'w', newline='\n').write(re.sub('guid: \\w+', 'guid: ' + uuid.uuid4().hex, text))


def store(folder, name, x, level):
    x = x * (10 ** (level / 20) / np.sqrt((x ** 2).mean()))
    top = np.abs(x).max()
    if top > 0.9: x = np.where(np.abs(x) > 0.6, np.sign(x) * (0.6 + 0.32 * np.tanh((np.abs(x) - 0.6) / 0.32)), x)
    target = os.path.join(resources, folder)
    os.makedirs(target, exist_ok=True)
    path = os.path.join(target, name + '.ogg')
    with sf.SoundFile(path, 'w', rate, 2, format='OGG', subtype='VORBIS') as file:
        for i in range(0, len(x), 8192): file.write(x[i:i + 8192])
    sample = open(os.path.join(resources, 'FieldAudio', 'DeadzoneDrone', 'deadzonedrone_1.ogg.meta')).read()
    ident(path + '.meta', sample)
    ident(target + '.meta', open(os.path.join(resources, 'FieldAudio', 'WaveBreak.meta')).read())
    print(name, round(len(x) / rate, 1), 'pico', round(top, 2))


jobs = {
    'SecretRoomIslandRed': lambda: store('FieldAudio/SecretRoomIslandRed', 'secretroomislandred_1', crystal(), -24),
    'SecretRoomTundraRed': lambda: store('FieldAudio/SecretRoomTundraRed', 'secretroomtundrared_1', mast(), -24),
    'SecretRoomTundraBlue': lambda: store('FieldAudio/SecretRoomTundraBlue', 'secretroomtundrablue_1', whale(), -30),
    'SecretRoomDesertRed': lambda: store('FieldAudio/SecretRoomDesertRed', 'secretroomdesertred_1', harp(), -24),
    'DoisVioloes': lambda: store('Ambience/Menu', 'DoisVioloes', guitars(), -24)
}

if __name__ == '__main__':
    for name in sys.argv[1:]: jobs[name]()
