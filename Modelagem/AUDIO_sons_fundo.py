import sys
import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import thud, click, scrape
from AUDIO_sons_mundo import unit, wander


def bolha(freq, length):
    return sweep(freq * (1 + 1.1 * t(length) / length)) * env(length, 0.003, 0.004, length - 0.007)


def bolhas(length, count, low_=180, high_=900, gain=0.5, shape=None):
    x = blank(length)
    for i in range(count):
        d = A.rng.uniform(0.018, 0.08)
        at = A.rng.random() if shape is None else A.rng.random() ** shape
        put(x, bolha(A.rng.uniform(low_, high_), d), at * max(0.01, length - 0.1), gain * A.rng.uniform(0.25, 1))
    return x


def afoga(x, cut=950, rate_=17, depth=0.85, wet=0.45):
    size = len(x)
    length = size / rate + 0.02
    muffled = low(x, cut, 3) + 0.22 * band(x, 1200, 3200)
    bubble = np.clip(low(white(length), rate_, 2)[:size], -9, 9)
    bubble = 1 - depth * np.clip(bubble / (np.abs(bubble).max() + 1e-9) * 1.7, 0, 1)
    e = np.sqrt(np.maximum(0, low(x ** 2, 20, 1)))
    e = e / (e.max() + 1e-9)
    out = unit(muffled) * bubble
    return out + bolhas(length, int(30 * size / rate) + 6, 160, 760, 1.0)[:size] * e * wet


def agua(length, a=300, b=5200, attack=0.03, tau=0.35):
    x = band(white(length), a, b) * wander(length, 30, 0.7, 0.1)
    return unit(x * np.clip(t(length) / attack, 0, 1) * np.exp(-np.maximum(0, t(length) - attack) / tau))


def sino(length, freqs, tau, soft=0.02):
    x = blank(length)
    for i, f in enumerate(freqs): x += np.sin(2 * np.pi * f * t(length) + i) * np.exp(-t(length) / (tau / (1 + i * 0.35))) / (1 + i * 0.7)
    return x * np.clip(t(length) / soft, 0, 1)


def ferro(p=1.0, length=1.3, tau=0.32):
    return unit(ring(length, [92 * p, 171 * p, 263 * p, 388 * p, 571 * p, 842 * p], tau, [1, 0.8, 0.7, 0.45, 0.3, 0.16]))


def correntes(length, count, gain=0.5):
    x = blank(length)
    for i in range(count):
        p = A.rng.uniform(0.8, 1.35)
        put(x, unit(ring(0.16, [1480 * p, 2350 * p, 3610 * p, 5200 * p], 0.022, [1, 0.7, 0.4, 0.2])), A.rng.random() * max(0.01, length - 0.17), gain * A.rng.uniform(0.25, 1))
    return x


def broca(length, a, b, grit=0.6):
    f = curve([(0, a), (length * 0.8, b), (length, b)], length)
    fase = 2 * np.pi * np.cumsum(f) / rate
    motor = np.sin(fase) + 0.6 * np.sin(2.01 * fase) + 0.4 * np.sin(3.03 * fase) + 0.22 * np.sin(6.1 * fase)
    teeth = band(white(length), 500, 4200) * (0.35 + 0.65 * np.clip(np.sin(fase * 0.125), 0, 1) ** 2)
    return unit(motor) * 0.6 + unit(teeth) * grit


@sound('DrownedIdle')
def drowned_idle():
    out = []
    for k in range(4):
        x = afoga(speed(take('ZombieIdle', k), 0.86 + 0.05 * k), 820, 14)
        y = blank(len(x) / rate + 0.35)
        put(y, x, 0, 1.0)
        put(y, bolhas(0.6, 9, 140, 420, 0.8), len(x) / rate - 0.3, 0.5)
        out.append(y)
    save('DrownedIdle', out, level=0.2, fade=0.12)


@sound('DrownedRise')
def drowned_rise():
    out = []
    for k in range(3):
        length = 1.7
        x = blank(length)
        put(x, bolhas(0.7, 24, 130, 620, 0.9), 0, 0.5)
        put(x, agua(1.2, 220, 4200, 0.16, 0.32), 0.18, 0.95)
        put(x, thud(0.5, 62, 0.12), 0.3, 0.7)
        gasp = band(white(0.62), 700, 3400) * env(0.62, 0.34, 0.05, 0.22) + 0.5 * band(white(0.62), 240, 520) * env(0.62, 0.3, 0.05, 0.26)
        put(x, unit(gasp), 0.52, 0.5)
        put(x, afoga(speed(take('ZombieAggro', k), 0.8), 1500, 19, 0.7), 0.62, 0.7)
        for i in range(22): put(x, bolha(A.rng.uniform(900, 2400), 0.02), A.rng.uniform(0.5, 1.6), 0.09)
        out.append(room(x, 0.7, 0.14, 2600)[:n(1.9)])
    save('DrownedRise', out, level=0.32, fade=0.3)


@sound('DrownedAttack')
def drowned_attack():
    out = []
    for k in range(4):
        x = afoga(speed(take('ZombieAttack', k), 0.84), 1700, 23, 0.75, 0.7)
        put(x, agua(0.3, 500, 5200, 0.02, 0.07), 0.06, 0.35)
        out.append(x)
    save('DrownedAttack', out, level=0.27, fade=0.08)


@sound('DrownedSpit')
def drowned_spit():
    out = []
    for k in range(3):
        length = 1.25
        x = blank(length)
        put(x, afoga(speed(take('ZombieIdle', k + 1), 1.15), 900, 26, 0.9, 1.0)[:n(0.5)], 0, 0.7)
        jato = band(white(0.8), 260, 3600) * wander(0.8, 26, 0.85, 0.05) * env(0.8, 0.05, 0.3, 0.42)
        put(x, unit(jato), 0.32, 1.0)
        put(x, bolhas(0.7, 26, 200, 1000, 0.8), 0.36, 0.55)
        out.append(x)
    save('DrownedSpit', out, level=0.27, fade=0.15)


@sound('DrownedDeath')
def drowned_death():
    out = []
    for k in range(3):
        v = afoga(speed(take('ZombieDeath', k), 0.86), 900, 15, 0.8, 0.8)
        length = len(v) / rate + 0.9
        x = blank(length)
        put(x, v, 0, 0.9)
        put(x, agua(1.0, 240, 3600, 0.02, 0.26), len(v) / rate - 0.35, 0.8)
        put(x, bolhas(1.0, 18, 120, 420, 0.9, 1.6), len(v) / rate - 0.2, 0.4)
        out.append(x)
    save('DrownedDeath', out, level=0.27, fade=0.25)


@sound('LureHum')
def lure_hum():
    out = []
    for notes in ((392.0, 466.16, 440.0, 349.23), (349.23, 392.0, 466.16, 392.0), (466.16, 440.0, 392.0, 311.13)):
        length = 3.4
        x = blank(length)
        for i, f in enumerate(notes):
            d = 1.05
            vib = 1 + 0.008 * np.sin(2 * np.pi * 5.1 * t(d) + i)
            fase = 2 * np.pi * np.cumsum(f * vib) / rate
            voz = np.sin(fase) + 0.34 * np.sin(2 * fase) + 0.12 * np.sin(3 * fase)
            sopro = band(white(d), f * 0.9, f * 1.15) * 5
            put(x, (voz + sopro * 0.35) * env(d, 0.16, 0.42, 0.45, 1.3), i * 0.66, 0.5)
        x = low(x, 1500)
        out.append(room(x, 2.2, 0.42, 1700)[:n(4.6)])
    save('LureHum', out, level=0.13, fade=0.8)


@sound('LureOut')
def lure_out():
    out = []
    for p in (1.0, 0.92):
        x = blank(1.1)
        put(x, click(1900 * p, 0.012, 0.6, 0.14), 0.0, 0.8)
        for i in range(5): put(x, click(A.rng.uniform(2400, 5200), 0.004, 0.0, 0.05), 0.05 + i * 0.035 * A.rng.uniform(0.6, 1.4), 0.32)
        cai = sweep(curve([(0, 620 * p), (0.5, 70)], 0.5)) * env(0.5, 0.004, 0.05, 0.44)
        put(x, cai, 0.02, 0.5)
        put(x, thud(0.5, 48, 0.16), 0.1, 0.6)
        out.append(room(x, 0.9, 0.2, 2200)[:n(1.3)])
    save('LureOut', out, level=0.25, fade=0.2)


@sound('LureScream')
def lure_scream():
    out = []
    for k in range(3):
        a = speed(take('MutantRoar', k), 1.55)
        b = speed(take('ZombieAggro', k), 0.62)
        length = max(len(a), len(b)) / rate + 0.2
        x = blank(length)
        put(x, unit(a), 0, 0.8)
        put(x, unit(b), 0.02, 0.6)
        rasga = sweep(curve([(0, 900), (0.2, 2100 + 200 * k), (length, 760)], length) * (1 + 0.05 * np.sign(np.sin(2 * np.pi * 47 * t(length))))) * env(length, 0.05, length * 0.35, length * 0.55)
        put(x, unit(band(rasga, 700, 5200)), 0, 0.28)
        estalos = blank(length)
        for i in range(12): put(estalos, click(A.rng.uniform(1200, 2600), 0.004, 0.2, 0.05), 0.05 + i * 0.045, 0.4)
        out.append(room(x + estalos * 0.4, 1.0, 0.18, 2600)[:n(length + 0.3)])
    save('LureScream', out, level=0.33, fade=0.3)


@sound('LureDeath')
def lure_death():
    x0 = speed(take('MutantRoar', 1), 1.25)
    x0 = x0 * np.linspace(1, 0.25, len(x0))
    length = len(x0) / rate + 1.0
    x = blank(length)
    put(x, x0, 0, 0.9)
    put(x, afoga(speed(take('ZombieDeath', 0), 0.7), 800, 12), 0.35, 0.6)
    put(x, ring(1.4, [1244, 2010, 3105, 4420], 0.2, [1, 0.6, 0.4, 0.2]), len(x0) / rate - 0.3, 0.25)
    put(x, thud(0.6, 58, 0.14), len(x0) / rate - 0.25, 0.8)
    save('LureDeath', room(x, 1.0, 0.18)[:n(length + 0.3)], level=0.3, fade=0.5)


@sound('DrillSpin')
def drill_spin():
    out = []
    for p in (1.0, 1.07):
        x = broca(1.15, 34 * p, 158 * p, 0.45) * curve([(0, 0.15), (0.25, 0.6), (0.95, 1), (1.15, 0.6)], 1.15)
        put(x, click(900, 0.02, 0.8, 0.16), 0.0, 0.5)
        out.append(room(x, 0.3, 0.08)[:n(1.25)])
    save('DrillSpin', out, level=0.27, fade=0.12)


@sound('DrillGrind')
def drill_grind():
    length = 3.0
    x = broca(length, 118, 118, 0.95)
    pedra = band(white(length), 260, 2400) * wander(length, 38, 0.9, 0.05)
    x += unit(pedra) * 0.8 + unit(band(brown(length), 38, 130)) * 0.6
    for i in range(24): put(x, speed(take('ImpactStone', i), A.rng.uniform(1.2, 2.2)), A.rng.random() * 2.6, 0.3)
    save('DrillGrind', seamless(x, 0.4), loop=True, level=0.24)


@sound('DrillBurst')
def drill_burst():
    out = []
    for k in range(2):
        length = 1.7
        x = blank(length)
        put(x, thud(0.9, 48, 0.2), 0, 1.1)
        put(x, speed(take('RockBreak', k), 0.7), 0.0, 0.9)
        put(x, speed(take('BreakStone', k), 0.8), 0.03, 0.6)
        put(x, broca(0.7, 170, 90, 0.7) * env(0.7, 0.01, 0.25, 0.42), 0.02, 0.55)
        put(x, ferro(1.3, 1.1, 0.16), 0.03, 0.22)
        for i in range(20): put(x, speed(take('ImpactStone', i), A.rng.uniform(1.1, 2.3)), 0.15 + A.rng.exponential(0.3), 0.26)
        out.append(room(drive(unit(x), 1.8), 0.8, 0.14)[:n(1.9)])
    save('DrillBurst', out, level=0.36, fade=0.35)


@sound('CrabVoice')
def crab_voice():
    out = []
    for k in range(4):
        length = 0.95
        x = blank(length)
        at = 0.0
        for i in range(9 + k * 2):
            put(x, click(A.rng.uniform(620, 1150), 0.01, 0.9, 0.1), at, A.rng.uniform(0.35, 0.9))
            at += A.rng.uniform(0.028, 0.08)
            if at > length - 0.12: break
        chia = band(white(length), 900, 3600) * wander(length, 34, 0.9, 0.0) * env(length, 0.08, 0.3, 0.5)
        x += unit(chia) * 0.3
        x += bolhas(length, 14, 240, 900, 0.35)
        put(x, low(speed(take('BugChitter', k), 0.55), 2600), 0.02, 0.5)
        out.append(x)
    save('CrabVoice', out, level=0.22, fade=0.1)


@sound('CrabDeath')
def crab_death():
    length = 3.4
    x = blank(length)
    put(x, low(speed(take('KillBug', 0), 0.5), 3000), 0, 0.8)
    put(x, broca(2.0, 150, 14, 0.5) * curve([(0, 1), (1.4, 0.7), (2.0, 0)], 2.0), 0.05, 0.5)
    put(x, speed(take('RockBreak', 1), 0.8), 0.55, 0.5)
    put(x, ferro(0.8, 2.0, 0.5), 0.62, 0.6)
    put(x, thud(0.9, 44, 0.22), 0.62, 1.0)
    put(x, band(white(1.6), 1500, 7000) * env(1.6, 0.05, 0.3, 1.2), 0.9, 0.12)
    put(x, bolhas(1.5, 24, 140, 600, 0.8, 1.5), 1.1, 0.35)
    save('CrabDeath', room(x, 1.0, 0.14)[:n(3.6)], level=0.33, fade=0.6)


@sound('DiverBreath')
def diver_breath():
    out = []
    for p in (1.0, 0.94, 1.06):
        length = 2.6
        puxa = band(white(0.95), 420 * p, 1500 * p) * env(0.95, 0.35, 0.25, 0.32)
        solta = band(white(1.0), 240 * p, 900 * p) * env(1.0, 0.12, 0.3, 0.55)
        x = blank(length)
        put(x, unit(puxa) + 0.35 * unit(band(puxa, 700, 780)), 0.0, 0.7)
        put(x, click(700, 0.012, 0.4, 0.1), 0.98, 0.18)
        put(x, unit(solta), 1.15, 0.6)
        put(x, bolhas(1.2, 34, 110, 480, 0.9), 1.2, 0.75)
        x += band(x, 300, 620) * 0.9
        out.append(room(x, 0.35, 0.24, 1500)[:n(2.7)])
    save('DiverBreath', out, level=0.19, fade=0.2)


@sound('DiverStep')
def diver_step():
    out = []
    for k in range(4):
        p = [1, 0.93, 1.06, 0.97][k]
        x = blank(0.95)
        put(x, thud(0.45, 56 * p, 0.1), 0, 1.0)
        put(x, ferro(1.7 * p, 0.8, 0.085), 0.0, 0.42)
        put(x, unit(band(white(0.09), 400, 2800) * drop(0.09, 0.02)), 0, 0.4)
        put(x, correntes(0.4, 5, 0.6), 0.08, 0.16)
        put(x, agua(0.3, 500, 3200, 0.02, 0.06), 0.04, 0.16)
        out.append(x)
    save('DiverStep', out, level=0.27, fade=0.12)


@sound('DiverRoar')
def diver_roar():
    out = []
    for k in range(2):
        v = afoga(speed(take('MutantRoar', k), 0.72), 620, 13, 0.6, 0.9)
        length = len(v) / rate + 0.5
        x = blank(length)
        put(x, v, 0, 1.0)
        put(x, unit(low(speed(take('BossRoar', k), 0.8), 380))[:n(length)], 0, 0.5)
        x += band(x, 230, 420) * 1.2
        put(x, bolhas(length - 0.2, 50, 110, 520, 0.8), 0.1, 0.45)
        out.append(room(x, 0.9, 0.3, 1200)[:n(min(3.2, length + 0.4))])
    save('DiverRoar', out, level=0.33, fade=0.9)


@sound('AnchorSwing')
def anchor_swing():
    out = []
    for p in (1.0, 0.9, 1.1):
        length = 0.8
        f = curve([(0, 160), (0.36, 620 * p), (length, 180)], length)
        ar = band(white(length), 130, 900) * env(length, 0.32, 0.06, 0.4, 1.6)
        assobio = sweep(f) * env(length, 0.3, 0.05, 0.4) * wander(length, 40, 0.5, 0.2)
        x = unit(ar) + 0.14 * unit(assobio)
        x += correntes(length, 12, 0.5) * 0.4
        out.append(x)
    save('AnchorSwing', out, level=0.27, fade=0.1)


@sound('AnchorSlam')
def anchor_slam():
    out = []
    for k in range(2):
        p = [1, 0.92][k]
        x = blank(2.1)
        put(x, thud(1.0, 42 * p, 0.2), 0, 1.1)
        put(x, ferro(0.9 * p, 2.0, 0.42), 0.0, 0.75)
        put(x, speed(take('RockBreak', k), 0.8), 0.01, 0.65)
        put(x, unit(band(white(0.06), 700, 5000) * drop(0.06, 0.012)), 0, 0.5)
        put(x, correntes(0.7, 16, 0.6), 0.1, 0.35)
        out.append(room(drive(unit(x), 1.6), 1.0, 0.15)[:n(2.3)])
    save('AnchorSlam', out, level=0.37, fade=0.5)


@sound('ChainRattle')
def chain_rattle():
    out = []
    for k in range(3):
        x = correntes(0.85, 34, 0.7)
        x += unit(scrape(0.85, 900, 5200, None, 30)) * 0.2
        out.append(x * curve([(0, 0.6), (0.2, 1), (0.85, 0.3)], 0.85))
    save('ChainRattle', out, level=0.22, fade=0.12)


@sound('PortholeCrack')
def porthole_crack():
    out = []
    for p in (1, 0.9, 1.12):
        x = blank(0.7)
        put(x, unit(ring(0.3, [1750 * p, 2990 * p, 4600 * p], 0.03, [1, 0.6, 0.4])), 0, 0.9)
        put(x, thud(0.16, 240, 0.02), 0, 0.6)
        for i in range(12): put(x, unit(ring(0.05, [A.rng.uniform(1800, 4600)], 0.005)), 0.02 + A.rng.exponential(0.07), 0.4 * A.rng.uniform(0.3, 1))
        put(x, ferro(2.0, 0.6, 0.09), 0, 0.3)
        out.append(x)
    save('PortholeCrack', out, level=0.25, fade=0.1)


@sound('PortholeBreak')
def porthole_break():
    length = 2.8
    x = blank(length)
    put(x, take('MaskBreak', 0), 0, 0.9)
    put(x, ferro(1.4, 1.2, 0.2), 0.02, 0.4)
    put(x, agua(2.2, 180, 4200, 0.05, 0.62), 0.12, 1.0)
    put(x, bolhas(1.9, 60, 110, 700, 0.9, 1.4), 0.2, 0.6)
    put(x, thud(0.7, 50, 0.16), 0.06, 0.6)
    save('PortholeBreak', room(x, 0.8, 0.14)[:n(3.0)], level=0.35, fade=0.5)


if __name__ == '__main__':
    wanted = sys.argv[1:] or [name for name, make in recipes.items() if make.__module__ == '__main__']
    for name in wanted:
        A.rng = np.random.default_rng(sum(map(ord, name)))
        recipes[name]()
