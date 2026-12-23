import sys
from AUDIO_sons import *


def blade(seconds, start, peak, end, body=0.0, shine=0.3):
    time = np.linspace(0, 1, n(seconds))
    shape = np.sin(np.pi * np.clip(time, 0, 1) ** 0.72) ** 2.4
    middle = np.interp(time, [0, 0.45, 1], [start, peak, end])
    noise = white(seconds)
    out = np.zeros(len(noise))
    size = n(0.012)
    for i in range(0, len(noise) - size, size // 2):
        k = middle[i]
        piece = noise[i:i + size * 2]
        if len(piece) < 32: break
        cut = band(piece, k * 0.7, k * 1.45)
        window = np.hanning(len(cut))
        out[i:i + len(cut)] += cut * window
    out = out * shape / max(1e-9, np.abs(out).max())
    if body > 0: out += low(brown(seconds), 260) * shape * body
    if shine > 0:
        tone = ring(seconds, [3120, 4630, 6870], 0.22, [0.5, 0.35, 0.2]) * shape
        out += tone * shine * 0.12
    return out


def steel(seconds, base, tau, bright=1.0):
    ratios = [1, 1.47, 2.09, 2.56, 3.39, 4.08, 5.2, 6.7]
    return ring(seconds, [base * r * (1 + rng.uniform(-0.01, 0.01)) for r in ratios], tau, [1, 0.8, 0.9 * bright, 0.6, 0.7 * bright, 0.4, 0.4 * bright, 0.25 * bright])


def thud(seconds, high_cut, start, stop):
    return sweep(np.linspace(start, stop, n(seconds))) * drop(seconds, seconds / 4) + low(white(seconds), high_cut) * drop(seconds, seconds / 7) * 0.7


def meat(seconds=0.24):
    wet = band(white(seconds), 260, 1900) * drop(seconds, 0.035)
    slap = band(white(seconds), 1800, 6200) * drop(seconds, 0.014)
    return wet * 0.9 + slap * 0.45 + thud(seconds, 500, 150, 62) * 0.8


@sound('SwordSwing')
def sword_swing():
    save('SwordSwing', [blade(0.27, 900, p, 1000, 0.1, 0.5) for p in (3300, 3700, 2950, 3500)], level=0.2)


@sound('SwordHeavy')
def sword_heavy():
    save('SwordHeavy', [blade(0.44, 420, p, 480, 0.5, 0.35) for p in (1900, 1650, 2100)], level=0.26)


@sound('SwordReady')
def sword_ready():
    out = []
    for base in (2350, 2600):
        x = blank(0.5)
        put(x, steel(0.5, base, 0.2, 1.2), 0.0, 0.5)
        put(x, band(white(0.09), 3500, 9000) * env(0.09, 0.03, 0.01, 0.05), 0, 0.35)
        out.append(x)
    save('SwordReady', out, level=0.16)


@sound('SwordHit')
def sword_hit():
    out = []
    for k in range(4):
        x = blank(0.34)
        put(x, meat(), 0.0, 1.0)
        put(x, blade(0.13, 2400, 4200, 1500, 0, 0), 0.0, 0.8)
        put(x, steel(0.3, 1650 + k * 130, 0.05), 0.0, 0.12)
        out.append(drive(x, 1.6))
    save('SwordHit', out, level=0.28)


@sound('VenomBite')
def venom_bite():
    out = []
    for k in range(3):
        x = blank(0.42)
        put(x, meat(), 0.0, 1.0)
        hiss = band(white(0.34), 4200, 9500) * env(0.34, 0.02, 0.05, 0.26, 1.6)
        put(x, hiss, 0.03, 0.42)
        for b in range(5): put(x, sweep(np.linspace(420 + 90 * b, 900 + 140 * b, n(0.035))) * np.hanning(n(0.035)), 0.05 + b * 0.045 + rng.uniform(0, 0.02), 0.2)
        out.append(drive(x, 1.5))
    save('VenomBite', out, level=0.27)


@sound('VenomBurst')
def venom_burst():
    x = blank(1.1)
    put(x, thud(0.4, 700, 170, 45), 0, 1.0)
    put(x, band(white(0.9), 700, 5200) * env(0.9, 0.004, 0.06, 0.8, 2.4), 0, 0.75)
    for b in range(16): put(x, sweep(np.linspace(rng.uniform(260, 700), rng.uniform(700, 1500), n(0.05))) * np.hanning(n(0.05)), 0.04 + rng.uniform(0, 0.6), 0.28)
    save('VenomBurst', room(drive(x, 1.6), 0.7, 0.18), level=0.29)


@sound('GuardBlock')
def guard_block():
    out = []
    for base in (1180, 1330, 1060):
        x = blank(0.6)
        put(x, steel(0.6, base, 0.12), 0, 0.75)
        put(x, thud(0.12, 1800, 240, 110), 0, 0.7)
        put(x, band(white(0.05), 2500, 9000) * drop(0.05, 0.008), 0, 0.6)
        out.append(drive(x, 1.4))
    save('GuardBlock', out, level=0.27)


@sound('ParryClang')
def parry_clang():
    out = []
    for base in (1760, 1920):
        x = blank(1.3)
        put(x, steel(1.3, base, 0.42, 1.4), 0, 0.8)
        put(x, steel(1.0, base * 1.335, 0.3, 1.2), 0.004, 0.45)
        put(x, band(white(0.06), 3000, 12000) * drop(0.06, 0.01), 0, 0.8)
        put(x, thud(0.16, 900, 210, 80), 0, 0.6)
        out.append(room(x, 0.9, 0.22, 7000))
    save('ParryClang', out, level=0.29)


@sound('HammerBlow')
def hammer_blow():
    out = []
    for k in range(3):
        x = blank(0.55)
        put(x, thud(0.4, 900, 155, 40), 0, 1.3)
        put(x, meat(0.22), 0, 0.7)
        put(x, steel(0.5, 420 + 40 * k, 0.08, 0.6), 0, 0.26)
        put(x, band(white(0.16), 500, 3000) * drop(0.16, 0.03), 0.012, 0.6)
        out.append(drive(x, 2.2))
    save('HammerBlow', out, level=0.31)


@sound('SlamGround')
def slam_ground():
    out = []
    for k in range(2):
        x = blank(1.2)
        put(x, thud(0.7, 420, 118, 30), 0, 1.5)
        put(x, low(white(1.0), 1500) * env(1.0, 0.002, 0.03, 0.9, 3.2), 0, 0.7)
        for b in range(18): put(x, band(white(0.05), 900, 4200) * drop(0.05, 0.01), 0.06 + rng.uniform(0, 0.55), rng.uniform(0.08, 0.3))
        out.append(room(drive(x, 2.0), 0.8, 0.16, 1800))
    save('SlamGround', out, level=0.32)


def field(seconds, base, wobble=5.1, dirt=0.35):
    time = t(seconds)
    bend = base * (1 + 0.006 * np.sin(2 * np.pi * wobble * time) + 0.004 * np.sin(2 * np.pi * wobble * 1.7 * time + 1))
    x = saw(bend, 3, 0.012) * 0.6 + sweep(bend * 2.01) * 0.5 + sweep(bend * 0.5) * 0.4
    x = low(x, 1300) + band(white(seconds), 1800, 4800) * dirt * 0.12
    return x * (1 + 0.12 * np.sin(2 * np.pi * 11.3 * time))


@sound('LightHum')
def light_hum():
    save('LightHum', seamless(field(4.4, 92), 0.4), loop=True, level=0.2)


@sound('LightOn')
def light_on():
    x = blank(0.9)
    rise = np.interp(np.linspace(0, 1, n(0.85)), [0, 0.18, 0.32, 1], [60, 330, 150, 98])
    body = low(saw(rise, 3, 0.02), 2600) * env(0.85, 0.02, 0.32, 0.5, 1.6)
    put(x, body, 0, 0.9)
    put(x, band(white(0.3), 1600, 8000) * env(0.3, 0.02, 0.04, 0.24), 0, 0.55)
    put(x, sweep(np.linspace(300, 1500, n(0.16))) * np.hanning(n(0.16)), 0, 0.35)
    save('LightOn', drive(x, 1.6), level=0.25)


@sound('LightSwing')
def light_swing():
    out = []
    for top in (250, 285, 225, 265):
        seconds = 0.42
        k = np.linspace(0, 1, n(seconds))
        freq = np.interp(k, [0, 0.42, 1], [105, top, 88])
        shape = np.sin(np.pi * k ** 0.75) ** 1.7
        x = (low(saw(freq, 3, 0.018), 2100) * 0.8 + sweep(freq * 2) * 0.5) * shape
        x += band(white(seconds), 900, 3600) * shape ** 2 * 0.28
        out.append(drive(x, 1.7))
    save('LightSwing', out, level=0.25)


def crackle(seconds, amount):
    x = blank(seconds)
    for b in range(amount):
        size = rng.uniform(0.004, 0.022)
        put(x, high(white(size), 1500) * drop(size, size / 3), rng.uniform(0, seconds * 0.6) ** 1.3, rng.uniform(0.3, 1.0))
    return x


@sound('LightHit')
def light_hit():
    out = []
    for base in (190, 170, 215):
        x = blank(0.5)
        put(x, low(saw(np.interp(np.linspace(0, 1, n(0.45)), [0, 0.12, 1], [base * 3.4, base * 1.5, base * 0.6]), 3, 0.03), 3600) * drop(0.45, 0.12), 0, 1.0)
        put(x, crackle(0.4, 26), 0, 0.6)
        put(x, thud(0.16, 700, 150, 60), 0, 0.6)
        out.append(drive(x, 2.2))
    save('LightHit', out, level=0.28)


@sound('LightDeflect')
def light_deflect():
    out = []
    for base in (1500, 1750, 1350):
        x = blank(0.55)
        put(x, sweep(np.interp(np.linspace(0, 1, n(0.35)), [0, 0.1, 1], [base * 2.2, base, base * 0.32])) * drop(0.35, 0.07), 0, 0.9)
        put(x, low(saw(np.linspace(520, 120, n(0.3)), 3, 0.02), 4200) * drop(0.3, 0.08), 0, 0.6)
        put(x, crackle(0.3, 14), 0, 0.5)
        out.append(room(drive(x, 1.8), 0.5, 0.15, 6000))
    save('LightDeflect', out, level=0.27)


def choir(seconds, notes, lift=1.0):
    time = t(seconds)
    x = np.zeros(len(time))
    for f in notes:
        x += sweep(f * (1 + 0.004 * np.sin(2 * np.pi * 5.4 * time + f)) * np.linspace(1, lift, len(time))) / len(notes)
        x += 0.35 * sweep(f * 2.003 * np.linspace(1, lift, len(time))) / len(notes)
    return x


@sound('HeroBeam')
def hero_beam():
    out = []
    for shift in (1.0, 1.06):
        x = blank(0.95)
        put(x, choir(0.8, [659 * shift, 988 * shift, 1319 * shift], 0.86) * env(0.8, 0.006, 0.05, 0.7, 2.2), 0, 0.9)
        put(x, band(white(0.5), 2200, 9000) * env(0.5, 0.01, 0.03, 0.42, 2.0), 0, 0.5)
        put(x, sweep(np.linspace(2100, 380, n(0.3))) * env(0.3, 0.004, 0.02, 0.27, 2.0), 0, 0.5)
        out.append(room(x, 0.9, 0.24, 8000))
    save('HeroBeam', out, level=0.25)


@sound('HeroCharge')
def hero_charge():
    x = blank(1.2)
    for i, f in enumerate((659, 880, 1319)): put(x, ring(0.9, [f, f * 2, f * 3.01], 0.35, [1, 0.4, 0.2]), i * 0.055, 0.7)
    put(x, band(white(0.4), 5000, 12000) * env(0.4, 0.1, 0.02, 0.26), 0, 0.2)
    save('HeroCharge', room(x, 0.9, 0.3, 9000), level=0.2)


wanted = sys.argv[1:] or ['SwordSwing', 'SwordHeavy', 'SwordReady', 'SwordHit', 'GuardBlock', 'ParryClang', 'HammerBlow', 'SlamGround', 'LightOn', 'LightHum', 'LightSwing', 'LightHit', 'LightDeflect', 'VenomBite', 'VenomBurst', 'HeroBeam', 'HeroCharge']
for name in wanted:
    recipes[name]()
