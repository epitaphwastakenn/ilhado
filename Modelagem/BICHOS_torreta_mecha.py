from BICHOS_kit import *

m = Model('torreta_mecha')
m.bone('corpo', (0, 0.78, 0))
m.bone('cabeca', (0, 1.0, 0), 'corpo')
m.bone('canoE', (-0.18, 1.32, 0.5), 'cabeca', True)
m.bone('olho', (0, 1.56, 0.42), 'cabeca')
m.bone('antena', (0.36, 1.7, -0.4), 'cabeca')
steel, dark, yellow, black = 'MechaGray', 'MetalDark', 'MechaYellow', 'ClothBlack'
p = Pile()
for i in range(3):
    turn = euler(0, 28.6 + i * 120)
    at = lambda x, y, z: turn @ np.array((x, y, z))
    lean = turn @ euler(38)
    p.block(at(0, 0.8, 0.27), (0.24, 0.24, 0.26), dark, 'corpo', 0.04, turn)
    p.tube([at(-0.15, 0.78, 0.36), at(0.15, 0.78, 0.36)], [0.085, 0.085], steel, 'corpo', 10, 40)
    p.block(at(0, 0.6, 0.55), (0.2, 0.17, 0.52), yellow, 'corpo', 0.035, lean)
    p.block(at(0, 0.675, 0.6), (0.1, 0.06, 0.32), black, 'corpo', 0.015, lean)
    p.tube([at(0, 0.43, 0.72), at(0, 0.14, 0.95)], [0.058, 0.058], steel, 'corpo', 8, 40)
    p.tube([at(0, 0.36, 0.775), at(0, 0.3, 0.823)], [0.076, 0.076], dark, 'corpo', 8, 40)
    p.tube([at(0, 0.5, 0.3), at(0, 0.24, 0.84)], [0.034, 0.028], 'MetalLight', 'corpo', 6, 40)
    p.sphere(at(0, 0.13, 0.96), 0.088, dark, 'corpo', None, 5, 9)
    p.block(at(0, 0.055, 1.0), (0.32, 0.11, 0.38), steel, 'corpo', 0.035, turn, taper=(0.72, 0.72))
    p.block(at(0, 0.016, 1.0), (0.35, 0.034, 0.41), 'Rubber', 'corpo', 0.012, turn)
    for side in (-1, 1): p.spike(at(side * 0.1, 0.05, 1.17), at(side * 0.115, 0.012, 1.27), 0.042, 'MetalLight', 'corpo', 5, steps=1)
p.tube([(0, 0.6, 0), (0, 0.9, 0)], [0.27, 0.3], dark, 'corpo', 14, 40, up=(0, 0, 1))
p.tube([(0, 0.88, 0), (0, 0.98, 0)], [0.42, 0.42], steel, 'cabeca', 16, 40, up=(0, 0, 1))
for i in range(8):
    a = math.tau * (i + 0.5) / 8
    p.sphere((math.sin(a) * 0.425, 0.93, math.cos(a) * 0.425), 0.026, 'MetalLight', 'cabeca', None, 3, 6)
p.block((0, 1.3, -0.06), (0.92, 0.6, 0.98), yellow, 'cabeca', 0.08)
p.block((0, 1.3, 0.44), (0.7, 0.46, 0.2), steel, 'cabeca', 0.05)
p.block((0, 1.05, 0.42), (0.78, 0.2, 0.26), yellow, 'cabeca', 0.05, euler(-22))
p.block((0, 1.64, -0.1), (0.66, 0.14, 0.72), steel, 'cabeca', 0.045, taper=(0.86, 0.86))
p.block((0, 1.36, -0.6), (0.56, 0.4, 0.16), dark, 'cabeca', 0.035)
for k in range(4): p.block((0, 1.23 + k * 0.085, -0.685), (0.42, 0.04, 0.04), steel, 'cabeca', 0.012, euler(24))
for side in (-1, 1):
    p.block((side * 0.475, 1.3, -0.06), (0.07, 0.46, 0.8), black, 'cabeca', 0.025)
    for k in range(4): p.slab([(-0.05, -0.2), (0.05, -0.2), (0.17, 0.2), (0.07, 0.2)], 0.03, 'Hazard', 'cabeca', facing((side, 0, 0)), (side * 0.515, 1.3, (-0.41 + k * 0.2) if side < 0 else (0.29 - k * 0.2)), 0.12)
    for y in (1.12, 1.48):
        for z in (-0.4, 0.28): p.sphere((side * 0.43, y, z + 0.0), (0.0, 0.0, 0.0), 'MetalLight', 'cabeca', None, 2, 3) if False else None
    bone = 'canoE' if side < 0 else 'canoD'
    x = side * 0.18
    p.tube([(x, 1.32, 0.5), (x, 1.32, 0.7)], [0.115, 0.105], dark, bone, 12, 40)
    p.tube([(x, 1.32, 0.68), (x, 1.32, 1.18)], [0.062, 0.056], steel, bone, 10, 40)
    for k in range(4): p.tube([(x, 1.32, 0.76 + k * 0.085), (x, 1.32, 0.795 + k * 0.085)], [0.084, 0.084], dark, bone, 10, 40)
    p.tube([(x, 1.32, 1.16), (x, 1.32, 1.2), (x, 1.32, 1.31), (x, 1.32, 1.35)], [0.062, 0.086, 0.086, 0.068], black, bone, 10, 40, caps=False)
    p.tube([(x, 1.32, 1.35), (x, 1.32, 1.2)], [0.068, 0.045], 'Soot', bone, 10, 40)
    p.block((x, 1.4, 1.255), (0.03, 0.03, 0.09), 'Hazard', bone, 0.008)
p.block((-0.66, 1.2, -0.12), (0.3, 0.46, 0.5), 'ClothOlive', 'cabeca', 0.04)
p.block((-0.66, 1.445, -0.12), (0.33, 0.06, 0.53), dark, 'cabeca', 0.02)
p.slab([(-0.07, -0.05), (0.07, -0.05), (0.0, 0.07)], 0.02, 'Hazard', 'cabeca', facing((-1, 0, 0)), (-0.815, 1.2, -0.12), 0.2)
for k in range(9):
    t = k / 8
    a = math.pi * t
    spot = np.array((-0.6 + 0.34 * t, 1.47 + math.sin(a) * 0.13, 0.12 + 0.22 * t))
    p.tube([spot + (0, 0, -0.055), spot + (0, 0, 0.02), spot + (0, 0, 0.065)], [0.021, 0.021, 0.006], lambda q, s=spot: 'Rust' if q[2] > s[2] + 0.025 else 'CharBrass', 'cabeca', 6, 40)
p.block((0, 1.56, 0.36), (0.34, 0.24, 0.24), yellow, 'cabeca', 0.045)
p.tube([(0, 1.56, 0.44), (0, 1.56, 0.53)], [0.105, 0.115], black, 'olho', 12, 40)
p.sphere((0, 1.6, 0.47), (0.135, 0.12, 0.13), dark, 'olho', euler(28), 4, 12, bottom=0.42, shell=0.14)
p.tube([(0.36, 1.68, -0.4), (0.36, 1.76, -0.4)], [0.05, 0.035], dark, 'cabeca', 8, 40, up=(0, 0, 1))
p.tube([(0.36, 1.74, -0.4), (0.38, 2.28, -0.46)], [0.014, 0.008], 'MetalLight', 'antena', 5, 60, up=(0, 0, 1))
for k in range(9):
    x = -0.28 + k * 0.07
    p.slab([(-0.033, 0.03), (0.033, 0.03), (0.0, -0.055)], 0.024, 'White', 'cabeca', euler(-22), (x, 1.075 - abs(k - 4) * 0.002, 0.56), 0.1)
p.slab([(-0.33, -0.012), (0.33, -0.012), (0.33, 0.012), (-0.33, 0.012)], 0.03, 'Red', 'cabeca', euler(-22), (0, 1.112, 0.548), 0.05)
m.part('Corpo', p)
eye = Pile()
eye.sphere((0, 1.56, 0.515), (0.086, 0.086, 0.045), 'Red', 'olho', None, 6, 12)
eye.sphere((-0.03, 1.59, 0.548), (0.02, 0.02, 0.01), 'White', 'olho', None, 3, 6)
m.part('Brilho', eye, 'olho')
tip = Pile()
tip.sphere((0.381, 2.3, -0.462), 0.034, 'Red', 'antena', None, 5, 8)
m.part('BrilhoAntena', tip, 'antena')
m.finish(zoom=1.35)
