import math, os, sys
import bpy
from mathutils import Matrix, Vector
from ilhado_blender import export, preview, reset
from TESOURO_ilha import Peca, spin, shots, tau


def vara():
    reset()
    p = Peca('vara')
    ring = lambda z, r, t, color, sides=12: p.tube([(math.cos(tau * i / sides) * r, math.sin(tau * i / sides) * r, z) for i in range(sides)], t, color, 5, True)
    p.lathe([(0.012, 0), (0.021, 0.004), (0.022, 0.022), (0.0175, 0.03)], 'ClothBlack', 12)
    p.lathe([(0.0175, 0.03), (0.02, 0.05), (0.0185, 0.12), (0.0165, 0.2), (0.0165, 0.21)], 'PlankLight', 12)
    p.lathe([(0.0145, 0.21), (0.0145, 0.34)], 'DrillSteel', 12)
    for z in (0.222, 0.326): ring(z, 0.0148, 0.0035, 'DrillIron')
    p.lathe([(0.0165, 0.34), (0.019, 0.37), (0.0175, 0.44), (0.012, 0.49)], 'PlankLight', 12)
    p.lathe([(0.0125, 0.488), (0.0115, 0.505)], 'AgedGold', 12)
    stick = [(0.0098, 0.5), (0.0088, 0.75), (0.0074, 1.0), (0.0058, 1.25), (0.0042, 1.55), (0.0026, 1.9)]
    cuts = []
    for (r0, z0), (r1, z1) in zip(stick, stick[1:]):
        for i in range(4): cuts.append((r0 + (r1 - r0) * i / 4, z0 + (z1 - z0) * i / 4))
    p.lathe(cuts + [stick[-1]], ['RedRockDark' if r > 0.0031 else 'Red' for r, z in cuts], 8)
    for z, r in ((0.62, 0.016), (0.86, 0.013), (1.1, 0.0105), (1.34, 0.0085), (1.56, 0.007), (1.75, 0.0055)):
        thin = 0.0098 - (z - 0.5) * 0.0052
        p.lathe([(thin + 0.0012, z - 0.018), (thin + 0.0014, z + 0.018)], 'AgedGold', 8, None, True, (False, False))
        c = Vector((0, -thin - r, z))
        p.tube([c + Vector((math.cos(tau * i / 12) * r, math.sin(tau * i / 12) * r, 0)) for i in range(12)], 0.0016, 'MetalLight', 5, True)
        for s in (1, -1): p.tube([(s * r * 0.75, -thin - r * 0.45, z), (s * thin * 0.6, -thin * 0.7, z - r * 1.3)], 0.0013, 'MetalLight', 4)
    p.lathe([(0.0032, 1.9), (0.0042, 1.904), (0.0032, 1.912)], 'MetalLight', 8)
    hub = Vector((0, -0.062, 0.275))
    p.box((0, -0.018, 0.275), (0.014, 0.012, 0.085), 'DrillIron', 0.003)
    p.box((0, -0.034, 0.275), (0.011, 0.032, 0.02), 'DrillIron', 0.003)
    place = Matrix.Translation(hub) @ spin('Y', 90)
    p.lathe([(0.02, -0.024), (0.0285, -0.022), (0.0285, -0.018), (0.017, -0.016), (0.0205, 0), (0.017, 0.016), (0.0285, 0.018), (0.0285, 0.022), (0.02, 0.024)], ['DrillSteel', 'DrillSteel', 'DrillSteel', 'PlasterCream', 'PlasterCream', 'DrillSteel', 'DrillSteel', 'DrillSteel'], 16, place)
    for s in (1, -1): p.lathe([(0.034, 0.025 * s - 0.002), (0.0345, 0.025 * s + 0.002)], 'HullRed', 16, place, False)
    p.tube([hub + Vector((0.027, 0, 0)), hub + Vector((0.044, 0, 0))], 0.0045, 'DrillIron', 8)
    p.tube([hub + Vector((0.043, -0.03, 0.02)), hub + Vector((0.043, 0.0, 0)), hub + Vector((0.043, 0.03, -0.02))], 0.0042, 'MetalLight', 6)
    for s in (1, -1): p.lathe([(0.006, 0), (0.0085, 0.005), (0.0085, 0.017), (0.006, 0.021)], 'ClothBlack', 9, Matrix.Translation(hub + Vector((0.043, 0.03 * s, -0.02 * s))) @ spin('Y', 90))
    guide = [hub + Vector((0, -0.012, 0.018)), (0, -0.0252, 0.62), (0, -0.0212, 0.86), (0, -0.0172, 1.1), (0, -0.0139, 1.34), (0, -0.0113, 1.56), (0, -0.0088, 1.75), (0, -0.004, 1.908)]
    p.tube(guide, 0.0011, 'White', 4)
    p.build()
    export('PESCA/vara_pesca')
    preview(shots + '/pesca_vara.png', (20, 110), 8, 700)
    preview(shots + '/pesca_vara_carretel.png', (60,), 14, 700, None, 5.0)


def boia():
    reset()
    p = Peca('boia')
    ball = lambda a: (math.cos(a) * 0.075, math.sin(a) * 0.075)
    low = [ball(math.radians(a)) for a in range(-80, 1, 16)]
    high = [ball(math.radians(a)) for a in range(0, 81, 16)]
    p.lathe(low, 'White', 18)
    p.lathe([(0.0765, -0.006), (0.0785, 0), (0.0765, 0.006)], 'ClothBlack', 18, None, True, (False, False))
    p.lathe(high, 'Red', 18)
    p.lathe([(0.014, 0.068), (0.011, 0.09), (0.008, 0.19), (0.013, 0.193), (0.013, 0.215), (0.005, 0.22)], ['ClothBlack', 'White', 'ClothOrange', 'ClothOrange', 'ClothOrange'], 10)
    p.lathe([(0.004, -0.11), (0.008, -0.095), (0.01, -0.07)], 'DrillIron', 8)
    p.build()
    export('PESCA/boia')
    preview(shots + '/pesca_boia.png', (20,), 14, 420)


only = [a for a in sys.argv[sys.argv.index('--') + 1:]] if '--' in sys.argv else []
for make in (vara, boia):
    if not only or make.__name__ in only: make()
