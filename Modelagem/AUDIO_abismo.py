from AUDIO_sons_web_lume import *
from AUDIO_sons_web_nadir import hollow
import re

resources = os.path.join(here, '..', 'Assets', 'Resources')
tunnel = 'fsd_160135'
chapel = 'fsd_161588'


def meta_text(quality):
    return meta % (uuid.uuid4().hex, quality)


def store(folder, name, x, level, peak=0.9, quality='0.65', fade=0.0):
    x = np.asarray(x, dtype=float)
    x = x - x.mean(0)
    x = x * 10 ** (level / 20) / np.sqrt((x ** 2).mean())
    over = np.abs(x).max()
    if over > peak: x = np.where(np.abs(x) > 0.6 * peak, np.sign(x) * peak * (0.6 + 0.4 * np.tanh((np.abs(x) / peak - 0.6) / 0.4)), x)
    if fade:
        k = n(fade)
        ramp = np.cos(np.linspace(0, np.pi / 2, k)) ** 2
        x[-k:] *= ramp if x.ndim == 1 else ramp[:, None]
        k = 64
        x[:k] *= np.linspace(0, 1, k) if x.ndim == 1 else np.linspace(0, 1, k)[:, None]
    target = os.path.join(resources, folder)
    os.makedirs(target, exist_ok=True)
    if not os.path.exists(target + '.meta'): ident(target + '.meta', 'fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % uuid.uuid4().hex)
    path = os.path.join(target, name + '.ogg')
    with sf.SoundFile(path, 'w', rate, 1 if x.ndim == 1 else 2, format='OGG', subtype='VORBIS', compression_level=0.4) as out:
        for i in range(0, len(x), 8192): out.write(x[i:i + 8192])
    ident(path + '.meta', meta_text(quality))
    print(name, '%.1fs' % (len(x) / rate), 'pico %.2f' % np.abs(x).max(), flush=True)


def pair(make):
    return np.stack([make(0), make(1)], 1)


def bed(key, a, b, pitch, size, side, lo=None, hi=None, order=2):
    x = fill(web(key, a, b, pitch), size + 14)
    x = np.roll(x, -n(side * 6.3))[:n(size)]
    if lo: x = high(x, lo, order)
    if hi: x = low(x, hi, order)
    return power(x)


impulses = {}


def space(x, key, amount, pitch=1.0, tone=6000):
    used.add(key)
    name = (key, pitch, tone)
    if name not in impulses:
        ir = low(web(key, 0.0, None, pitch), tone)
        impulses[name] = ir / np.sqrt((ir ** 2).sum())
    ir = impulses[name]
    if x.ndim == 1: return x + amount * fftconvolve(x, ir)[:len(x)]
    return np.stack([x[:, k] + amount * fftconvolve(x[:, k], np.roll(ir, k * 97) if k else ir)[:len(x)] for k in range(2)], 1)


def throw(x, key=tunnel, dry=0.25, length=5.0, pitch=1.0, tone=5000, gap=0.0):
    out = np.zeros(n(length))
    put(out, x, 0, 1.0)
    space(out, key, 0.0, pitch, tone)
    wet = fftconvolve(out, impulses[(key, pitch, tone)])[:n(length)]
    wet = np.concatenate([np.zeros(n(gap)), wet])[:n(length)]
    return unit(dry * unit(out) + unit(wet))


def calm(x, seconds, share):
    p = (x ** 2).mean(1) if x.ndim > 1 else x ** 2
    w = n(seconds)
    c = np.cumsum(np.pad(np.pad(p, (w, w), 'reflect'), (1, 0)))
    e = np.sqrt(np.maximum((c[w:] - c[:-w]) / w, 1e-14))[w // 2:w // 2 + len(x)]
    middle = np.median(e)
    ride = (middle / np.maximum(e, middle * 0.08)) ** share
    return x * (ride[:, None] if x.ndim > 1 else ride)


def deep(x, size, hi, gain, cut=0.1):
    level = np.sqrt((x ** 2).mean())
    for k in range(2): x[:, k] += power(low(brown(size), hi, 3)) * drift(size, cut, 0.6, 0.3) * level * gain
    return x


def drift(size, cut, depth, floor=0.05):
    return wander(size, cut, depth, floor)


def lay(out, x, at, gain, pan=0.0):
    angle = (pan + 1) * np.pi / 4
    put(out[:, 0], x, at, gain * np.cos(angle))
    put(out[:, 1], x, at, gain * np.sin(angle))


def ring_over(out, x, at, gain, pan=0.0):
    angle = (pan + 1) * np.pi / 4
    where = (n(at) + np.arange(len(x))) % len(out)
    out[where, 0] += x * gain * np.cos(angle)
    out[where, 1] += x * gain * np.sin(angle)


def circle(x, over):
    k = n(over)
    s = np.linspace(0, np.pi / 2, k)[:, None] if x.ndim > 1 else np.linspace(0, np.pi / 2, k)
    return np.concatenate([x[-k:] * np.cos(s) + x[:k] * np.sin(s), x[k:-k]])


def droplet(k, pitch=1.0):
    spots = ((0.31, 0.7), (1.0, 1.35), (1.56, 1.95), (2.07, 2.45), (2.63, 3.0), (3.24, 3.6), (3.8, 4.15))
    a, b = spots[k % 7]
    return rises(high(web('fsd_273331', a, b, pitch), 350), (0, 1), (0.6, 0.8), (1, 0))


def cave_drop(k, pitch=1.0):
    spots = (0.92, 5.4, 9.68, 13.55, 17.25, 20.95)
    a = spots[k % 6]
    return high(web('fsd_240607', a, a + 2.6, pitch, 0, 0.8), 250)


def hollow_air():
    length, over = 92.0, 10.0
    size = length + over
    def side(k):
        x = bed('wc_Howling_wind', 6, 46, 0.36, size, k, 40, 300) * drift(size, 0.10, 0.7, 0.25) * 0.55
        x += bed('fsd_213037', 1, 25, 0.5, size, k, 34, 260) * drift(size, 0.08, 0.6, 0.3) * 0.7
        x += bed('fsd_383732', 0.5, 25, 0.5, size, k, 60, 700) * 0.28 * drift(size, 0.12, 0.4, 0.5)
        x += bed('fsd_410369', 0.6, 4.4, 0.5, size, k, 150, 900) * drift(size, 0.09, 0.95, 0.0) * 0.16
        return x
    x = deep(space(pair(side), tunnel, 0.55, 0.8, 1800), size, 110, 1.15)
    halo = blank(size)
    for i, (p, g) in enumerate(((0.375, 1.0), (0.5, 0.6), (0.5625, 0.5), (0.75, 0.35))): halo += glass(size, p, i * 1.7) * drift(size, 0.06 + 0.02 * i, 0.95, 0.0) * g
    halo = power(low(halo, 1400)) * 0.13
    x[:, 0] += halo
    x[:, 1] += np.roll(halo, n(0.031))
    store('Ambience/Loops', 'ArDoAbismo', circle(x, over), -21.5)


def hollow_night():
    length, over = 96.0, 10.0
    size = length + over
    def side(k):
        x = bed('wc_Howling_wind', 10, 46, 0.55, size, k + 0.4, 120, 900) * drift(size, 0.12, 0.8, 0.1) * 0.35
        for i, (p, g) in enumerate(((0.5, 0.8), (0.75, 0.7), (0.9375, 0.35), (1.125, 0.4), (1.5, 0.22))): x += power(glass(size, p * (1.0015 if k else 0.9985), i * 1.4 + k * 0.7)) * drift(size, 0.07 + 0.015 * i, 0.95, 0.0) * g * 0.34
        return x
    x = pair(side)
    for i in range(26):
        ding = tink(i, A.rng.choice((0.375, 0.5, 0.5625, 0.75, 1.0)), 1.6)
        soft_ding = low(high(ding, 300), 2600)
        lay(x, reverse(soft_ding) if i % 3 == 0 else soft_ding, A.rng.uniform(0, size - 5), A.rng.uniform(0.2, 0.7), A.rng.uniform(-0.9, 0.9))
    for i, at in enumerate((14.0, 41.0, 69.0)): lay(x, whale(i * 2 + 1, 0.2, 0.1), at, 0.55, (-0.7, 0.6, -0.2)[i])
    x = space(x, tunnel, 1.1, 0.85, 3200)
    store('Ambience/Loops', 'AbismoNoite', circle(x, over), -23)


def lake():
    length, over = 84.0, 8.0
    size = length + over
    def side(k):
        x = bed('fsd_390287', 5.5, 23, 0.72, size, k, 110, 3400) * 0.8 * drift(size, 0.25, 0.6, 0.2)
        x += bed('fsd_279047', 1, 10.5, 0.7, size, k, 70, 2200) * 0.55 * drift(size, 0.2, 0.7, 0.15)
        x += bed('fsd_258376', 0.2, 11.4, 0.55, size, k, 50, 600) * 0.3
        return x
    x = pair(side)
    for i in range(30): lay(x, droplet(i, A.rng.uniform(0.6, 1.1)), A.rng.uniform(0, size - 3), A.rng.uniform(0.3, 1.1), A.rng.uniform(-0.9, 0.9))
    x = space(x, tunnel, 0.5, 0.9, 3000)
    store('Ambience/Loops', 'Lago', circle(x, over), -21.5)


def far_falls():
    length, over = 78.0, 8.0
    size = length + over
    def side(k):
        x = bed('fsd_383732', 0.5, 25, 0.66, size, k, 45, 1100) * drift(size, 0.15, 0.3, 0.6)
        x += bed('fsd_348826', 2, 25, 0.8, size, k, 200, 2000) * 0.3 * drift(size, 0.2, 0.5, 0.4)
        x += bed('fsd_130369', 0.2, 10.7, 0.6, size, k, 120, 900) * 0.3
        return x
    x = space(pair(side), tunnel, 0.7, 0.8, 1500)
    store('Ambience/Loops', 'QuedasLonge', circle(x, over), -21.5)


def grove():
    length, over = 88.0, 9.0
    size = length + over
    def side(k):
        x = bed('fsd_31580', 0.5, 9.5, 0.42, size, k, 160, 1500) * 0.42 * drift(size, 0.14, 0.95, 0.02)
        x += bed('fsd_38574', 0.5, 10, 0.5, size, k, 260, 2200) * 0.32 * drift(size, 0.12, 0.8, 0.1)
        x += bed('fsd_271331', 1, 18, 0.62, size, k, 160, 1300) * 0.22 * drift(size, 0.2, 0.9, 0.05)
        x += bed('wc_Howling_wind', 8, 44, 0.5, size, k, 60, 380) * 0.4
        x += bed('fsd_43152', 0.5, 24, 0.8, size, k, 300, 2600) * 0.16
        return x
    x = pair(side)
    for i in range(34):
        a, b = chirps[i % 6]
        call = shape(low(web('fsd_43823', a, b, A.rng.uniform(0.24, 0.36), 0.2, 0.08), 3600), ((0, 0), (0.2, 1), (1, 0)))
        start = A.rng.uniform(0, size - 4)
        pan = A.rng.uniform(-0.95, 0.95)
        for j in range(A.rng.integers(1, 4)): lay(x, call, start + 0.42 * j, A.rng.uniform(0.12, 0.4), pan)
    for i in range(12): lay(x, icy(i, 0.5, 0.2), A.rng.uniform(0, size - 2), A.rng.uniform(0.1, 0.4), A.rng.uniform(-0.8, 0.8))
    x = space(x, tunnel, 0.6, 1.0, 3400)
    store('Ambience/Loops', 'Bosque', circle(x, over), -22)


def hamlet():
    length, over = 82.0, 8.0
    size = length + over
    def side(k):
        x = bed('fsd_400900', 1.5, 25, 0.9, size, k, 260, 7000) * 0.4
        x += bed('fsd_204531', 0.3, 9.5, 0.8, size, k, 120, 3000) * 0.3 * drift(size, 0.25, 0.8, 0.1)
        x += bed('wc_WWS_Waterwheel', 8, 90, 0.7, size, k, 90, 900) * 0.3
        x += bed('fsd_327771', 2, 9.6, 0.6, size, k, 90, 700) * 0.42 * drift(size, 0.12, 0.8, 0.1)
        return x
    x = pair(side)
    beat = 2.35
    for i in range(int(size / beat)): lay(x, low(planks(i, 0.55)[:n(0.7)], 700), i * beat, 0.16, 0.65)
    chime = low(high(web('fsd_399538', 8, 26, 0.7), 500), 4200)
    for at, a, pan in ((9.0, 0.0, -0.6), (37.0, 7.0, 0.4), (63.0, 13.0, -0.3)): lay(x, rises(chime[n(a):n(a + 7)], (0, 0), (0.2, 1), (0.7, 0.8), (1, 0)), at, 0.3, pan)
    x = space(x, tunnel, 0.35, 1.2, 3400)
    store('Ambience/Loops', 'Vila', circle(x, over), -22.5)


def castle_room():
    length, over = 90.0, 10.0
    size = length + over
    def side(k):
        x = bed('fsd_256862', 1, 24, 0.55, size, k, 60, 620) * 0.6 * drift(size, 0.09, 0.7, 0.2)
        x += bed('fsd_113173', 0.3, 11, 0.5, size, k, 70, 520) * 0.32 * drift(size, 0.07, 0.9, 0.05)
        x += bed('fsd_327771', 3.4, 9.6, 0.5, size, k, 120, 900) * 0.25 * drift(size, 0.1, 0.95, 0.0)
        return x
    x = pair(side)
    for i in range(11): lay(x, cave_drop(i, A.rng.uniform(0.6, 0.8)), A.rng.uniform(0, size - 4), A.rng.uniform(0.15, 0.5), A.rng.uniform(-0.9, 0.9))
    x = deep(space(x, chapel, 0.9, 0.7, 2400), size, 130, 1.0)
    store('Ambience/Loops', 'Castelo', circle(x, over), -22.5)


def nadir_drone():
    length, over = 34.0, 5.0
    size = length + over
    x = power(low(high(fill(web('fsd_341609', 1, 7.4, 0.5), size), 38), 420)) * 0.8
    x += power(low(fill(web('fsd_155463', 2, 18, 0.5), size), 380)) * 0.7 * drift(size, 0.25, 0.6, 0.2)
    x += power(low(glass(size, 0.315) + glass(size, 0.334, 5), 900)) * 0.32 * drift(size, 0.2, 0.7, 0.1)
    x += power(low(high(fill(web('fsd_164747', 15.2, 26, 0.35), size), 60), 600)) * 0.3 * drift(size, 0.5, 0.9, 0.0)
    x += power(low(high(fill(web('fsd_321697', 1.2, 3.2, 0.22), size), 120), 900)) * 0.22 * drift(size, 0.3, 0.95, 0.0)
    pulse = t(size)
    beat = np.maximum(0, np.sin(2 * np.pi * pulse / (size - over) * 13)) ** 6
    x += power(low(brown(size), 75)) * (0.35 + 0.9 * beat)
    store('Ambience/Loops', 'ZumbidoNadir', circle(space(unit(x), tunnel, 0.3, 0.8, 1200), over), -18.5)


def shots(prefix, sounds, fade=1.0, level=-18.5):
    for i, x in enumerate(sounds): store('Ambience/OneShots', '%s_%d' % (prefix, i + 1), x, level, 0.8, '0.8', fade)


def far_drips():
    out = []
    for k in range(6):
        x = blank(1.2)
        put(x, cave_drop(k, (0.8, 0.95, 0.7, 1.05, 0.85, 0.75)[k])[:n(1.0)], 0, 0.7)
        put(x, droplet(k, (0.7, 0.85, 0.6, 0.9, 0.75, 0.65)[k]), 0, 0.6)
        if k % 2: put(x, droplet(k + 2, 1.0), 0.42, 0.25)
        out.append(throw(x, tunnel, 0.6, 5.2, 1.0, 5200, 0.03))
    shots('GotaLonge', out, 1.8, -23)


def falling_pebbles():
    out = []
    for k in range(4):
        x = blank(3.2)
        at = 0.0
        gap = (0.34, 0.42, 0.28, 0.38)[k]
        for i in range(11):
            put(x, high(hit('fsd_93959', blocks[(i + k * 3) % 10], 0.2, 1.5 + 0.06 * i), 250), at, 0.9 * 0.86 ** i)
            put(x, high(hit('fsd_164747', (0.55, 1.7, 5.4, 7.35, 9.85, 11.8)[(i + k) % 6], 0.15, 1.1), 300), at + 0.02, 0.6 * 0.86 ** i)
            at += gap
            gap *= 0.82
        out.append(throw(x, tunnel, 1.4, 6.4, 1.0, 4200, 0.02))
    shots('Pedrinha', out, 2.2, -20)


def rock_slides():
    out = []
    for k in range(3):
        x = blank(5.5)
        put(x, boom(k * 3, 0.3, 1.6, 700), 0.1, 1.0)
        put(x, scatter(5.0, rubble(), 60, 1.3, (0.35, 0.9), (0.3, 1.0), 0.0, 0.3), 0.05, 0.9)
        put(x, rises(low(high(web('fsd_164747', 15.2, 25, 0.5), 60), 900)[:n(5.0)], (0, 0), (0.12, 1), (0.5, 0.5), (1, 0)), 0, 0.5)
        put(x, thud(2.0, 34, 0.5), 0.1, 0.6)
        out.append(throw(low(x, 1500), tunnel, 0.3, 11.0, 0.75, 1400, 0.1))
    shots('Desabamento', out, 3.5, -20)


def lume_glints():
    out = []
    for k in range(5):
        x = blank(3.0)
        scale = ((0.5, 0.75, 1.0, 1.125), (0.75, 0.5625, 0.5, 0.375), (0.5, 0.5625, 0.75, 1.0), (1.0, 0.75, 0.9375, 0.5), (0.375, 0.5, 0.75, 1.5))[k]
        for i, p in enumerate(scale): put(x, low(tink(i + k, p, 1.4), 3400), 0.28 * i + 0.03 * k, 0.8 * 0.85 ** i)
        put(x, rises(low(glass(2.8, scale[0], k), 1600), (0, 0), (0.4, 1), (1, 0)), 0, 0.35)
        out.append(throw(x, tunnel, 0.35, 7.5, 1.0, 3800, 0.03))
    shots('Lume', out, 2.8, -21)


def colonies():
    out = []
    for k in range(3):
        length = 4.2
        x = blank(length)
        for i in range(10):
            at = A.rng.uniform(0, 0.8)
            step = A.rng.uniform(0.07, 0.1)
            level = A.rng.uniform(0.3, 1.0)
            wing = A.rng.integers(20)
            while at < length - 0.2:
                put(x, flap(wing, A.rng.uniform(0.85, 1.2)), at, level * np.sin(np.pi * at / length) ** 1.4)
                at += step * A.rng.uniform(0.9, 1.12)
                wing += 1
        for i in range(16): put(x, chirp(i + k, A.rng.uniform(0.6, 1.0), 0.4)[:n(0.18)], A.rng.uniform(0.3, length - 0.8), A.rng.uniform(0.15, 0.5))
        out.append(throw(low(x, 5200), tunnel, 0.3, 8.0, 1.0, 3600, 0.04))
    shots('Revoada', out, 2.6, -20)


def earth_groans():
    out = []
    for k in range(3):
        x = blank(7.0)
        put(x, rises(low(high(web('fsd_352374', (0.6, 6.2, 12.6)[k], (3.0, 8.8, 15.2)[k], 0.3, (0.2, -0.2, 0.25)[k], 0.3), 30), 420)[:n(6.8)], (0, 0), (0.35, 1), (0.6, 0.9), (1, 0)), 0, 0.8)
        put(x, rises(low(whale(k * 2, 0.11, (0.3, -0.3, 0.2)[k]), 600), (0, 0), (0.4, 1), (1, 0)), 0.8, 1.0)
        put(x, rises(low(high(web('fsd_390188', (2, 6, 9)[k], (4.4, 8.4, 11.4)[k], 0.4), 60), 700)[:n(6.0)], (0, 0), (0.4, 1), (1, 0)), 0.4, 0.4)
        put(x, rises(grind(k * 6, 5.5, 0.4, 500), (0, 0), (0.4, 1), (1, 0)), 0.5, 0.35)
        out.append(throw(x, tunnel, 0.3, 13.0, 0.7, 900, 0.12))
    shots('Gemido', out, 4.0, -19)


def far_bells():
    out = []
    for k in range(2):
        x = blank(9.0)
        strokes = ((0.0,), (0.0, 3.1))[k]
        for i, at in enumerate(strokes): put(x, low(trim(web('fsd_144495', 0.0, 6.0, 0.62), 5.5, 4.5) + 0.6 * trim(web('fsd_144493', 0.0, 6.0, 0.496), 5.5, 4.5), 1500), at, 1.0 - 0.25 * i)
        out.append(throw(x, tunnel, 0.16, 14.0, 0.8, 1500, 0.16))
    shots('SinoLonge', out, 5.0, -21)


def croakers():
    out = []
    for k in range(5):
        x = blank(2.2)
        for i in range((2, 3, 1, 4, 2)[k]):
            frog = tidy('nps_nri-PigFrogEvergladesNP', (0.68, 0.98)[i % 2], (0.92, 1.2)[i % 2], (0.2, 0.6), 0.92, pitch=(0.55, 0.7, 0.42, 0.85, 0.48)[k])
            put(x, high(frog, 110), 0.42 * i, 1.0 - 0.12 * i)
            put(x, low(hollow(high(frog, 200), 1.2, 0.6), 2400), 0.42 * i, 0.4)
        out.append(throw(x, tunnel, 0.7, 4.6, 1.1, 3000, 0.02))
    shots('Coaxo', out, 1.6, -21)


def spore_sighs():
    out = []
    for k in range(4):
        x = blank(2.4)
        put(x, low(unit(take('FungusPuff', k)), 2600), 0, 0.8)
        put(x, rises(low(high(web('fsd_273979', (0.2, 2.2)[k % 2], (1.8, 4.6)[k % 2], (0.5, 0.42, 0.45, 0.55)[k]), 160), 1500)[:n(2.2)], (0, 0), (0.3, 1), (1, 0)), 0.05, 0.5)
        for i in range(4): put(x, low(tink(i + k, A.rng.choice((0.75, 1.0, 1.125, 1.5)), 0.8), 3000), 0.3 + 0.16 * i, 0.12)
        out.append(throw(x, tunnel, 0.7, 4.8, 1.1, 2800, 0.02))
    shots('Esporo', out, 1.8, -21.5)


def castle_halls():
    out = []
    makers = (
        lambda x: (put(x, planks(1, 0.55), 0, 0.9), put(x, squeak(2, 0.3), 0.7, 0.6)),
        lambda x: put(x, links(1.6, 9, (0.5, 0.75), 3, 0.5), 0.1, 0.9),
        lambda x: (put(x, low(hit('fsd_94173', 11.72, 0.8, 0.45), 1200), 0.1, 1.0), put(x, thud(0.7, 62, 0.13), 0.1, 0.6)),
        lambda x: (put(x, high(tidy('fsd_336888', 3.2, 5.4, (9.0, 9.7), 0.7, pitch=0.8), 150), 0, 0.8),),
        lambda x: [put(x, plated(i * 2, 1.0 - 0.03 * i, 0.2), 0.62 * i, 0.5 + 0.06 * i) for i in range(4)],
        lambda x: (put(x, high(web('wc_WWS_Towerclock', 36.95, 39.4, 0.8), 90), 0.0, 0.9),),
        lambda x: (put(x, high(tidy('wc_Stone_age_mill', 3.0, 5.6, (0.3, 1.6), 0.7, pitch=0.6), 90), 0.0, 0.9),)
    )
    for k, make in enumerate(makers):
        x = blank(4.6)
        make(x)
        out.append(throw(low(x, 3000), chapel, 0.25, 8.0, 0.75, 2600, 0.05))
    shots('Salao', out, 2.6, -21)


def chants():
    out = []
    source = 'wc_Lamentation_III'
    phrases = ((17.0, 28.0), (45.5, 55.0), (213.0, 224.0))
    for k, (a, b) in enumerate(phrases):
        x = low(high(web(source, a, b, 0.72, 0, 1.2), 90), 1500)
        x = x + 0.45 * np.concatenate([np.zeros(n(0.09)), low(high(web(source, a, b, 0.72 * 0.5, 0, 1.2), 60), 900)])[:len(x)]
        x = rises(x, (0, 0), (0.08, 1), (0.9, 1), (1, 0))
        out.append(throw(x, tunnel, 0.12, len(x) / rate + 5.0, 0.8, 1500, 0.08))
    shots('Canto', out, 4.5, -22.5)


def boards():
    out = []
    for k in range(5):
        x = blank(2.4)
        if k < 3:
            put(x, squeak(k, (0.62, 0.55, 0.7)[k]), 0.0, 0.8)
            put(x, squeak(k + 1, (0.52, 0.6, 0.5)[k]), 0.85, 0.6)
            put(x, low(hit('fsd_124430', (4.0, 6.85, 19.83)[k], 0.2, 0.7), 1600), 0.6, 0.4)
        elif k == 3:
            for i in range(3): put(x, low(hit('fsd_124430', (4.0, 6.85, 16.65)[i], 0.25, 0.6), 1400), 0.0 + 0.55 * i, 0.9 - 0.2 * i)
        else: put(x, low(high(web('fsd_399538', 13.9, 16.4, 0.8), 500), 4200), 0, 0.8)
        out.append(throw(x, tunnel, 0.9, 4.4, 1.3, 3400, 0.02))
    shots('Tabuleta', out, 1.6, -21.5)


def load_stereo(name, a, b):
    import av
    import json
    index = json.load(open(os.environ['SOM_MUSICA'] + '/idx/meta.json', encoding='utf8'))
    title, file = [(title, v['file']) for title, v in index.items() if name in title][0]
    used.add('wc_' + re.sub('[^A-Za-z0-9]+', '_', title.rsplit('.', 1)[0]).strip('_'))
    box = av.open(os.environ['SOM_MUSICA'] + '/src/' + file)
    pull = av.AudioResampler(format='fltp', layout='stereo', rate=rate)
    parts, got = [], 0
    for frame in box.decode(box.streams.audio[0]):
        for block in pull.resample(frame):
            parts.append(block.to_ndarray())
            got += parts[-1].shape[1]
        if got > (b + 1) * rate: break
    return np.concatenate(parts, 1).astype(float).T[n(a):n(b)]


def piece(name, source, a, b, tone, hall, fades):
    x = load_stereo(source, a, b)
    x = np.stack([high(low(x[:, k], tone), 38) for k in range(2)], 1)
    x = np.concatenate([x, np.zeros((n(5.0), 2))])
    x = calm(x / np.abs(x).max(), 9.0, 0.45)
    k = n(fades[0])
    x[:k] *= np.sin(np.linspace(0, np.pi / 2, k))[:, None] ** 2
    k = n(fades[1])
    end = n(b - a)
    x[end - k:end] *= np.cos(np.linspace(0, np.pi / 2, k))[:, None] ** 2
    x[end:] = 0
    store('Ambience/Castle', name, space(x, chapel, hall, 0.8, 3000), -24, 0.9, '0.7', 3.0)


def secret_blue():
    length = 104.0
    x = np.zeros((n(length), 2))
    phrases = (('fsd_415388', 0.1, 8.2, 3.0, -0.35), ('fsd_415397', 5.8, 15.0, 24.0, 0.3), ('fsd_415388', 13.1, 25.0, 45.0, -0.2), ('fsd_415394', 9.6, 17.0, 71.0, 0.4), ('fsd_415388', 8.2, 13.0, 88.0, 0.0))
    for key, a, b, at, pan in phrases: ring_over(x, throw(rises(low(high(web(key, a, b, 0.75, 0, 1.0), 90), 3200), (0, 0.6), (0.02, 1), (0.85, 1), (1, 0)), tunnel, 0.5, (b - a) / 0.75 + 7.0, 0.9, 2600, 0.04), at, 0.8, pan)
    for i in range(20): ring_over(x, throw(cave_drop(i, A.rng.uniform(0.7, 1.0))[:n(1.0)], tunnel, 0.5, 5.0, 1.0, 4200), A.rng.uniform(0, length), A.rng.uniform(0.1, 0.35), A.rng.uniform(-0.8, 0.8))
    size = length + 10
    air = space(pair(lambda k: bed('wc_Howling_wind', 8, 46, 0.5, size, k, 60, 380) * drift(size, 0.1, 0.6, 0.3)), tunnel, 0.4, 0.8, 1200)
    x += circle(air, 10.0)[:len(x)] * 0.05
    store('FieldAudio/SecretRoomCavernBlue', 'secretroomcavernblue_1', x, -26, 0.9, '0.7')


def secret_yellow():
    length, over = 120.0, 14.0
    source = 'fsd_255319'
    size = length + over
    x = np.zeros((n(size), 2))
    spans = ((0.3, 6.2), (6.4, 13.0), (13.0, 20.2), (20.2, 24.6))
    at = 0.0
    i = 0
    while at < size:
        a, b = spans[i % 4]
        voices = low(high(web(source, a, b, 0.5, 0, 1.6), 70), 1500)
        k = n(1.8)
        voices[:k] *= np.sin(np.linspace(0, np.pi / 2, k)) ** 2
        lay(x, voices, at, 0.8, (-0.35, 0.35, -0.1, 0.2)[i % 4])
        at += len(voices) / rate - 1.6
        i += 1
    x = calm(space(x, tunnel, 2.2, 0.7, 1500), 8.0, 0.55)
    x += pair(lambda k: bed('fsd_256862', 1, 24, 0.5, size, k, 60, 420) * drift(size, 0.08, 0.7, 0.2)) * 0.02 * np.abs(x).max()
    store('FieldAudio/SecretRoomCavernYellow', 'secretroomcavernyellow_1', circle(x, over), -26, 0.9, '0.7')


def secret_red():
    length, over = 112.0, 12.0
    size = length + over
    def side(k):
        x = blank(size)
        for i, (p, g) in enumerate(((0.25, 1.0), (0.375, 0.7), (0.397, 0.4), (0.5, 0.5), (0.75, 0.3))): x += power(glass(size, p * (1.002 if k else 0.998), i * 1.2 + k)) * drift(size, 0.05 + 0.014 * i, 0.95, 0.02) * g
        x += bed('fsd_155463', 2, 26, 0.6, size, k, 40, 700) * 0.5 * drift(size, 0.07, 0.9, 0.05)
        x += bed('fsd_79648', 5, 21, 0.5, size, k, 60, 800) * 0.35 * drift(size, 0.06, 0.95, 0.0)
        return x
    x = pair(side)
    choir = low(web('fsd_376671', 5, 21, 0.62, 0, 4.0), 1400)
    choir[:n(4)] *= np.linspace(0, 1, n(4))
    for at, pan in ((16.0, -0.3), (58.0, 0.3), (92.0, 0.0)): lay(x, choir, at, 1.5, pan)
    x = space(x, tunnel, 1.0, 0.7, 1800)
    store('FieldAudio/SecretRoomCavernRed', 'secretroomcavernred_1', circle(x, over), -25, 0.9, '0.7')


jobs = {
    'ArDoAbismo': hollow_air, 'AbismoNoite': hollow_night, 'Lago': lake, 'QuedasLonge': far_falls, 'Bosque': grove, 'Vila': hamlet, 'Castelo': castle_room, 'ZumbidoNadir': nadir_drone,
    'GotaLonge': far_drips, 'Pedrinha': falling_pebbles, 'Desabamento': rock_slides, 'Lume': lume_glints, 'Revoada': colonies, 'Gemido': earth_groans, 'SinoLonge': far_bells, 'Coaxo': croakers, 'Esporo': spore_sighs, 'Salao': castle_halls, 'Canto': chants, 'Tabuleta': boards,
    'SalaoOco': lambda: piece('SalaoOco', 'Crumbling_Castle', 3.0, 118.0, 5200, 0.35, (6.0, 14.0)),
    'PedraEArco': lambda: piece('PedraEArco', 'Abundant_Decay', 24.0, 128.0, 4800, 0.4, (7.0, 14.0)),
    'SecretRoomCavernBlue': secret_blue, 'SecretRoomCavernYellow': secret_yellow, 'SecretRoomCavernRed': secret_red
}


if __name__ == '__main__':
    for name in sys.argv[1:] or list(jobs):
        A.rng = np.random.default_rng(sum(map(ord, name)))
        jobs[name]()
