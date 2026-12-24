import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import AUDIO_sons
from AUDIO_sons import *


def bed(name, pitch, seconds, index=0):
    x = speed(take(name, index), pitch)
    x = x / max(1e-9, loud(x))
    while len(x) < n(seconds): x = seamless(np.concatenate([x, x]), 0.1) if len(x) > n(0.6) else np.concatenate([x, x])
    return x[:n(seconds)].copy()


def shaken(seconds, pace, depth): return 1 - depth + depth * np.interp(t(seconds), np.arange(0, seconds + 1 / pace, 1 / pace), AUDIO_sons.rng.random(len(np.arange(0, seconds + 1 / pace, 1 / pace))))


def mix(seconds, *layers):
    x = blank(seconds)
    for name, pitch, gain, at, index in layers:
        y = speed(take(name, index), pitch)
        put(x, y / max(1e-9, loud(y)), at, gain)
    return x


def run():
    AUDIO_sons.rng = np.random.default_rng(2407)
    deep = lambda s: low(brown(s), 120) / loud(low(brown(s), 120))
    save('MoleRumble', seamless(low(bed('SlamGround', 0.4, 9, 0), 200) * 0.3 + deep(9) * shaken(9, 3, 0.6) + bed('DrillGrind', 0.35, 9) * 0.25, 1.0), loop=True, level=0.3)
    save('MoleBore', seamless(bed('DrillGrind', 0.55, 7) + bed('DrillGrind', 0.8, 7) * 0.5 * shaken(7, 6, 0.6) + deep(7) * 0.4, 0.7), loop=True, level=0.3)
    save('MoleEngine', seamless(bed('TrackLoop', 0.6, 6) * 0.7 + bed('TractorDrive', 0.55, 6) + deep(6) * 0.3, 0.6), loop=True, level=0.28)
    save('MoleCrush', seamless(bed('HarvesterGrind', 0.6, 4.6) + bed('BreakMetal', 0.6, 4.6) * 0.5 * shaken(4.6, 9, 0.9), 0.6), loop=True, level=0.28)
    horn = np.tanh(3 * np.sin(2 * np.pi * np.cumsum(curve([(0, 290), (0.15, 365), (0.7, 365), (0.9, 240)], 0.9)) / rate)) * curve([(0, 0), (0.04, 1), (0.7, 0.9), (0.84, 0), (0.9, 0)], 0.9)
    save('MoleAlarm', low(horn, 2200), loop=True, level=0.22)
    save('MoleCrack', [mix(1.0, ('IceCrack', 0.5, 1, 0, k), ('BreakStone', 0.8, 0.6, 0.05, k)) for k in range(3)], level=0.26, fade=0.2)
    save('MoleBreach', [mix(3.6, ('Explosion', 0.75, 1, 0, k), ('BreakStone', 0.5, 1, 0.04, k), ('RockBreak', 0.55, 0.8, 0.35, 0), ('RockBreak', 0.45, 0.6, 0.9, 1)) for k in range(2)], level=0.4, fade=1.2)
    save('MoleClaw', [mix(0.8, ('SlamGround', 0.9, 1, 0, k), ('BulwarkClang', 0.6, 0.5, 0.02, k), ('ImpactStone', 0.7, 0.7, 0.08, k)) for k in range(4)], level=0.3, fade=0.2)
    save('MoleStress', [mix(1.7, ('BreakMetal', 0.4, 1, 0, k), ('ChainRattle', 0.5, 0.3, 0.2, k)) for k in range(3)], level=0.24, fade=0.5)
    save('MoleClang', [mix(0.6, ('ShellHull', 0.8, 1, 0, k), ('BulwarkClang', 0.8, 0.5, 0, k)) for k in range(4)], level=0.26, fade=0.2)
    save('MoleSteam', [high(white(1.3), 900 + 500 * k) * curve([(0, 0), (0.02, 1), (0.6, 0.6), (1.3, 0)], 1.3) for k in range(3)], level=0.2, fade=0.2)
    rise = np.cumsum(curve([(0, 90), (2.4, 420), (3.6, 1500)], 3.6)) / rate
    whine = np.sin(2 * np.pi * rise) + 0.5 * np.sin(2 * np.pi * rise * 2.01) + 0.3 * np.sign(np.sin(2 * np.pi * rise * 0.5))
    save('MoleOverload', (whine * 0.5 + bed('DrillGrind', 0.7, 3.6) * 0.8 + deep(3.6) * 0.5) * curve([(0, 0.15), (2.0, 0.5), (3.5, 1), (3.6, 1)], 3.6), level=0.34, fade=0.01)
    save('MoleBlast', [room(mix(3.4, ('TankShot', 0.6, 0.8, 0, 0), ('Explosion', 0.6, 1, 0, k), ('RockBreak', 0.5, 0.6, 0.5, k)), 3.0, 0.8, 500) for k in range(2)], level=0.42, fade=2)
    save('MoleBlastFar', [low(mix(4.8, ('ExplosionFar', 0.75, 1, 0, k), ('ThunderFar', 0.8, 0.5, 0.3, k)), 420) for k in range(2)], level=0.34, fade=2)
    save('MoleDebris', [mix(4.0, ('RockBreak', 0.6, 1, 0, 0), ('BreakStone', 0.6, 0.9, 0.5, k), ('ImpactStone', 0.6, 0.8, 1.3, k), ('RockBreak', 0.8, 0.5, 1.7, 1), ('ImpactStone', 0.8, 0.5, 2.6, k + 1)) for k in range(2)], level=0.28, fade=1)
    save('MoleCrumble', [mix(1.4, ('ImpactStone', 1.1, 0.5, 0.0, k), ('StepGravel', 0.8, 0.8, 0.1, k), ('StepGravel', 1.0, 0.6, 0.45, k + 1), ('ImpactStone', 1.4, 0.3, 0.8, k + 2)) for k in range(4)], level=0.18, fade=0.4)
    fall = bed('TrackLoop', 0.6, 4.0)
    spun = np.interp(np.cumsum(curve([(0, 1), (1.4, 0.75), (3.2, 0.2), (4, 0.05)], 4.0)), np.arange(len(fall)), fall) * curve([(0, 1), (2.4, 0.7), (3.4, 0.1), (4, 0)], 4.0)
    save('MoleStop', spun + mix(4.0, ('BreakMetal', 0.45, 0.6, 0.1, 0), ('SlamGround', 0.7, 0.9, 3.0, 0), ('BulwarkClang', 0.45, 0.5, 3.05, 1)), level=0.28, fade=0.6)


if __name__ == '__main__': run()
