import math, os, sys
import bpy
from mathutils import Matrix, Vector
from ilhado_blender import export, preview, reset
from TESOURO_ilha import Peca, spin, shots, tau


def ease(points, t):
    for (a, x), (b, y) in zip(points, points[1:]):
        if t <= b:
            k = (t - a) / (b - a)
            return x + (y - x) * (k * k * (3 - 2 * k) * 0.55 + k * 0.45)
    return points[-1][1]


def fin(p, base, tips, color, edge=None, thick=0.0025):
    rows = [(Vector(a), Vector(b)) for a, b in zip(base, tips)]
    for (a, b), (c, d) in zip(rows, rows[1:]):
        m, n = a.lerp(b, 0.72), c.lerp(d, 0.72)
        for side in (1, -1):
            lift = Vector((0, 0, thick * side))
            for quad, tone in (([a + lift, c + lift, n + lift * 0.6, m + lift * 0.6], color), ([m + lift * 0.6, n + lift * 0.6, d, b], edge or color)):
                p.face(quad if side == 1 else quad[::-1], tone, True)


def fish(name, length, tall, thick, tones, tail='fork', tail_color=None, fin_color=None, bars=(), band=None, dots=None, eye='EyeWhite', eye_size=0.014, belly_line=-0.45, top=None, whiskers=False, finlets=None, spikes=False, glow=None, lure=None, crown=False, shots_too=True):
    reset()
    p = Peca(name)
    back, side, belly = tones
    tail_color, fin_color = tail_color or back, fin_color or back
    rings, sides = 22, 16
    outline = top or [(0, 0.10), (0.05, 0.36), (0.14, 0.66), (0.32, 1.0), (0.5, 0.94), (0.72, 0.55), (0.88, 0.24), (1, 0.17)]
    body = length * 0.82
    lift = thick
    grid = []
    for i in range(rings + 1):
        t = i / rings
        h, w = ease(outline, t) * tall, max(ease(outline, t) ** 0.85 * thick, 0.0035)
        if t > 0.85: w *= 1 - (t - 0.85) * 3.2
        x = -length / 2 + body * t
        grid.append([p.bm.verts.new((x, -math.sin(tau * k / sides) * h, lift + math.cos(tau * k / sides) * w)) for k in range(sides)])
    for i in range(rings):
        t = (i + 0.5) / rings
        for k in range(sides):
            high = math.sin(tau * (k + 0.5) / sides)
            color = back if high > 0.5 else belly if high < belly_line else side
            if band and band[1] < high < band[2] and 0.2 < t < 0.95: color = band[0]
            for at, wide, tone in bars:
                if abs(t - at) < wide and high > -0.35: color = tone
            if t < 0.05: color = side
            p.face([grid[i][k], grid[i + 1][k], grid[i + 1][(k + 1) % sides], grid[i][(k + 1) % sides]], color, True)
    p.face(list(grid[0]), 'CharMouth')
    p.face(list(reversed(grid[-1])), back)
    at = lambda t: (-length / 2 + body * t, ease(outline, t) * tall, max(ease(outline, t) ** 0.85 * thick, 0.0035))
    ex, eh, ew = at(0.115)
    for s in (1, -1):
        place = Matrix.Translation((ex, -eh * 0.26, lift + s * ew * 0.86)) @ (Matrix() if s == 1 else spin('X', 180))
        if eye:
            p.lathe([(eye_size, 0), (eye_size * 0.95, eye_size * 0.32), (eye_size * 0.6, eye_size * 0.5)], eye, 10, place, True, (False, True))
            p.lathe([(eye_size * 0.58, eye_size * 0.5), (eye_size * 0.5, eye_size * 0.62)], 'EyeBlack', 8, place, False, (False, True))
        gx, gh, gw = at(0.235)
        arc = [(gx + math.cos(a) * gh * 0.24 - gh * 0.1, -math.sin(a) * gh * 0.68, lift + s * (gw * math.sqrt(max(0.05, 1 - (math.sin(a) * 0.68) ** 2)) + 0.0004)) for a in [(-1.25 + 2.5 * i / 8) for i in range(9)]]
        p.tube(arc, max(0.0014, tall * 0.02), back, 4)
        fx, fh, fw = at(0.31)
        out = length * 0.13
        base = [Vector((fx + j * 0.012 * length / 0.3, fh * (0.12 + j * 0.12), lift + s * fw * 0.93)) for j in range(3)]
        tips = [b + Vector((out * (1.0 - j * 0.22), out * (0.28 + j * 0.2), s * out * 0.34)) for j, b in enumerate(base)]
        fin(p, base, tips, fin_color)
    def edge_fin(a, b, height, sign, lean=0.35, n=7, color=None):
        base, tips = [], []
        for i in range(n):
            t = a + (b - a) * i / (n - 1)
            x, h, _ = at(t)
            k = i / (n - 1)
            size = height * tall * (math.sin(math.pi * min(1, 0.22 + k * 0.72)) ** 0.7) * (1 - 0.35 * k)
            base.append((x, -sign * h * 0.93, lift)), tips.append((x + size * lean + size * 0.3 * k, -sign * (h * 0.93 + size), lift))
        fin(p, base, tips, color or fin_color, None)
    if spikes:
        for i in range(2, rings - 5, 2):
            for k in range(0, sides, 2):
                k += (i // 2) % 2
                v = grid[i][k % sides].co
                c = Vector((v.x, 0, lift))
                way = (v - c).normalized()
                p.lathe([(0.0045, -0.002), (0.0005, 0.018)], 'PlasterCream', 5, Matrix.Translation(v) @ way.to_track_quat('Z', 'Y').to_matrix().to_4x4(), False, (False, False))
        edge_fin(0.62, 0.78, 0.35, 1)
    else:
        edge_fin(0.3, 0.7 if tail != 'moon' else 0.46, 0.55, 1)
        edge_fin(0.6, 0.78 if tail != 'moon' else 0.7, 0.42, -1)
    if finlets:
        for i in range(6):
            x, h, _ = at(0.72 + i * 0.042)
            for sign in (1, -1): fin(p, [(x, -sign * h * 0.9, lift), (x + 0.018, -sign * h * 0.86, lift)], [(x + 0.014, -sign * (h + 0.017), lift), (x + 0.02, -sign * (h + 0.013), lift)], finlets)
    x0, h0, _ = at(0.985)
    reach = length * 0.18
    span = tall * (1.15 if tail == 'moon' else 0.95 if tail == 'fork' else 0.8)
    n = 9
    base = [(x0, (-1 + 2 * i / (n - 1)) * h0 * 0.92, lift) for i in range(n)]
    tips = []
    for i in range(n):
        u = -1 + 2 * i / (n - 1)
        depth = {'fork': 0.5 + 0.5 * abs(u) ** 1.3, 'moon': 0.24 + 0.76 * abs(u) ** 1.7, 'round': 1 - 0.22 * u * u}[tail]
        tips.append((x0 + reach * depth, u * span, lift))
    fin(p, base, tips, tail_color, None, 0.003)
    if dots:
        color, spots, r = dots
        for t, u in spots:
            x, h, w = at(t)
            for s in (1, -1):
                y = -h * u
                z = w * math.sqrt(max(0.02, 1 - u * u))
                normal = Vector((0, y / (h * h), s * z / (w * w))).normalized()
                p.lathe([(r, 0.0002), (r * 0.7, 0.0014)], color, 7, Matrix.Translation((x, y, lift + s * z)) @ normal.to_track_quat('Z', 'Y').to_matrix().to_4x4(), False, (False, True))
    if whiskers:
        x, h, w = at(0.03)
        for s in (1, -1):
            for drop, far in ((0.2, 0.34), (0.75, 0.22)): p.tube([(x, h * drop, lift + s * w * 0.8), (x - length * far * 0.25, h * drop + length * 0.05, lift + s * (w + length * 0.04)), (x + length * far * 0.1, h * drop + length * 0.13, lift + s * (w + length * 0.07))], [0.0028, 0.002, 0.0008], belly, 5)
    if lure:
        x, h, w = at(0.16)
        stalk = [(x, -h * 0.95, lift), (x - length * 0.05, -h - length * 0.12, lift), (x - length * 0.17, -h - length * 0.14, lift), (x - length * 0.23, -h - length * 0.08, lift)]
        p.tube(stalk, [0.004, 0.0032, 0.0026, 0.0024], back, 6)
        p.lathe([(0.003, -0.013), (0.0115, -0.004), (0.0115, 0.004), (0.003, 0.013)], lure, 8, Matrix.Translation(stalk[-1]))
    if crown:
        x, h, _ = at(0.19)
        for i in range(5):
            c = Vector((x + (i - 2) * 0.011, -h * 0.97, lift))
            p.lathe([(0.006, -0.004), (0.0045, 0.006), (0.0008, 0.022 if i % 2 == 0 else 0.015)], 'Gold', 5, Matrix.Translation(c) @ spin('X', 90), False)
            if i % 2 == 0: p.gem(c + Vector((0, -0.024, 0)), 0.0045, 'Red')
    p.build()
    export('PESCA/' + name)
    preview(shots + '/pesca_' + name + '.png', (20,), 58, 420)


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


def bota():
    reset()
    p = Peca('bota')
    sides, rings = 16, []
    foot = [(0.146, 0.016, 0.02), (0.138, 0.034, 0.038), (0.11, 0.045, 0.054), (0.065, 0.047, 0.066), (0.02, 0.043, 0.084), (-0.03, 0.043, 0.112), (-0.075, 0.045, 0.118), (-0.108, 0.036, 0.1), (-0.12, 0.018, 0.07)]
    loft = [[p.bm.verts.new((x, math.cos(tau * i / sides) * wide, 0.02 + (0.5 + 0.5 * math.sin(tau * i / sides)) ** 0.8 * high)) for i in range(sides)] for x, wide, high in foot]
    for i, (a, b) in enumerate(zip(loft, loft[1:])):
        for k in range(sides): p.face([a[k], b[k], b[(k + 1) % sides], a[(k + 1) % sides]], 'WoodDark' if i < 2 else 'Leather', True)
    p.face(list(loft[0]), 'WoodDark')
    p.face(list(reversed(loft[-1])), 'Leather')
    for x, z, a, b in [(-0.05, 0.08, 0.064, 0.044), (-0.055, 0.13, 0.057, 0.045), (-0.06, 0.18, 0.054, 0.046), (-0.063, 0.235, 0.057, 0.05), (-0.064, 0.285, 0.061, 0.054)]:
        rings.append([p.bm.verts.new((x + math.cos(tau * i / sides) * a, math.sin(tau * i / sides) * b, z)) for i in range(sides)])
    for a, b in zip(rings, rings[1:]):
        for k in range(sides): p.face([a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k]], 'Leather', True)
    rim = [v.co.copy() for v in rings[-1]]
    middle = sum(rim, Vector()) / sides
    p.tube(rim, 0.0065, 'WoodDark', 6, True)
    inner = [middle + (v - middle) * 0.9 + Vector((0, 0, -0.05)) for v in rim]
    for k in range(sides): p.face([rim[(k + 1) % sides], rim[k], inner[k], inner[(k + 1) % sides]], 'CharMouth', True)
    p.face(inner, 'CharMouth')
    p.box((0.015, 0, 0.012), (0.285, 0.098, 0.024), 'ClothBlack', 0.01, None, (0.98, 0.96))
    p.box((-0.088, 0, 0.002), (0.078, 0.092, 0.03), 'ClothBlack', 0.006)
    for i in range(4):
        z, x = 0.118 + i * 0.036, (0.012, 0.0, -0.005, -0.006)[i]
        for s in (1, -1): p.tube([(x + 0.004, -0.024 * s, z), (x + 0.012, 0, z + 0.008), (x + 0.004, 0.024 * s, z + 0.018)], 0.0032, 'Hay', 5)
    p.tube([(-0.002, 0.02, 0.244), (0.006, 0.032, 0.205), (0.002, 0.042, 0.16)], [0.0032, 0.0032, 0.002], 'Hay', 5)
    for path in ([(-0.118, 0.015, 0.292), (-0.128, 0.018, 0.22), (-0.122, 0.024, 0.14), (-0.136, 0.03, 0.05)], [(-0.05, -0.048, 0.295), (-0.045, -0.056, 0.22), (-0.055, -0.052, 0.14)], [(0.055, -0.012, 0.09), (0.062, -0.04, 0.074), (0.075, -0.056, 0.03)]):
        p.tube(path, [0.011, 0.012, 0.009, 0.003][:len(path)], 'KelpLight', 5)
    p.build()
    export('PESCA/bota_velha')
    preview(shots + '/pesca_bota.png', (20, 200), 18, 420)


tall_shape = [(0, 0.08), (0.05, 0.34), (0.15, 0.72), (0.34, 1.0), (0.55, 0.9), (0.76, 0.42), (0.88, 0.22), (1, 0.2)]
torpedo = [(0, 0.05), (0.06, 0.38), (0.2, 0.78), (0.4, 1.0), (0.6, 0.8), (0.8, 0.34), (0.92, 0.12), (1, 0.09)]
puffed = [(0, 0.14), (0.05, 0.3), (0.16, 0.74), (0.36, 1.0), (0.56, 0.94), (0.72, 0.5), (0.84, 0.2), (1, 0.14)]
flathead = [(0, 0.3), (0.05, 0.56), (0.16, 0.86), (0.3, 1.0), (0.5, 0.82), (0.72, 0.5), (0.88, 0.28), (1, 0.18)]
speckles = [(0.34, 0.62), (0.42, 0.75), (0.45, 0.35), (0.52, 0.6), (0.58, 0.3), (0.62, 0.72), (0.68, 0.45), (0.75, 0.65), (0.8, 0.2), (0.38, 0.1), (0.55, -0.1)]


def peixes():
    fish('sardinha', 0.2, 0.024, 0.014, ('WaterDeep', 'MetalLight', 'White'), 'fork', 'SteelGrayLight', 'SteelGrayLight', eye_size=0.0065, dots=('ClothNavy', [(0.32, 0.3), (0.42, 0.3), (0.52, 0.28), (0.62, 0.26)], 0.0022))
    fish('tilapia', 0.32, 0.075, 0.03, ('KhakiDark', 'ClothKhaki', 'PlasterCream'), 'round', 'RedRock', 'KhakiDark', [(0.36, 0.022, 'OliveDark'), (0.5, 0.022, 'OliveDark'), (0.64, 0.022, 'OliveDark'), (0.78, 0.022, 'OliveDark')], eye_size=0.0095, top=tall_shape)
    fish('truta', 0.38, 0.05, 0.028, ('OliveDark', 'ClothKhaki', 'PlasterCream'), 'fork', 'ClothOlive', 'ClothOlive', band=('ClothPink', -0.25, 0.25), eye_size=0.009, dots=('ClothBlack', speckles, 0.0032))
    fish('robalo', 0.5, 0.056, 0.032, ('SteelGrayDark', 'MetalLight', 'White'), 'fork', 'AgedGold', 'SteelGrayDark', band=('ClothBlack', 0.05, 0.4), eye='AgedGold', eye_size=0.011)
    fish('tucunare', 0.46, 0.074, 0.036, ('OliveDark', 'ClothYellow', 'PlasterCream'), 'round', 'ClothOrange', 'ClothOlive', [(0.38, 0.034, 'ClothBlack'), (0.56, 0.034, 'ClothBlack'), (0.74, 0.03, 'ClothBlack')], eye='Red', eye_size=0.012, dots=('ClothBlack', [(0.93, 0.1)], 0.0085))
    fish('salmao', 0.6, 0.068, 0.04, ('SteelGrayDark', 'CrabRed', 'PlasterPeach'), 'fork', 'CrabRed', 'SteelGrayDark', eye='AgedGold', eye_size=0.012, dots=('ClothBlack', [(t, max(u, 0.35)) for t, u in speckles], 0.0042))
    fish('baiacu', 0.3, 0.088, 0.078, ('ClothBrown', 'ClothYellow', 'White'), 'round', 'ClothYellow', 'ClothYellow', eye_size=0.0165, belly_line=-0.12, top=puffed, spikes=True)
    fish('atum', 0.95, 0.12, 0.085, ('ClothNavy', 'SteelGrayLight', 'White'), 'moon', 'ClothNavy', 'ClothNavy', eye_size=0.017, top=torpedo, finlets='ClothYellow')
    fish('bagre_cego', 0.48, 0.05, 0.046, ('RotPale', 'PlasterPink', 'DeepPale'), 'round', 'PlasterPink', 'PlasterPink', eye=None, top=flathead, whiskers=True)
    fish('peixe_lume', 0.34, 0.07, 0.04, ('DeepBlack', 'DeepBlue', 'LumeBlueDeep'), 'fork', 'LumeBlue', 'LumeBlue', eye='LumeWhite', eye_size=0.012, top=tall_shape, dots=('LumeCyan', [(0.3, -0.1), (0.38, 0.05), (0.46, 0.12), (0.54, 0.15), (0.62, 0.14), (0.7, 0.1), (0.78, 0.05), (0.35, -0.5), (0.5, -0.5), (0.65, -0.5)], 0.0048), lure='LumeCyan')
    fish('peixe_ouro', 0.36, 0.076, 0.036, ('AgedGold', 'Gold', 'BlossomYellow'), 'fork', 'AgedGold', 'AgedGold', eye='White', eye_size=0.0115, top=tall_shape, band=('BlossomYellow', -0.1, 0.12), crown=True)


only = [a for a in sys.argv[sys.argv.index('--') + 1:]] if '--' in sys.argv else []
for make in (vara, boia, bota, peixes):
    if not only or make.__name__ in only: make()
