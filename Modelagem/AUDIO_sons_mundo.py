import AUDIO_sons as A
from AUDIO_sons import *
from AUDIO_sons_armas import click, scrape, thud, plate, roar


def unit(x):
    return x / max(1e-9, np.abs(x).max())


def power(x):
    return x / max(1e-9, np.sqrt((x ** 2).mean()))


def wander(length, cut, depth, floor=0.0):
    x = low(white(length + 1), cut, 1)[n(1):]
    x = x[:n(length)] if len(x) >= n(length) else np.pad(x, (0, n(length) - len(x)))
    return np.maximum(floor, 1 + depth * x / (np.abs(x).max() + 1e-9))


def snap(freq, tau=0.01, length=0.07):
    return unit(band(white(length), freq * 0.6, freq * 2.4) * drop(length, tau))


@sound('TreeFall')
def tree_fall():
    out = []
    for k in range(3):
        p = [1, 0.93, 1.07][k]
        length = 1.9
        x = blank(length)
        put(x, thud(0.7, 58 * p, 0.17), 0.02, 1.0)
        put(x, speed(take('ChopWood', k), 0.55 * p), 0.02, 0.5)
        put(x, speed(take('BuildBreak', k), 0.6 * p), 0.0, 0.5)
        leaves = band(white(length), 1200, 7500) * curve([(0, 0.2), (0.06, 1), (0.35, 0.42), (1.3, 0.05), (1.9, 0)], length) * wander(length, 22, 0.8, 0.1)
        x += unit(leaves) * 0.42
        for i in range(16):
            put(x, snap(A.rng.uniform(700, 2600), A.rng.uniform(0.005, 0.016)), 0.03 + A.rng.exponential(0.22), A.rng.uniform(0.12, 0.5))
        out.append(room(x, 0.7, 0.10, 2200)[:n(2.2)])
    save('TreeFall', out, level=0.3, fade=0.5)


@sound('RockBreak')
def rock_break():
    out = []
    for k in range(3):
        x = blank(1.0)
        put(x, speed(take('ImpactStone', k), 0.62), 0, 0.9)
        put(x, speed(take('MineRock', k), 0.75), 0.01, 0.6)
        put(x, thud(0.3, 88, 0.07), 0, 0.8)
        at = 0.05
        for i in range(17):
            at += A.rng.exponential(0.035)
            put(x, speed(take('ImpactStone', i), A.rng.uniform(0.9, 2.1)), at, 0.42 * np.exp(-at / 0.35) * A.rng.uniform(0.4, 1))
        out.append(room(x, 0.3, 0.1))
    save('RockBreak', [drive(unit(x), 2.4) for x in out], level=0.32, fade=0.15)


@sound('BreakStone')
def break_stone():
    out = []
    for k in range(3):
        length = 1.5
        x = blank(length)
        put(x, thud(0.6, 52, 0.15), 0.0, 1.0)
        put(x, speed(take('ImpactStone', k + 1), 0.45), 0, 0.9)
        put(x, speed(take('MineRock', k), 0.5), 0.02, 0.7)
        dust = unit(band(brown(length), 90, 1300) * curve([(0, 0.4), (0.08, 1), (0.6, 0.3), (1.5, 0)], length))
        x += dust * 0.42
        at = 0.03
        for i in range(30):
            at += A.rng.exponential(0.034)
            put(x, speed(take('ImpactStone', i), A.rng.uniform(0.55, 1.6)), at, 0.62 * np.exp(-at / 0.5) * A.rng.uniform(0.35, 1))
        out.append(room(x, 0.6, 0.12, 2400)[:n(1.9)])
    save('BreakStone', [drive(unit(x), 2.4) for x in out], level=0.38, fade=0.4)


@sound('BreakMetal')
def break_metal():
    out = []
    for k in range(3):
        p = [1, 0.92, 1.08][k]
        length = 1.7
        x = blank(length)
        put(x, thud(0.5, 66, 0.12), 0.0, 0.9)
        put(x, plate(1.2, 0.42 * p, 0.34), 0.0, 0.42)
        put(x, speed(take('ImpactMetal', k), 0.5), 0.0, 0.8)
        groan = low(saw(curve([(0, 190), (0.2, 120), (0.55, 150)], 0.55) * p, 3, 0.02), 1500) * env(0.55, 0.03, 0.15, 0.35)
        put(x, unit(groan * wander(0.55, 60, 0.9, 0.05)), 0.03, 0.17)
        at = 0.16
        for i in range(8):
            at += A.rng.exponential(0.09)
            put(x, plate(0.4, A.rng.uniform(0.8, 1.9), 0.06), at, 0.22 * np.exp(-at / 0.8))
            put(x, speed(take('ImpactMetal', i), A.rng.uniform(0.7, 1.3)), at, 0.34 * np.exp(-at / 0.8))
        out.append(room(x, 0.6, 0.14, 3200)[:n(2.1)])
    save('BreakMetal', out, level=0.3, fade=0.5)


@sound('UpgradeMetal')
def upgrade_metal():
    out = []
    for k in range(2):
        x = blank(1.15)
        for i, at in enumerate((0.0, 0.24, 0.46)):
            put(x, speed(take('HammerHit', i + k), 0.92 + 0.06 * i), at, 0.65 + 0.12 * i)
            put(x, plate(0.5, 1.1 + 0.05 * i, 0.11), at, 0.16)
        for i in range(5):
            put(x, click(2700, 0.004, 0.2, 0.05), 0.64 + i * 0.032, 0.35)
        put(x, thud(0.2, 120, 0.04), 0.83, 0.6)
        put(x, click(1500, 0.012, 0.8, 0.14), 0.83, 0.7)
        out.append(room(x, 0.3, 0.12))
    save('UpgradeMetal', out, level=0.25, fade=0.2)


@sound('StepHeavy')
def step_heavy():
    out = []
    for k in range(4):
        p = [1, 0.94, 1.05, 0.98][k]
        x = blank(0.55)
        put(x, thud(0.45, 62 * p, 0.09), 0, 1.0)
        put(x, speed(take('Land', k), 0.62 * p), 0, 0.8)
        dirt = band(white(0.3), 350, 2600) * env(0.3, 0.015, 0.03, 0.24)
        put(x, unit(dirt), 0.02, 0.32)
        out.append(x)
    save('StepHeavy', [drive(unit(high(x, 45)), 1.7) for x in out], level=0.34, fade=0.15)


@sound('MutantStep')
def mutant_step():
    out = []
    for k in range(4):
        x = blank(0.7)
        put(x, thud(0.55, 50, 0.12), 0, 1.0)
        put(x, speed(take('Land', k), 0.5), 0, 0.85)
        put(x, speed(take('ImpactStone', k), 0.6), 0.012, 0.3)
        for i in range(6):
            put(x, snap(A.rng.uniform(900, 2400), 0.008), 0.05 + A.rng.random() * 0.2, 0.12)
        out.append(x)
    save('MutantStep', [drive(unit(high(x, 42)), 1.8) for x in out], level=0.36, fade=0.2)


@sound('StepHop')
def step_hop():
    out = []
    for k in range(4):
        p = [1, 0.9, 1.1, 0.96][k]
        x = blank(0.26)
        blob = sweep((150 + 230 * np.exp(-t(0.2) / 0.03)) * p) * drop(0.2, 0.045)
        put(x, blob, 0, 0.6)
        wet = band(white(0.12), 500, 2600) * env(0.12, 0.004, 0.01, 0.1)
        put(x, unit(wet), 0.004, 0.45)
        put(x, take('Spit', k)[:n(0.2)], 0.0, 0.3)
        out.append(x)
    save('StepHop', out, level=0.2, fade=0.05)


@sound('KillGoo')
def kill_goo():
    out = []
    for k in range(3):
        p = [1, 0.9, 1.1][k]
        x = blank(0.7)
        put(x, sweep((90 + 420 * np.exp(-t(0.25) / 0.035)) * p) * drop(0.25, 0.06), 0, 0.8)
        splat = low(white(0.3), 2600) * env(0.3, 0.003, 0.03, 0.25, 2.4)
        put(x, unit(splat), 0.006, 0.75)
        for i in range(9):
            at = 0.05 + A.rng.exponential(0.13)
            f0 = A.rng.uniform(260, 780)
            put(x, sweep(f0 * (1 + 1.1 * t(0.06) / 0.06)) * env(0.06, 0.008, 0.01, 0.04), at, 0.33 * np.exp(-at / 0.35))
        put(x, take('Spit', k), 0.05, 0.45)
        out.append(x)
    save('KillGoo', out, level=0.26, fade=0.15)


@sound('KillBug')
def kill_bug():
    out = []
    for k in range(3):
        x = blank(0.75)
        for i in range(9):
            put(x, snap(A.rng.uniform(1100, 3600), A.rng.uniform(0.004, 0.012)), A.rng.exponential(0.06), A.rng.uniform(0.3, 0.8))
        put(x, take('ImpactCreature', k), 0, 0.8)
        put(x, thud(0.2, 130, 0.035), 0, 0.6)
        wet = low(white(0.3), 1900) * env(0.3, 0.01, 0.04, 0.24)
        put(x, unit(wet), 0.05, 0.4)
        chirp = sweep(curve([(0, 2300), (0.25, 800)], 0.25)) * (np.sin(2 * np.pi * 34 * t(0.25)) > 0) * env(0.25, 0.01, 0.05, 0.18)
        put(x, low(chirp, 5000), 0.03, 0.10)
        for i in range(6):
            put(x, snap(A.rng.uniform(1800, 4200), 0.003, 0.03), 0.25 + 0.05 * i + A.rng.random() * 0.02, 0.22 * 0.8 ** i)
        out.append(x)
    save('KillBug', out, level=0.26, fade=0.12)


@sound('KillFlesh')
def kill_flesh():
    out = []
    for k in range(4):
        p = [1, 0.93, 1.06, 0.97][k]
        x = blank(0.85)
        put(x, speed(take('ImpactFlesh', k), 0.85 * p), 0, 0.9)
        put(x, thud(0.35, 86 * p, 0.06), 0.0, 0.7)
        wet = low(white(0.24), 1700) * env(0.24, 0.01, 0.03, 0.19)
        put(x, unit(wet), 0.02, 0.4)
        put(x, thud(0.4, 62 * p, 0.09), 0.30, 0.85)
        cloth = band(white(0.3), 300, 2200) * env(0.3, 0.02, 0.05, 0.22)
        put(x, unit(cloth), 0.30, 0.3)
        out.append(x)
    save('KillFlesh', out, level=0.27, fade=0.15)


@sound('KillTick')
def kill_tick():
    x = blank(0.24)
    put(x, ring(0.2, [980, 1470, 2450], 0.028, [1, 0.5, 0.25]), 0, 0.6)
    put(x, thud(0.12, 170, 0.02), 0, 0.7)
    put(x, ring(0.16, [1310, 1965], 0.024, [1, 0.4]), 0.055, 0.45)
    save('KillTick', x, level=0.2)


def engine(rpm, length, load=0.5, cylinders=4, seed=5):
    local = np.random.default_rng(seed)
    out = blank(length + 0.5)
    shapes = []
    for c in range(cylinders):
        size = 0.11
        time = t(size)
        f = 78 * (1 + 0.05 * local.standard_normal())
        pulse = np.sin(2 * np.pi * f * time) * np.exp(-time / 0.016)
        pulse += 0.65 * np.sin(2 * np.pi * f * 2.17 * time + 0.6) * np.exp(-time / 0.011)
        pulse += 0.42 * np.sin(2 * np.pi * f * 4.6 * time + 1.1) * np.exp(-time / 0.007)
        pulse += load * low(local.standard_normal(len(time)), 1700) * np.exp(-time / 0.006) * 0.8
        shapes.append(pulse * np.clip(time / 0.0012, 0, 1) * (1 + 0.13 * local.standard_normal()))
    at = 0.0
    i = 0
    while at < length + 0.3:
        speed_now = rpm(at / length) if callable(rpm) else rpm
        gap = 120.0 / max(120, speed_now) / cylinders
        put(out, shapes[i % cylinders], max(0, at + local.normal(0, gap * 0.016)), 1 + 0.10 * local.standard_normal())
        at += gap
        i += 1
    return out[:n(length)]


def mechanics(rpm, length, amount=0.1):
    revs = np.cumsum(rpm if np.ndim(rpm) else np.full(n(length), float(rpm))) / 60 / rate
    tick = np.exp(-((revs * 4) % 1) * 7)
    x = power(band(white(length), 1500, 6500)) * tick * amount
    belt = np.sin(2 * np.pi * revs * 12.1) * 0.35 + np.sin(2 * np.pi * revs * 19.3) * 0.2
    return x + belt * amount * 0.8


def exhaust(x, amount):
    wet = x.copy()
    for d, g in ((0.0071, 0.42), (0.0113, 0.3), (0.0187, 0.22)):
        k = n(d)
        wet[k:] += x[:-k] * g
    return drive(power(wet) * 0.34, amount)


@sound('EngineIdle')
def engine_idle():
    rpm = 840
    period = 120 / rpm
    length = period * 21
    overlap = period * 3
    x = exhaust(engine(rpm, length + overlap), 1.5)
    x = low(x, 2400) + mechanics(rpm, length + overlap, 0.075)
    save('EngineIdle', seamless(x, overlap, True), loop=True, level=0.24)


@sound('EngineDrive')
def engine_drive():
    rpm = 2500
    period = 120 / rpm
    length = period * 63
    overlap = period * 9
    x = exhaust(engine(rpm, length + overlap, 1.0), 2.3)
    x = low(x, 3600) + mechanics(rpm, length + overlap, 0.06)
    intake = power(band(white(length + overlap), 250, 1500)) * 0.07
    save('EngineDrive', seamless(x + intake, overlap, True), loop=True, level=0.25)


@sound('EngineStart')
def engine_start():
    out = []
    for k, crank in enumerate((0.62, 0.95)):
        length = crank + 1.5
        x = blank(length)
        put(x, click(1500, 0.01, 0.9, 0.12), 0.0, 0.5)
        time = t(crank)
        whirr = 0.5 + 0.5 * np.sin(2 * np.pi * 9.5 * time) ** 2
        starter = low(saw(np.full(len(time), 172.0) * (0.92 + 0.12 * whirr), 2, 0.01), 2600) * (0.4 + 0.6 * whirr)
        starter += unit(band(white(crank), 900, 4200)) * 0.25 * whirr
        put(x, unit(starter) * np.minimum(1, time / 0.04), 0.05, 0.42)
        run = 1.4
        x2 = exhaust(engine(lambda u: 700 + 1500 * np.exp(-((u - 0.22) / 0.16) ** 2) + 160 * u, run, 1.0), 2)
        put(x, low(x2, 3000) * curve([(0, 0.3), (0.06, 1), (0.6, 0.75), (1.4, 0.5)], run), crank, 0.8)
        put(x, thud(0.25, 82, 0.06), crank, 0.8)
        out.append(x)
    save('EngineStart', out, level=0.26, fade=0.3)


@sound('EngineStop')
def engine_stop():
    length = 0.95
    x = low(exhaust(engine(lambda u: max(170, 840 * (1 - 1.05 * u)), length), 1.5), 2200) * curve([(0, 1), (0.5, 0.75), (0.95, 0)], length)
    put(x, thud(0.2, 95, 0.04), 0.62, 0.35)
    put(x, click(1900, 0.008, 0.4), 0.7, 0.18)
    save('EngineStop', x, level=0.23, fade=0.1)


@sound('TireSkid')
def tire_skid():
    length = 2.6
    x = np.zeros(n(length))
    for f, g in ((910, 1.0), (1125, 0.6), (1390, 0.42), (1830, 0.25)):
        bend = f * (1 + 0.025 * (wander(length, 9, 1) - 1) + 0.012 * (wander(length, 45, 1) - 1))
        x += sweep(bend) * g * wander(length, 26, 0.7, 0.05)
    x = drive(unit(x), 1.8) * 0.5
    x += unit(band(white(length), 700, 5000)) * 0.5 + unit(band(brown(length), 80, 500)) * 0.35
    save('TireSkid', seamless(x, 0.35), loop=True, level=0.2)


@sound('CarHorn')
def car_horn():
    out = []
    for p in (1.0, 0.92):
        length = 0.72
        x = np.zeros(n(length))
        for f in (415.3 * p, 523.3 * p):
            x += band(drive(saw(np.full(n(length), f), 2, 0.002), 2.5), 350, 5200)
        x *= curve([(0, 0), (0.012, 1), (0.6, 0.95), (0.66, 0.2), (0.72, 0)], length)
        out.append(room(x, 0.5, 0.12, 3000)[:n(1.05)])
    save('CarHorn', out, level=0.28, fade=0.25)


@sound('CarDoor')
def car_door():
    out = []
    for k in range(2):
        p = [1, 0.94][k]
        x = blank(0.55)
        put(x, click(1700 * p, 0.008, 0.7, 0.1), 0.0, 0.6)
        put(x, scrape(0.1, 500, 2600), 0.02, 0.18)
        put(x, thud(0.35, 78 * p, 0.065), 0.13, 1.0)
        put(x, plate(0.25, 0.55 * p, 0.035), 0.13, 0.22)
        put(x, speed(take('DoorClose', k), 0.85)[:n(0.2)] * drop(0.2, 0.07), 0.11, 0.35)
        put(x, click(2400 * p, 0.005, 0.3), 0.165, 0.4)
        out.append(x)
    save('CarDoor', out, level=0.27, fade=0.1)


@sound('CarCrash')
def car_crash():
    out = []
    for k in range(3):
        p = [1, 0.92, 1.08][k]
        length = 1.5
        x = blank(length)
        put(x, thud(0.5, 64 * p, 0.10), 0, 1.0)
        put(x, unit(low(white(0.3), 3200) * drop(0.3, 0.05)), 0, 0.6)
        put(x, plate(0.8, 0.36 * p, 0.17), 0, 0.45)
        put(x, plate(0.5, 0.83 * p, 0.07), 0.035, 0.32)
        for i in range(26):
            at = 0.05 + A.rng.exponential(0.19)
            f = A.rng.uniform(2400, 7800)
            put(x, ring(0.12, [f, f * 1.37], 0.018), at, 0.17 * np.exp(-at / 0.6))
        for i in range(5):
            at = 0.1 + A.rng.exponential(0.22)
            put(x, speed(take('ImpactMetal', i + k), A.rng.uniform(0.6, 1.1)), at, 0.35 * np.exp(-at / 0.6))
        out.append(room(x, 0.5, 0.12, 3000)[:n(1.8)])
    save('CarCrash', [drive(unit(x), 2.6) for x in out], level=0.4, fade=0.4)


@sound('FuelPour')
def fuel_pour():
    length = 2.6
    x = unit(band(white(length), 350, 2400) * wander(length, 14, 0.7, 0.1)) * 0.35
    for i in range(int(length * 34)):
        f0 = A.rng.uniform(280, 900)
        d = A.rng.uniform(0.025, 0.07)
        put(x, sweep(f0 * (1 + 0.7 * t(d) / d)) * env(d, 0.004, 0.004, d - 0.008), A.rng.random() * (length - 0.1), A.rng.uniform(0.05, 0.26))
    glug = np.maximum(0, np.sin(2 * np.pi * 3.1 * t(length))) ** 3
    x += unit(band(white(length), 140, 330) * glug) * 0.4
    save('FuelPour', x * curve([(0, 0), (0.15, 1), (2.2, 1), (2.6, 0)], length), level=0.19, fade=0.2)


@sound('WrenchFix')
def wrench_fix():
    out = []
    for k in range(2):
        x = blank(1.1)
        for turn in range(2):
            for i in range(7):
                put(x, click(A.rng.uniform(2500, 3000), 0.005, 0.25, 0.06), turn * 0.48 + i * 0.038, 0.45 + 0.05 * i)
        put(x, speed(take('HammerHit', k), 1.15), 0.9, 0.5)
        out.append(room(x, 0.2, 0.1))
    save('WrenchFix', out, level=0.2, fade=0.1)


def rotor(length, pace, thrust):
    phase = np.cumsum(pace) / rate
    beat = phase % 1
    chop = np.exp(-beat * 6.5) * np.clip(beat / 0.03, 0, 1)
    x = power(band(white(length), 45, 210)) * chop * 1.25
    x += np.sin(2 * np.pi * (phase * 1 + 0.12 * np.sin(2 * np.pi * phase))) * 0.32
    x += np.sin(2 * np.pi * phase * 2) * 0.22
    x += power(band(white(length), 260, 2400)) * (0.12 + 0.62 * np.exp(-((beat - 0.1) % 1) * 4.2)) * 0.34
    tail = np.cumsum(pace * 5.3) / rate % 1
    x += low(2 * tail - 1, 900) * 0.10
    for m, g in ((46.7, 0.040), (71.3, 0.030), (133.9, 0.016)):
        x += np.sin(2 * np.pi * phase * m) * g
    x += power(band(white(length), 2600, 8000)) * 0.035
    return x * thrust


@sound('RotorLoop')
def rotor_loop():
    beats = 48
    pace = 11.5
    length = beats / pace
    over = 6 / pace
    x = rotor(length + over, np.full(n(length + over), pace), 1.0)
    save('RotorLoop', seamless(drive(x * 0.45, 1.4), over, True), loop=True, level=0.27)


@sound('RotorStart')
def rotor_start():
    length = 4.6
    pace = curve([(0, 0.8), (1.5, 4), (3.6, 10), (4.6, 11.5)], length)
    x = rotor(length, pace, curve([(0, 0.05), (1.5, 0.4), (3.6, 0.9), (4.6, 1)], length))
    whine = sweep(curve([(0, 120), (2.6, 900), (4.6, 1280)], length)) * curve([(0, 0), (0.6, 0.6), (3, 0.35), (4.6, 0.12)], length)
    save('RotorStart', x + low(whine, 5000) * 0.24, level=0.25, fade=0.35)


@sound('RotorStop')
def rotor_stop():
    length = 4.8
    pace = curve([(0, 11.5), (2, 6), (3.8, 2), (4.8, 0.7)], length)
    x = rotor(length, pace, curve([(0, 1), (2, 0.55), (4, 0.15), (4.8, 0)], length))
    whine = sweep(curve([(0, 1200), (3, 300), (4.8, 90)], length)) * curve([(0, 0.2), (2, 0.3), (4.8, 0)], length)
    save('RotorStop', x + low(whine, 4000) * 0.2, level=0.23, fade=0.5)


def drops(length, count, a, b, da, db, gain):
    out = blank(length)
    grains = []
    for i in range(60):
        d = A.rng.uniform(da, db)
        f = A.rng.uniform(a, b)
        grains.append(unit(band(white(max(d * 5, 0.012)), f * 0.8, min(20000, f * 1.3), 1) * drop(max(d * 5, 0.012), d)))
    spots = A.rng.integers(0, n(length) - n(0.1), count)
    loudness = A.rng.pareto(2.6, count) + 0.25
    for i in range(count):
        g = grains[i % 60]
        out[spots[i]:spots[i] + len(g)] += g * min(loudness[i], 5) * gain
    return out


def wide(make):
    return np.stack([make(), make()], 1)


@sound('RainLoop')
def rain_loop():
    def side():
        length = 22.0
        bed = power(band(pink(length), 500, 9500)) * 0.42 + power(band(white(length), 2500, 12000)) * 0.24
        bed += power(band(brown(length), 120, 600)) * 0.10
        near = drops(length, 5200, 1100, 5200, 0.0012, 0.004, 0.34)
        splash = drops(length, 900, 500, 1500, 0.004, 0.011, 0.30)
        return bed * wander(length, 0.4, 0.14) + near + splash
    save('RainLoop', seamless(wide(side), 2.0), loop=True, level=0.2)


@sound('RainRoof')
def rain_roof():
    def side():
        length = 18.0
        bed = power(band(pink(length), 160, 1700)) * 0.32
        knock = drops(length, 5200, 260, 900, 0.004, 0.012, 0.36)
        tap = drops(length, 2600, 900, 2600, 0.0015, 0.004, 0.22)
        return low(bed * wander(length, 0.5, 0.16) + knock + tap, 4200)
    save('RainRoof', seamless(wide(side), 1.8), loop=True, level=0.19)


def gale(length, tones, body, hiss, restless):
    x = power(band(brown(length), 50, body)) * 0.5 * wander(length, 0.45, 0.45, 0.2)
    grid = np.arange(0, n(length), 64)
    for f, spread, g in tones:
        noise = white(length)
        path = f * 2 ** ((wander(length, restless, 1) - 1) * spread)
        swell = wander(length, restless * 1.2, 0.95, 0.03) ** 2
        phase = 2 * np.pi * np.cumsum(path) / rate
        i = low(noise, f * 0.055, 2)
        q = low(white(length), f * 0.055, 2)
        x += power(i * np.cos(phase) - q * np.sin(phase)) * g * swell
    x += power(band(white(length), 1800, 9000)) * hiss * wander(length, 0.7, 0.8, 0.1)
    return x


@sound('StormWind')
def storm_wind():
    save('StormWind', seamless(wide(lambda: gale(24.0, ((230, 0.55, 0.30), (410, 0.6, 0.17)), 480, 0.09, 0.35)), 2.5), loop=True, level=0.2)


@sound('BlizzardLoop')
def blizzard():
    save('BlizzardLoop', seamless(wide(lambda: gale(24.0, ((330, 0.6, 0.30), (620, 0.65, 0.24), (1050, 0.5, 0.11)), 520, 0.17, 0.42)), 2.5), loop=True, level=0.2)


@sound('SandstormLoop')
def sandstorm():
    def side():
        length = 22.0
        x = gale(length, ((190, 0.5, 0.26), (360, 0.5, 0.12)), 620, 0.10, 0.4)
        grit = power(high(white(length), 3800)) * wander(length, 1.1, 0.9, 0.08) ** 2 * 0.24
        ticks = drops(length, 6500, 3500, 9000, 0.0006, 0.0018, 0.16) * wander(length, 1.1, 0.8, 0.1)
        return x + grit + ticks
    save('SandstormLoop', seamless(wide(side), 2.2), loop=True, level=0.2)


def rumble(length, tau, top):
    x = power(band(brown(length), 24, top)) * wander(length, 5, 0.85, 0.08) * np.exp(-t(length) / tau)
    for i in range(6):
        at = A.rng.random() * length * 0.45
        d = min(length - at, 1.6)
        put(x, power(band(brown(d), 24, top * 0.8)) * env(d, 0.12, 0.05, d - 0.17, 2), at, A.rng.uniform(0.3, 0.8) * np.exp(-at / tau))
    return x


@sound('ThunderNear')
def thunder_near():
    out = []
    for k in range(3):
        length = 6.5
        x = blank(length)
        at = 0.0
        for i in range(11):
            c = high(white(0.14), 500) * drop(0.14, A.rng.uniform(0.008, 0.035))
            put(x, unit(c), at, A.rng.uniform(0.4, 1.0) * np.exp(-at / 0.4))
            at += A.rng.exponential(0.045)
        put(x, thud(0.9, 48, 0.24), 0.05, 1.0)
        x += unit(rumble(length, 1.9, 430)) * 0.85
        out.append(drive(x, 1.6) * curve([(0, 1), (5, 1), (6.5, 0)], length))
    save('ThunderNear', out, level=0.4, peak=0.84, fade=1.2)


@sound('ThunderFar')
def thunder_far():
    out = []
    for k in range(3):
        length = 7.5
        x = low(rumble(length, 2.8, 210), 260) * curve([(0, 0), (0.5, 1), (6, 0.6), (7.5, 0)], length)
        out.append(x)
    save('ThunderFar', out, level=0.32, peak=0.84, fade=1.5)


@sound('GeigerTick')
def geiger_tick():
    out = []
    for k in range(4):
        x = blank(0.03)
        f = [2150, 2300, 2050, 2420][k]
        put(x, ring(0.025, [f, f * 1.9], 0.0022, [1, 0.5], 0.0001), 0, 0.8)
        put(x, high(white(0.002), 2500) * 0.3, 0)
        out.append(x)
    save('GeigerTick', out, level=0.24, fade=0.004)


@sound('DeadzoneDrone')
def deadzone_drone():
    def side():
        length = 20.0
        time = t(length)
        x = np.zeros(len(time))
        for f, g, r in ((43.65, 0.5, 0.11), (46.25, 0.34, 0.07), (65.4, 0.25, 0.13), (92.5, 0.12, 0.09), (130.8, 0.07, 0.17)):
            x += np.sin(2 * np.pi * f * time + A.rng.random() * 6) * g * (0.6 + 0.4 * np.sin(2 * np.pi * r * time + A.rng.random() * 6))
        x += power(band(brown(length), 60, 340)) * 0.16 * wander(length, 0.3, 0.8, 0.1)
        x += gale(length, ((520, 0.4, 0.045), (890, 0.35, 0.03)), 200, 0.006, 0.2)
        return x
    save('DeadzoneDrone', seamless(wide(side).mean(1), 2.5), loop=True, level=0.2)


@sound('Siren')
def siren():
    length = 9.0
    f = curve([(0, 140), (2.6, 430), (4.6, 445), (9, 130)], length)
    x = drive(saw(f, 2, 0.003), 1.8) * 0.5 + saw(f * 1.2, 2, 0.003) * 0.3
    x = band(x, 200, 2200) * curve([(0, 0), (0.8, 0.6), (2.6, 1), (5, 1), (9, 0)], length)
    save('Siren', room(x, 2.5, 0.5, 1600)[:n(10.5)], level=0.22, fade=1.8)


@sound('MaskOn')
def mask_on():
    x = blank(0.85)
    put(x, scrape(0.22, 300, 2200), 0.0, 0.5)
    squeak = band(saw(curve([(0, 380), (0.1, 560), (0.14, 470)], 0.14), 2), 500, 3000) * env(0.14, 0.02, 0.05, 0.07)
    put(x, unit(squeak), 0.16, 0.14)
    put(x, thud(0.12, 180, 0.02), 0.28, 0.5)
    put(x, click(1900, 0.007, 0.5), 0.36, 0.5)
    put(x, unit(band(white(0.36), 350, 1500) * env(0.36, 0.12, 0.05, 0.19)), 0.46, 0.42)
    save('MaskOn', x, level=0.19)


@sound('MaskOff')
def mask_off():
    x = blank(0.7)
    put(x, click(2100, 0.006, 0.4), 0.0, 0.5)
    put(x, unit(band(white(0.1), 900, 5000) * env(0.1, 0.004, 0.01, 0.08)), 0.09, 0.5)
    put(x, scrape(0.2, 400, 2600), 0.11, 0.4)
    put(x, unit(band(white(0.3), 500, 2600) * env(0.3, 0.1, 0.02, 0.17)), 0.36, 0.3)
    save('MaskOff', x, level=0.18)


@sound('MaskBreath')
def mask_breath():
    length = 9.6
    x = blank(length)
    at = 0.0
    for i, gap in enumerate((0, 0.12, -0.08)):
        start = i * 3.2
        inn = band(white(1.05), 420, 2100) * env(1.05, 0.35, 0.3, 0.4, 1.3)
        inn += band(white(1.05), 780, 980) * env(1.05, 0.35, 0.3, 0.4, 1.3) * 1.4
        put(x, unit(inn), start + 0.1, 0.62)
        put(x, click(900, 0.007, 0.5, 0.06), start + 1.28 + gap * 0.2, 0.16)
        outt = band(white(1.3), 190, 1000) * env(1.3, 0.2, 0.25, 0.85, 1.5)
        flap = 0.72 + 0.28 * np.sign(np.sin(2 * np.pi * 27 * t(1.3)))
        put(x, unit(low(outt * flap, 1500)), start + 1.45 + gap * 0.2, 0.8)
        put(x, click(700, 0.008, 0.5, 0.06), start + 1.42 + gap * 0.2, 0.14)
    save('MaskBreath', x, loop=True, level=0.17)


@sound('AltarStart')
def altar_start():
    length = 3.6
    x = blank(length)
    grind = band(brown(1.3), 60, 900) * wander(1.3, 30, 0.8, 0.1) * env(1.3, 0.3, 0.6, 0.4)
    put(x, unit(grind), 0, 0.55)
    put(x, ring(2.6, [65.4, 98, 155.6, 196, 311, 466], 1.0, [1, 0.6, 0.5, 0.35, 0.25, 0.15], 0.004), 0.95, 0.7)
    put(x, thud(0.9, 46, 0.25), 0.95, 1.0)
    swell = sweep(curve([(0, 90), (0.95, 233)], 0.95)) * curve([(0, 0), (0.95, 1)], 0.95) ** 2
    put(x, swell, 0, 0.3)
    save('AltarStart', room(x, 2.0, 0.25, 2200)[:n(4.4)], level=0.3, fade=1.2)


@sound('AltarWin')
def altar_win():
    x = blank(3.0)
    for i, f in enumerate((196, 293.7, 392, 587.3, 784)):
        put(x, ring(2.2, [f, f * 2.003, f * 2.99, f * 4.2], 0.7, [1, 0.35, 0.2, 0.08], 0.003), i * 0.11, 0.42)
    put(x, thud(0.5, 60, 0.14), 0, 0.7)
    save('AltarWin', room(x, 1.8, 0.25, 4000)[:n(3.8)], level=0.24, fade=1.2)


@sound('ModMerge')
def mod_merge():
    x = blank(1.5)
    put(x, sweep(curve([(0, 220), (0.34, 520)], 0.34)) * env(0.34, 0.1, 0.12, 0.12) * 0.4, 0)
    put(x, sweep(curve([(0, 880), (0.34, 524)], 0.34)) * env(0.34, 0.1, 0.12, 0.12) * 0.28, 0)
    put(x, click(2300, 0.012, 0.6, 0.14), 0.35, 0.7)
    for i, f in enumerate((523.3, 784, 1046.5)):
        put(x, ring(1.1, [f, f * 2.0, f * 3.01], 0.32, [1, 0.3, 0.14], 0.002), 0.35 + i * 0.028, 0.4)
    save('ModMerge', room(x, 0.7, 0.14, 5000)[:n(1.7)], level=0.2, fade=0.5)


@sound('TorchLight')
def torch_light():
    out = []
    for k in range(2):
        x = blank(1.0)
        put(x, unit(high(white(0.07), 2500) * drop(0.07, 0.02)), 0, 0.35)
        whoof = low(brown(0.7), 900) * env(0.7, 0.07, 0.04, 0.55, 2)
        put(x, unit(whoof), 0.05, 0.9)
        air = band(white(0.6), 700, 3500) * env(0.6, 0.08, 0.02, 0.45, 2)
        put(x, unit(air), 0.05, 0.3)
        for i in range(12):
            put(x, snap(A.rng.uniform(1500, 5000), 0.003, 0.02), 0.2 + A.rng.random() * 0.7, A.rng.uniform(0.08, 0.3))
        out.append(x)
    save('TorchLight', out, level=0.21, fade=0.25)


@sound('LampSwitch')
def lamp_switch():
    out = []
    for p in (1.0, 0.88):
        x = blank(0.14)
        put(x, click(2600 * p, 0.004, 0.3, 0.05), 0, 0.5)
        put(x, click(1900 * p, 0.006, 0.7, 0.08), 0.032, 0.9)
        out.append(x)
    save('LampSwitch', out, level=0.18)


def embers(length, rich):
    x = power(band(brown(length), 50, 420)) * 0.11 * wander(length, 5, 0.5, 0.2)
    x += power(band(white(length), 1200, 6000)) * 0.016 * wander(length, 3, 0.6, 0.2)
    count = int(length * rich)
    at = 0.0
    while at < length - 0.1:
        at += A.rng.exponential(1.0 / rich)
        size = A.rng.pareto(2.2) + 0.12
        if at > length - 0.1:
            break
        put(x, snap(A.rng.uniform(1100, 5200), A.rng.uniform(0.0008, 0.005), 0.03), at, min(size, 2.4) * 0.42)
        if A.rng.random() < 0.10:
            f = A.rng.uniform(500, 1200)
            put(x, unit(band(white(0.07), f, f * 2.5) * drop(0.07, 0.012)), at, 0.7)
            for i in range(A.rng.integers(2, 7)):
                put(x, snap(A.rng.uniform(2000, 6500), 0.0012, 0.015), at + A.rng.exponential(0.06), A.rng.uniform(0.1, 0.45))
    return x


@sound('FireCrackle')
def fire_crackle():
    save('FireCrackle', seamless(embers(14.0, 13), 1.2), loop=True, level=0.16)
