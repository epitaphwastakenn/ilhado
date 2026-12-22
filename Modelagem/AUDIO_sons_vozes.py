import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import thud, click
from AUDIO_sons_mundo import unit, power, snap, wander

sources = os.environ.get('SOM_FONTES', '')
cache = {}


def source(name):
    if name not in cache:
        cache[name], r = sf.read(os.path.join(sources, name + '.wav'))
        assert r == rate
    return cache[name]


def cut(name, a, b, pitch=1.0, bend=0.0):
    x = source(name)[n(a):n(b)].copy()
    k = min(n(0.03), len(x) // 4)
    x[:k] *= np.linspace(0, 1, k)
    k = min(n(0.09), len(x) // 3)
    x[-k:] *= np.linspace(1, 0, k)
    if bend:
        steps = pitch * 2 ** (np.linspace(bend / 2, -bend / 2, len(x)))
        path = np.cumsum(steps)
        path = path[path < len(x) - 1]
        return unit(np.interp(path, np.arange(len(x)), x))
    return unit(speed(x, pitch))


def throat(x, rasp=0.3, edge=0.35, grit=2.0):
    x = high(x, 65)
    e = np.sqrt(np.maximum(0, low(x ** 2, 24, 1)))
    e /= e.max() + 1e-9
    bright = band(drive(unit(x), 7), 1300, 6500)
    air = band(white(len(x) / rate + 0.01)[:len(x)], 900, 5200) * e ** 1.3
    return drive(unit(x) + unit(bright) * edge + unit(air) * rasp, grit)


def wetness(length, count, gain=0.2):
    out = blank(length)
    for i in range(count):
        d = A.rng.uniform(0.012, 0.045)
        f = A.rng.uniform(300, 1100)
        put(out, sweep(f * (1 + 0.8 * t(d) / d)) * env(d, 0.002, 0.002, d - 0.004), A.rng.random() * max(0.01, length - 0.06), gain * A.rng.uniform(0.3, 1))
    return out


def layered(x, count, gain=0.2):
    return x + wetness(len(x) / rate, count, gain)[:len(x)]


@sound('ZombieIdle')
def zombie_idle():
    m = 'Monster_growls'
    out = [throat(cut(m, 8.26, 9.0, 0.92), 0.35, 0.3), throat(cut(m, 5.42, 6.13, 0.86, 0.2), 0.35, 0.3), throat(cut(m, 33.55, 34.5, 1.0), 0.45, 0.3), throat(cut(m, 51.65, 53.03, 1.12, 0.15), 0.35, 0.3), throat(cut('Zombie_moan', 0.12, 2.0, 0.88), 0.3, 0.2, 1.5)]
    save('ZombieIdle', [layered(x, 9, 0.12) for x in out], level=0.2, fade=0.12)


@sound('ZombieAggro')
def zombie_aggro():
    m = 'Monster_growls'
    out = [throat(cut(m, 22.62, 24.16, 1.28, -0.25), 0.4, 0.6, 3), throat(cut(m, 24.93, 26.48, 1.2, -0.2), 0.4, 0.6, 3), throat(cut(m, 38.0, 39.51, 1.35, -0.3), 0.45, 0.6, 3), throat(cut(m, 35.53, 36.88, 1.3, 0.25), 0.45, 0.6, 3)]
    save('ZombieAggro', [layered(tight(x), 8, 0.12) for x in out], level=0.29, fade=0.12)


@sound('ZombieAttack')
def zombie_attack():
    m = 'Monster_growls'
    out = []
    for i, x in enumerate((cut(m, 27.18, 27.52, 1.05), cut(m, 6.81, 7.34, 1.15, 0.3), cut(m, 9.58, 10.16, 1.1, 0.3), cut('Monster_growls_2', 3.59, 4.14, 1.05, 0.3))):
        y = np.pad(tight(throat(x, 0.45, 0.6, 3)), (0, n(0.12)))
        put(y, take('EnemyAttack', i), 0.10, 0.4)
        put(y, unit(band(white(0.16), 500, 3200) * env(0.16, 0.07, 0.01, 0.08)), 0.02, 0.3)
        out.append(y)
    save('ZombieAttack', out, level=0.27, fade=0.06)


@sound('ZombieHurt')
def zombie_hurt():
    m = 'Monster_growls'
    out = [throat(cut(m, 27.18, 27.52, 1.4, 0.5), 0.5, 0.5, 2.5), throat(cut(m, 9.62, 10.05, 1.45, 0.5), 0.5, 0.5, 2.5), throat(cut(m, 6.85, 7.25, 1.4, 0.4), 0.5, 0.5, 2.5)]
    save('ZombieHurt', [tight(x) for x in out], level=0.24, fade=0.07)


@sound('ZombieDeath')
def zombie_death():
    m = 'Monster_growls'
    out = []
    for i, x in enumerate((cut(m, 20.1, 21.98, 1.22, 0.9), cut(m, 45.2, 47.12, 1.3, 1.0), cut(m, 14.0, 15.44, 1.1, 0.8))):
        y = throat(x, 0.4, 0.45, 2.5) * np.linspace(1, 0.35, len(x))
        y = np.pad(y, (0, n(0.35)))
        put(y, thud(0.4, 66, 0.09), len(x) / rate - 0.12, 0.8)
        put(y, speed(take('ImpactFlesh', i), 0.7), len(x) / rate - 0.12, 0.4)
        out.append(layered(y, 14, 0.15))
    save('ZombieDeath', out, level=0.26, fade=0.15)


def beast(x, under=0.45, reverb=0.12):
    sub = speed(x, 0.5)
    deep = np.zeros(max(len(x), min(len(sub), int(len(x) * 1.25))))
    put(deep, unit(sub)[:len(deep)] * np.linspace(1, 0, min(len(sub), len(deep))) ** 0.5, 0, under)
    put(deep, throat(x, 0.35, 0.55, 3), 0, 1.0)
    return room(deep, 0.9, reverb, 2200)[:len(deep) + n(0.35)]


@sound('MutantRoar')
def mutant_roar():
    out = [beast(cut('Monster_growls', 0.26, 2.23, 0.9)), beast(cut('Monster_growls_2', 19.8, 22.52, 1.0, -0.2)), beast(cut('Monster_growls', 47.86, 50.0, 0.95, 0.3))]
    save('MutantRoar', out, level=0.36, fade=0.3)


@sound('BossRoar')
def boss_roar():
    m, k = 'Monster_growls', 'Monster_growls_2'
    out = [beast(cut(m, 0.26, 2.23, 0.68), 0.6, 0.2), beast(cut(k, 19.8, 22.52, 0.78, -0.25), 0.6, 0.2), beast(cut(m, 47.86, 50.74, 0.82, 0.35), 0.6, 0.2), beast(cut(m, 28.0, 30.15, 0.74, -0.2), 0.6, 0.2)]
    save('BossRoar', out, level=0.4, fade=0.5)


@sound('BossDeath')
def boss_death():
    x = cut('Monster_growls_2', 23.21, 27.4, 0.95, 0.9)
    y = beast(x * np.linspace(1, 0.4, len(x)), 0.7, 0.25)
    y = np.pad(y, (0, n(0.9)))
    put(y, thud(0.9, 42, 0.25), len(x) / rate - 0.35, 1.0)
    save('BossDeath', y, level=0.38, fade=0.8)


@sound('EnemyGrowl')
def enemy_growl():
    m, k = 'Monster_growls', 'Monster_growls_2'
    spots = ((m, 3.6, 4.79, 1.0), (m, 16.1, 17.5, 1.05), (m, 40.31, 41.78, 1.1), (k, 0.42, 1.7, 0.95), (k, 16.81, 18.3, 1.05), (m, 30.85, 32.2, 1.0))
    save('EnemyGrowl', [throat(cut(*s), 0.25, 0.4, 2) for s in spots], level=0.24, fade=0.12)


@sound('WolfHowl')
def wolf_howl():
    out = []
    for p, length in ((1.0, 2.7), (1.12, 2.3)):
        f = curve([(0, 270), (0.18, 395), (0.5, 520), (length * 0.6, 535), (length * 0.85, 455), (length, 330)], length) * p
        f *= 1 + 0.008 * np.sin(2 * np.pi * 5.4 * t(length)) + 0.006 * (wander(length, 12, 1) - 1)
        phase = 2 * np.pi * np.cumsum(f) / rate
        x = sum(np.sin(phase * h) * g for h, g in ((1, 1), (2, 0.42), (3, 0.2), (4, 0.09), (5, 0.05)))
        x += power(band(white(length), 400, 1500)) * 0.05
        x *= curve([(0, 0), (0.12, 0.45), (0.5, 1), (length * 0.7, 0.85), (length, 0)], length)
        out.append(room(x, 2.0, 0.3, 1800)[:n(length + 1.3)])
    save('WolfHowl', out, level=0.24, fade=0.9)


@sound('BossSlam')
def boss_slam():
    out = []
    for k in range(3):
        p = [1, 0.93, 1.06][k]
        x = blank(1.6)
        put(x, thud(1.0, 44 * p, 0.24), 0, 1.0)
        put(x, speed(take('Explosion', k), 0.8 * p)[:n(1.2)] * drop(1.2, 0.3)[:n(1.2)], 0, 0.55)
        put(x, speed(take('ImpactStone', k), 0.45), 0, 0.6)
        at = 0.06
        for i in range(18):
            at += A.rng.exponential(0.045)
            put(x, speed(take('ImpactStone', i), A.rng.uniform(0.6, 1.4)), at, 0.4 * np.exp(-at / 0.45) * A.rng.random())
        out.append(room(x, 0.8, 0.14, 1800)[:n(2.1)])
    save('BossSlam', [drive(unit(x), 2.8) for x in out], level=0.46, fade=0.5)


@sound('Burrow')
def burrow():
    out = []
    for k in range(2):
        length = 1.3
        x = unit(band(brown(length), 60, 1100) * wander(length, 28, 0.9, 0.05) * env(length, 0.12, 0.5, 0.65))
        x += unit(band(white(length), 700, 4200) * wander(length, 18, 0.9, 0.02) * env(length, 0.1, 0.4, 0.75)) * 0.4
        for i in range(12):
            put(x, speed(take('ImpactDirt', i), A.rng.uniform(0.55, 1.1)), A.rng.random() * 0.9, 0.35)
        out.append(x)
    save('Burrow', out, level=0.28, fade=0.25)


@sound('IceCrack')
def ice_crack():
    out = []
    for k in range(3):
        x = blank(0.95)
        at = 0.0
        for i in range(12):
            f = A.rng.uniform(1700, 6800)
            put(x, ring(0.22, [f, f * 1.51, f * 2.23], A.rng.uniform(0.010, 0.045)), at, 0.55 * np.exp(-at / 0.3) * A.rng.uniform(0.4, 1))
            put(x, snap(A.rng.uniform(900, 3200), 0.006), at, 0.6 * np.exp(-at / 0.3) * A.rng.uniform(0.4, 1))
            at += A.rng.exponential(0.035)
        put(x, thud(0.22, 150, 0.035), 0, 0.6)
        out.append(room(x, 0.5, 0.12, 6000)[:n(1.2)])
    save('IceCrack', out, level=0.24, fade=0.3)


@sound('Missile')
def missile():
    out = []
    for k in range(2):
        length = 0.95
        x = unit(band(brown(length), 90, 2200)) * curve([(0, 0), (0.03, 1), (0.3, 0.6), (0.95, 0)], length)
        x += unit(band(white(length), 900, 6500)) * curve([(0, 0), (0.05, 0.8), (0.95, 0)], length) * 0.5
        put(x, thud(0.25, 90, 0.06), 0, 0.8)
        out.append(drive(x, 1.5))
    save('Missile', out, level=0.28, fade=0.2)


@sound('Thunder')
def thunder():
    x = [sf.read(os.path.join(bank, 'ThunderNear', 'thundernear_%d.ogg' % i))[0] for i in (1, 2, 3)]
    save('Thunder', x, level=0.4, peak=0.84, fade=0.5)
