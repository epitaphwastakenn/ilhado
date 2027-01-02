import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

steel, edge, deep, bright, ink = 'RoofSlateDark', 'SlateRock', 'DrillIron', 'SteelGrayLight', 'EyeBlack'
wood, grain, glow = 'DesertVarnish', 'RoofShingleDark', 'SandstoneDark'
gold, oldGold = 'Brass', 'BrassDark'
chrome, shade, shine = 'WinterShade', 'SteelGrayLight', 'Airliner'


def oval(a, high, wide, power):
    c, s = math.cos(a), math.sin(a)
    k = 2 / power
    return math.copysign(abs(c) ** k, c) * wide, math.copysign(abs(s) ** k, s) * high


def body(p, sections, sides=16, power=2.6, tint=None, axis='z', steps=1):
    if steps > 1:
        lines = [spline([(s[i], 0, 0) for s in sections], steps) for i in range(len(sections[0]))]
        sections = [tuple(line[k].x for line in lines) for k in range(len(lines[0]))]
    bm = bmesh.new()
    rings = []
    for at, middle, high, wide in sections:
        ring = []
        for i in range(sides):
            x, y = oval(math.tau * (i + 0.5) / sides, high, wide, power)
            ring.append(bm.verts.new((x, middle + y, at) if axis == 'z' else (x, at, middle + y)))
        rings.append(ring)
    for r in range(1, len(rings)):
        for i in range(sides):
            f = bm.faces.new((rings[r - 1][i], rings[r - 1][(i + 1) % sides], rings[r][(i + 1) % sides], rings[r][i]))
            f.material_index = p.color(tint(r, i))
    for ring, r in ((rings[0], 0), (rings[-1], len(rings))): bm.faces.new(ring).material_index = p.color(tint(r, 0))
    p.merge(bm)


def grained(main, dark, light, sides):
    def tint(r, i):
        side = i % (sides // 2)
        if side in (1, sides // 2 - 2): return light if (r // 3 + i) % 3 else main
        return dark if (i * 5 + r // 4 * 3) % 7 == 0 else main
    return tint


def screw(p, x, y, z, radius=4, color=oldGold):
    side = 1 if x > 0 else -1
    p.rod(color, (x - side * 3, y, z), (x + side * 1.2, y, z), radius, sides=10, bevel=0.6)
    p.block(ink, (x + side * 1.2, y, z), (0.5, radius * 0.4, radius * 1.4), 0, (35, 0, 0))


def guard(p, color, start, end, low, top, half=6, thick=3.2):
    path = spline([(0, top, start), (0, low + 7, start + 1), (0, low, start + 14), (0, low, end - 14), (0, low + 7, end - 1), (0, top, end)], 4)
    p.sweep(color, path, half, sides=8, flat=thick / half, up=(0, 0.2, -1))


def trigger(p, color, z, top, reach=26):
    p.sweep(color, spline([(0, top, z), (0, top - reach * 0.45, z - 3), (0, top - reach, z + 5)], 4), [4.4, 4, 3], sides=8)


def cartridge(p, x, y, start, neck, end, radius, case=gold, tip='CopperWorn'):
    p.lathe([(start, 0, oldGold), (start, radius * 0.34, oldGold), (start, radius * 1.14, case), (start + 1.8, radius * 1.14, case), (start + 2.6, radius * 0.95, case), (start + 3.4, radius, case), (neck, radius, case), (neck, radius * 0.88, tip), ((neck + end) / 2 + 1, radius * 0.78, tip), (end - 1, radius * 0.36, tip), (end, 0, tip)], (x, y), 10)


def thompson():
    reset()
    bore, line = 54, 108
    p, m = Peca('Corpo'), Peca('Miras')
    p.loft(steel, [(-74, 24, 74, 20), (-66, 20, 82, 23), (150, 20, 82, 23), (190, 24, 82, 23), (204, 30, 78, 20)], 6, edge)
    p.loft(steel, [(-62, 4, 24, 18), (-46, -2, 24, 20), (76, -2, 24, 20), (92, 8, 24, 20)], 5, edge)
    p.lathe([(196, 0, steel), (196, 21, steel), (202, 24, edge), (214, 24, steel), (218, 17, deep), (330, 15, deep), (332, 12.5, steel), (392, 12, steel), (392, 0, steel)], (0, bore), 18)
    for i in range(10):
        z = 222 + i * 10.4
        r = 22.5 - i * 0.55
        p.lathe([(z, 14, steel), (z, r - 1, steel), (z + 1.2, r, edge), (z + 4.4, r, edge), (z + 5.6, r - 1, steel), (z + 5.6, 14, steel), (z, 14, steel)], (0, bore), 18)
    p.lathe([(372, 12, steel), (372, 17, steel), (376, 19, edge), (424, 19, steel), (430, 17, edge), (430, 8, ink), (396, 7.4, ink), (396, 0, ink)], (0, bore), 18)
    for i in range(4): p.block(ink, (0, bore + 18.2, 385 + i * 10.5), (17, 3, 4.4), 0.6)
    m.block(steel, (0, bore + 22, 415), (9, 12, 16), 2)
    m.plate(edge, [(406, bore + 26), (424, bore + 26), (417, line), (412, line)], 2.1, 0.7)
    m.rod('Marble', (0, line - 3.4, 411.4), (0, line - 3.4, 412.8), 2.6, sides=10, bevel=0.3)

    for side in (-1, 1):
        m.block(edge, (side * 11, 92, -52), (7, 26, 12), 2)
        m.block(steel, (side * 7.4, 101, -52), (7, 13, 7), 1.6)
        m.rod('Marble', (side * 7.4, 102, -55.8), (side * 7.4, 102, -55.1), 1.9, sides=8, bevel=0.2)
        m.rod(gold, (side * 13, 94, -52), (side * 18, 94, -52), 5.5, sides=12, bevel=1)
    m.block(steel, (0, 84, -52), (30, 7, 34), 2)
    m.block(edge, (0, 88.5, -52), (16, 6, 8), 1.2)

    p.block(ink, (0, 82.2, 60), (8, 1.6, 118), 0.4)
    p.block(ink, (22.6, 60, 74), (1.6, 19, 66), 0.6)
    p.block(bright, (22.9, 60, 66), (1.8, 14, 46), 0.6)
    for side in (-1, 1):
        p.block(gold, (side * 22.6, 34, -8), (1.6, 3, 108), 0.6)
        p.block(gold, (side * 22.6, 76, -8), (1.6, 2.4, 108), 0.6)
        p.lathe([(0, 0, gold), (0, 9, gold), (1.2, 8, gold), (1.2, 0, gold)], sides=16, along=((side * 22.4, 55, -36), (side * 24.4, 55, -36)))
        p.block(oldGold, (side * 23.6, 55, -36), (1.8, 8, 8), 0.4, (45, 0, 0))
        for z in (-54, 34): screw(p, side * 23, 26, z, 3.6)
        screw(p, side * 23, 26, 178, 3.6)
    p.rod(steel, (-22, 14, -20), (-27, 14, -20), 7, sides=12)
    p.plate(bright, [(-24, 11), (-2, 11), (2, 14), (-2, 17), (-24, 17)], 2.4, 0.8, x=-27)
    p.rod(steel, (-22, 14, 28), (-26, 14, 28), 5.5, sides=12)

    p.block(ink, (0, 19.4, 118), (31, 2.6, 46), 0.5)
    for z in (90, 146): p.block(steel, (0, 15, z), (46, 14, 5), 1.6)

    guard(p, steel, 22, 88, -40, 0)
    trigger(p, gold, 52, 2)
    wooden = grained(wood, grain, glow, 16)
    body(p, [(10, -2, 21, 15), (0, -3, 20, 17), (-14, -5, 18.5, 18.4), (-30, -8, 19, 18), (-44, -13, 18, 18.4), (-60, -19, 18, 18), (-76, -26, 18.5, 18.4), (-92, -33, 20, 19), (-104, -39, 21, 19.4), (-110, -41, 17, 16)], 16, 2.7, wooden, 'y')
    body(p, [(-107, -40.4, 21, 19), (-111, -42, 21, 19), (-113.4, -42.8, 18.6, 16.6)], 16, 2.7, lambda r, i: gold if r < 2 else oldGold, 'y')
    for side in (-1, 1):
        screw(p, side * 17.6, -22, -6, 3.8)
        screw(p, side * 17.8, -86, -30, 3.8)

    body(p, [(-60, 23, 21, 15), (-74, 22, 22, 17.6), (-100, 13, 20, 18), (-140, 2, 20, 18), (-190, -12, 25, 19), (-250, -25, 34, 20.4), (-310, -36, 43, 21), (-352, -44, 49, 20.6), (-360, -45, 48, 19)], 16, 2.8, wooden, 'z')
    p.lathe([(0, 0, steel), (0, 19.8, steel), (2, 21, edge), (12, 21, edge), (14, 19.8, steel), (14, 0, steel)], (0, 22), 16, along=((0, 23, -78), (0, 23, -64)))
    plate = [(-360, -44, 49, 21), (-364, -45, 51, 22), (-371, -45, 50, 21), (-374, -45, 46, 18)]
    body(p, plate, 16, 2.8, lambda r, i: gold if r in (1, 2) else oldGold, 'z')
    for side in (-1, 1):
        p.lathe([(0, 0, gold), (0, 12, gold), (1.4, 10.6, oldGold), (1.4, 0, oldGold)], sides=18, along=((side * 19.4, -26, -272), (side * 21.8, -26, -272)))
        p.lathe([(0, 0, gold), (0, 5, gold), (1, 4, gold), (1, 0, gold)], sides=12, along=((side * 21.4, -26, -272), (side * 22.6, -26, -272)))
    p.sweep(steel, spline([(-10, -72, -300), (-20, -88, -300), (0, -94, -300), (20, -88, -300), (10, -72, -300)], 4), 2.4, sides=6, up=(0, 0, 1))

    p.block(steel, (0, 28, 262), (26, 9, 96), 3)
    body(p, [(24, 262, 27, 15), (14, 262, 29, 18), (4, 261, 22, 17), (-8, 259, 18.5, 17), (-22, 257, 20, 18), (-36, 255, 18, 17), (-50, 253, 20, 18), (-64, 252, 18.4, 17.4), (-78, 251, 20.5, 18.6), (-88, 251, 17, 15.6)], 16, 2.6, wooden, 'y')
    p.rod(gold, (0, -86, 251), (0, -91, 251), 9, sides=14)
    for side in (-1, 1): screw(p, side * 17, 14, 262, 3.6)

    made = [p.finish(), m.finish()]
    d = Peca('Tambor', (0, 20, 118))
    with d.under(Matrix.Translation((0, -50, 0))):
        front, back, r = 142, 94, 66
        d.lathe([(back, 0, steel), (back, 14, steel), (back, 18, edge), (back, 50, steel), (back - 1.6, 53, edge), (back - 1.6, r - 4, steel), (back + 2, r, edge), (back + 8, r, steel), (back + 9.5, r - 2.4, deep), (front - 9.5, r - 2.4, deep), (front - 8, r, steel), (front - 2, r, edge), (front + 1.6, r - 4, steel), (front + 1.6, 53, steel), (front, 50, edge), (front, 18, steel), (front, 14, edge), (front, 0, edge)], sides=36)
        for i in range(12):
            with d.under(spin(0, 0, 15 + i * 30)): d.block(edge, (0, r - 1.4, 118), (4.4, 3.2, 29), 1)
        for side, z in ((-1, back), (1, front)):
            for i in range(8):
                with d.under(spin(0, 0, i * 45 + 22.5)): d.block(edge, (0, 35, z), (5, 26, 2.6), 1)
            d.lathe([(z - 3.4, 0, gold), (z - 3.4, 11, gold), (z - 2, 13, gold), (z + 2, 13, gold), (z + 3.4, 11, gold), (z + 3.4, 0, gold)], sides=18)
        d.block(bright, (0, 0, back - 6), (34, 7, 5), 2, (0, 0, 28))
        d.rod(bright, (0, 0, back - 9), (0, 0, back), 6.4, sides=12)
    d.block(steel, (0, 17, 118), (29, 26, 43), 3)
    d.block(edge, (0, 6, 118), (42, 7, 45), 2)
    d.block(ink, (0, 30.2, 118), (14, 1, 34), 0.3)
    made.append(d.finish())
    b = Peca('Balas', (0, 20, 118))
    for x, y in ((0, 33), (-7, 29.6), (7, 29.6)): cartridge(b, x, y, 101, 122, 134, 5.6)
    made.append(b.finish())
    k = Peca('Ferrolho', (0, 84, 66))
    k.block(steel, (0, 84, 66), (15, 6, 34), 1.6)
    for side in (-1, 1): k.lathe([(0, 0, edge), (0, 8.4, edge), (1.4, 9.6, bright), (6, 9.6, bright), (7.4, 8.4, edge), (7.4, 0, edge)], sides=16, along=((side * 3, 91, 66), (side * 10.4, 91, 66)))
    k.block(steel, (0, 87, 66), (8, 5, 13), 1)
    made.append(k.finish())
    return made, 'metralhadora_tambor', (0, 10, 30), 840, (155, -170, 300), line


def sawed():
    reset()
    bore, line = 46, 92
    p = Peca('Corpo')
    p.loft(shade, [(-46, 12, 48, 17), (-30, 2, 62, 24), (-14, -1, 68, 29), (12, -2, 71, 33.4), (59, -2, 71, 34.6)], 9, bright)
    p.loft(shade, [(56, -2, 25, 34.6), (100, -1, 25, 34.6), (116, 4, 24, 33), (124, 10, 22, 30)], 6, bright)
    p.block(ink, (0, 25.6, 84), (54, 1.6, 40), 0.3)
    for side in (-1, 1):
        x = side * 34.8
        p.plate(steel, [(-4, 12), (6, 5), (44, 5), (54, 12), (54, 48), (44, 57), (8, 57), (-4, 48)], 1.4, 0.8, x=side * 34.2, edge=edge)
        for i, (z, y, a) in enumerate(((12, 40, 25), (24, 45, -20), (36, 43, 30), (44, 32, 70), (36, 20, -30), (24, 16, 20), (12, 22, -35), (8, 31, 80))):
            p.block(gold, (x + side * 0.9, y, z), (1.2, 2.6, 9), 0.5, (a, 0, 0))
        p.lathe([(0, 0, gold), (0, 6.4, gold), (1.2, 5.4, gold), (1.2, 0, gold)], sides=14, along=((x + side * 0.4, 31, 25), (x + side * 2, 31, 25)))
        p.rod(steel, (side * 33, 14, 98), (side * 37, 14, 98), 8, sides=14)
        screw(p, side * 37, 14, 98, 5, gold)
        hx = side * 18
        p.sweep(edge, spline([(hx, 52, -2), (hx, 66, -12), (hx, 82, -16), (hx + side * 1, 90, -30)], 4), [6.4, 6, 5, 4], sides=8)
        p.block(edge, (hx, 90, -31), (12, 6, 14), 2, (-22, 0, 0))
        p.rod(steel, (side * 10, 55, -2), (side * 27, 55, -2), 8, sides=14)
        p.rod(oldGold, (hx, 62, 8), (hx, 74, 8), 4.4, sides=10)
    p.sweep(steel, spline([(0, 66, 10), (0, 71, -4), (4, 69, -26), (9, 63, -42)], 4), [6, 5.4, 4.6, 5.6], sides=8, flat=0.7)
    guard(p, steel, 16, 90, -39, 0, 6.4)
    trigger(p, gold, 44, 2)
    trigger(p, gold, 62, 2, 24)
    wooden = grained(wood, grain, glow, 16)
    body(p, [(56, -27, 12, 11), (50, -31, 19, 15.4), (36, -32, 24, 18), (20, -26, 25.6, 18.6), (4, -20, 23.4, 18.4), (-10, -20, 20.6, 18.6), (-26, -24, 19, 18.6), (-42, -32, 19.6, 18.8), (-58, -42, 20.6, 19), (-74, -53, 21.6, 19.2), (-90, -64, 23, 19.4)], 16, 2.7, wooden, 'y')
    body(p, [(-89, -63.4, 22.4, 18.8), (-94, -67, 23, 18.6)], 16, 2.7, lambda r, i: 'LogEnd', 'y')
    p.sweep(edge, spline([(0, 63, -26), (0, 58, -44), (0, 44, -57), (0, 28, -57), (0, 14, -51)], 4), [7, 6.4, 6, 5.4, 4], sides=8, flat=0.6)
    for i in range(5):
        y = -16 - i * 9
        body(p, [(y + 4.6, -19.5 - i * 3.4, 20.6, 19.4), (y + 3.4, -20 - i * 3.6, 21.6, 20.4), (y - 3.4, -22 - i * 4.4, 21.6, 20.4), (y - 4.6, -22.5 - i * 4.6, 20.6, 19.4)], 16, 2.7, lambda r, i: 'CharLeatherDark' if i % 5 else 'Leather', 'y')
    p.rod(gold, (18, -78, -56), (20.6, -78, -56), 6, sides=14)
    p.rod(gold, (-18, -78, -56), (-20.6, -78, -56), 6, sides=14)
    made = [p.finish()]
    b = Peca('Canos', (0, 14, 98))
    b.loft(steel, [(61, 27, 68, 34.6), (104, 27, 68, 34.6), (122, 31, 63, 31)], 7, edge)
    for side in (-1, 1):
        x = side * 19.6
        b.lathe([(60.2, 11.6, ink), (60.2, 17, steel), (100, 18.6, steel), (106, 19.4, edge), (150, 18.6, deep), (320, 17, steel), (346, 17, steel), (347, 16.4, bright), (347, 12.2, bright), (300, 11.8, ink), (300, 0, ink)], (x, bore), 20)
        b.lathe([(60.4, 0, ink), (60.4, 12, ink), (59.8, 12, ink), (59.8, 0, ink)], (x, bore), 16)
    b.block(steel, (0, 60, 210), (10, 9, 262), 2)
    b.block(edge, (0, 65.4, 210), (6, 2.6, 262), 0.8)
    b.block(steel, (0, 33, 236), (9, 9, 210), 2)
    b.rod(steel, (0, 64, 330), (0, 74, 330), 3.4, sides=10)
    b.gem(['Marble'], (0, line - 14, 330), 4.4, 4.4, 4.4, sides=10, waist=1.6)
    body(b, [(126, 25, 14, 27), (138, 21, 20, 31), (170, 19, 21, 32), (210, 20, 20.4, 31), (240, 23, 18, 28), (254, 28, 12, 22), (260, 30, 7, 15)], 16, 2.8, wooden, 'z')
    b.block(gold, (0, 9, 246), (9, 6, 18), 2)
    for side in (-1, 1):
        screw(b, side * 31.4, 20, 186, 4)
        for i in range(6): b.block(grain, (side * 31.6, 16, 152 + i * 9), (1.2, 16, 1.8), 0.4, (30, 0, 0))
    b.block(ink, (0, 47, 346.2), (10, 6, 1), 0.2)
    made.append(b.finish())
    for n, side in enumerate((-1, 1)):
        x = side * 19.6
        s = Peca('Cartucho%d' % (n + 1), (0, 14, 98))
        s.lathe([(58.4, 0, oldGold), (58.4, 4, oldGold), (57.8, 4, oldGold), (57.8, 12.6, gold), (60.4, 12.6, gold), (60.8, 11.4, gold), (74, 11.4, gold), (74, 11, 'BossReserved04'), (118, 11, 'BossReserved04'), (122, 8.6, 'ClothRed'), (121, 0, 'ClothRed')], (x, bore), 14)
        made.append(s.finish())
    return made, 'escopeta_serrada', (0, 0, 130), 560, (170, -175, 320), line


def revolver():
    reset()
    line = 99
    p, m = Peca('Corpo'), Peca('Miras')
    p.loft(chrome, [(-50, 26, 46, 12), (-37, 4, 65, 17), (-18, 0, 76, 20), (-3, 1, 78, 19.4)], 8, shine)
    p.loft(chrome, [(-34, 1, 24, 15), (0, -5, 13, 17), (74, -4, 11, 16.6), (94, 6, 28, 13.6)], 5, shine)
    p.loft(chrome, [(-24, 67, 77, 13), (0, 71, 82, 15), (76, 71, 82, 15), (96, 62, 78, 12.6)], 5, shine)
    p.loft(chrome, [(73.6, 8, 78, 17.6), (86, 8, 79, 18.6), (102, 16, 74, 15.6)], 7, shine)
    for side in (-1, 1):
        p.block(shade, (side * 19.6, 30, -21), (1.6, 44, 24), 0.8)
        screw(p, side * 20.6, 14, -18, 3.2, gold)
        screw(p, side * 20.6, 48, -24, 3.2, gold)
        for turn in (1, -1):
            curl = [(side * 20.5, 31 + turn * math.sin(a) * (9 - a * 1.1), -21 + turn * math.cos(a) * (9 - a * 1.1) * 0.9) for a in [k * 0.5 for k in range(10)]]
            p.sweep(gold, curl, [0.5, 1.1, 1.2, 0.9], sides=4, up=(1, 0, 0))
            p.sweep(gold, [(side * 18.7, 43 + turn * (4 + k * 5), 88 + math.sin(k * 1.5) * 4.4) for k in range(6)], [1.3, 1.1, 0.5], sides=4, up=(1, 0, 0))
    p.block(shade, (-21, 40, -14), (5, 14, 22), 1.8)
    for i in range(4): p.block(ink, (-23.7, 40, -21 + i * 4.4), (0.8, 11, 1.4), 0.2)
    guard(p, chrome, 12, 78, -38, -1, 6)
    trigger(p, gold, 44, 2, 28)
    p.sweep(shade, spline([(0, 46, -26), (0, 64, -38), (0, 76, -52), (0, 79, -68)], 4), [7, 6.4, 5.4, 6], sides=10)
    p.block(shade, (0, 81, -66), (17, 5, 17), 1.6, (-8, 0, 0))
    for i in range(4): p.block(ink, (0, 84.4, -71 + i * 4.2), (14, 1, 1.5), 0.2, (-8, 0, 0))

    pearl = lambda r, i: ('Marble', 'Marble', 'LabWhite', 'Marble', 'CharTeeth', 'Marble', 'PlasterWhite', 'Marble')[(i + r // 2 * 3) % 8]
    path = [(18, -16, 26, 11), (8, -14, 26, 15.6), (-6, -13, 25.4, 18), (-22, -13, 22.6, 18.8), (-40, -18, 21, 18.4), (-58, -28, 21.6, 18.6), (-76, -40, 23, 19.2), (-92, -51, 24, 19), (-102, -57, 22, 17), (-107, -59, 17, 12)]
    body(p, path, 18, 2.4, pearl, 'y')
    strap = [(y, z, d + 0.9, 8) for y, z, d, _ in path]
    body(p, strap, 12, 4, lambda r, i: chrome, 'y')
    body(p, [(-103, -58, 23.6, 18.4), (-107, -60, 23.4, 18.4), (-110, -61.4, 19, 14)], 18, 2.4, lambda r, i: gold if r < 2 else oldGold, 'y')
    for side in (-1, 1):
        p.lathe([(0, 0, gold), (0, 8.6, gold), (1.4, 7.4, gold), (1.4, 5.8, oldGold), (0.9, 5.4, oldGold), (0.9, 0, oldGold)], sides=18, along=((side * 17.8, -14, -14), (side * 20.2, -14, -14)))
        p.block(gold, (side * 19.6, -14, -14), (1.4, 4.4, 4.4), 0.4, (45, 0, 0))
        screw(p, side * 18.6, -66, -33, 3.6, gold)

    mirror = lambda r, i: ('SteelGrayDark', shade, chrome, shine, shine, chrome, shine, chrome, shade, 'SteelGrayDark', shade, chrome)[min(i, 23 - i) if i < 12 else 0 if i == 23 else 9 if i == 12 else 10 if i < 15 or i > 20 else 11]
    body(p, [(92, 57, 17, 17), (98, 57, 18.4, 18.4), (326, 57, 16.4, 16.4)], 24, 2, mirror, 'z')
    p.lathe([(325, 0, chrome), (325, 16.4, chrome), (332, 16.4, shine), (336, 14.4, shine), (336, 8.4, shade), (327, 7.8, ink), (327, 0, ink)], (0, 57), 24)
    p.loft(chrome, [(90, 18, 50, 11.6), (112, 20, 50, 12), (286, 22, 50, 12), (312, 32, 50, 10.6), (322, 42, 50, 8)], 5, shine)
    p.block(ink, (0, 30.5, 200), (24.8, 4, 150), 1.6)
    p.loft(chrome, [(84, 70, 83, 9), (108, 78, 84, 7), (330, 77, 84, 7), (334, 74, 80, 6)], 2, shine)
    for i in range(7): p.block(ink, (0, 75.6, 128 + i * 28), (14.6, 5, 17), 1.2)
    p.lathe([(104, 17.4, gold), (104, 19.6, gold), (106, 20.2, gold), (110, 20.2, gold), (112, 19.6, gold), (112, 17.4, gold), (104, 17.4, gold)], (0, 57), 20)
    p.lathe([(322, 16, gold), (322, 17.6, gold), (324, 18, gold), (328, 18, gold), (330, 17.6, gold), (330, 16, gold), (322, 16, gold)], (0, 57), 20)
    m.plate(ink, [(286, 82), (324, 82), (321, line), (314, line)], 1.9, 0.5)
    m.plate('Red', [(302, 90), (312, 90), (314.6, line + 0.1), (311, line + 0.1)], 2.2, 0.4)
    m.block(shade, (0, 85, -8), (22, 7, 26), 1.8)
    for side in (-1, 1):
        m.block(shade, (side * 6.6, 93.4, -12), (7.2, 11.4, 8), 1.2)
        m.rod('Marble', (side * 6.6, 94.6, -16.4), (side * 6.6, 94.6, -15.7), 1.7, sides=8, bevel=0.2)
    made = [p.finish(), m.finish()]

    d = Peca('Tambor', (-18, 10, 36))
    rows = [(-1, 27, 0), (0.4, 32, 0), (22, 32.4, 0), (30, 32.4, 0.72), (36, 32.4, 1), (66, 32.4, 1), (70, 30, 1)]
    bm = bmesh.new()
    rings = []
    for z, radius, flute in rows:
        ring = []
        for i in range(48):
            a = (i + 0.5) / 48 * math.tau
            local = abs(((i + 0.5) / 8 + 0.5) % 1 - 0.5) * 2
            cut = max(0, 1 - (local / 0.62) ** 2) * 6.2 * flute
            ring.append(bm.verts.new((math.cos(a) * (radius - cut), 40 + math.sin(a) * (radius - cut), z)))
        rings.append(ring)
    for r in range(1, len(rings)):
        for i in range(48):
            local = abs(((i + 0.5) / 8 + 0.5) % 1 - 0.5) * 2
            bm.faces.new((rings[r - 1][i], rings[r - 1][(i + 1) % 48], rings[r][(i + 1) % 48], rings[r][i])).material_index = d.color('SteelGrayDark' if r > 3 and local < 0.36 else shade if r > 2 and local < 0.62 else shine if r in (1, 6) else chrome)
    bm.faces.new(rings[0]).material_index = d.color(chrome)
    bm.faces.new(rings[-1]).material_index = d.color(shade)
    d.merge(bm)
    d.ring(gold, (0, 40, 14), (0, 0, 1), 33.4, 31, 4, 36, 0.8)
    spots = [(19 * math.sin((i + 0.5) * math.pi / 3), 40 + 19 * math.cos((i + 0.5) * math.pi / 3)) for i in range(6)]
    for x, y in spots:
        d.lathe([(-1.7, 0, ink), (-1.7, 8.8, ink), (-0.8, 8.8, ink), (-0.8, 0, ink)], (x, y), 14)
        d.lathe([(69.6, 0, ink), (69.6, 7.4, ink), (70.5, 7.4, ink), (70.5, 0, ink)], (x, y), 12)
    d.lathe([(-4, 0, gold), (-4, 6, gold), (-3, 7, gold), (-0.5, 7, gold), (-0.5, 0, gold)], (0, 40), 12)
    d.rod(shade, (0, 40, 70), (0, 40, 74), 9, sides=14)
    d.rod(chrome, (-11, 29, 64), (-11, 29, 188), 4.6, sides=12)
    d.plate(chrome, [(68, 14), (74, 14), (74, 42), (68, 42)], 7, 1.6, x=-9)
    d.rod(shade, (-18, 10, 40), (-18, 10, 74), 5.4, sides=12)
    d.rod(chrome, (-18, 10, 71), (-9, 30, 71), 5, sides=10)
    d.rod(shine, (-11, 29, 168), (-11, 29, 190), 6.8, sides=14)
    made.append(d.finish())
    for i, (x, y) in enumerate(spots):
        b = Peca('Bala%d' % (i + 1), (-18, 10, 36))
        b.lathe([(-3.4, 0, oldGold), (-3.4, 3, oldGold), (-3.4, 8.8, gold), (-1.9, 8.8, gold), (-1.9, 7.8, gold), (26, 7.6, gold), (26, 0, 'CopperWorn')], (x, y), 12)
        made.append(b.finish())
    b = Peca('Avulsa', (-18, 10, 36))
    cartridge(b, spots[0][0], spots[0][1], -3.4, 26, 42, 7.7)
    made.append(b.finish())
    return made, 'revolver_cromado', (0, 5, 130), 520, (150, -160, 325), line


def knuckle(name, side):
    p = Peca(name, smooth=40)
    x = 3 * side
    spots = [-30.6, -10.2, 10.2, 30.6]
    front = [(34, 49), (45, 47), (53, 40.5), (59.5, 35), (61, 30.6), (59.5, 26), (56, 20.4), (61.5, 14), (63, 10.2), (61.5, 6), (57, 0), (61.5, -6), (63, -10.2), (61.5, -14), (56, -20.4), (59.5, -26), (61, -30.6), (59.5, -35), (53, -40.5), (45, -47), (34, -49)]
    back = [(22, -44), (12, -31), (2, -26), (-6, -29), (-13, -27), (-15, -20), (-12, -10), (-11, 0), (-12, 10), (-15, 20), (-13, 27), (-6, 29), (2, 26), (12, 31), (22, 44)]
    outline = front + back
    holes = [[(38 + math.cos(math.tau * i / 12) * 9.2, y + math.sin(math.tau * i / 12) * 8.6) for i in range(12)] for y in spots]
    holes.append([(16 + math.cos(a) * 9.5, math.sin(a) * 17) for a in [math.tau * i / 12 for i in range(12)]])
    half, cut = 5.6, 1.5
    bm = bmesh.new()
    loops = [outline] + holes
    centers = []
    for loop in loops:
        n = len(loop)
        area = sum(loop[i][0] * loop[(i + 1) % n][1] - loop[(i + 1) % n][0] * loop[i][1] for i in range(n))
        centers.append(1 if area > 0 else -1)

    def inset(k, amount):
        loop, n, out = loops[k], len(loops[k]), []
        for i in range(n):
            a, b, c = (Vector(loop[(i + d) % n]) for d in (-1, 0, 1))
            u, v = (b - a).normalized(), (c - b).normalized()
            normal = Vector((-(u + v).y, (u + v).x)).normalized() * centers[k] * (1 if k == 0 else -1)
            out.append(b + normal * amount / max(0.6, normal.dot(Vector((-u.y, u.x)) * centers[k] * (1 if k == 0 else -1))))
        return out

    for k in range(len(loops)):
        tight, wide = inset(k, cut), [Vector(q) for q in loops[k]]
        layers = [[bm.verts.new((level, q[1], q[0])) for q in line] for level, line in ((-half, tight), (-half + cut, wide), (half - cut, wide), (half, tight))]
        n = len(wide)
        for a in range(3):
            for i in range(n):
                bm.faces.new((layers[a][i], layers[a][(i + 1) % n], layers[a + 1][(i + 1) % n], layers[a + 1][i])).material_index = p.color(gold if a != 1 else 'AgedGold')
        loops[k] = (loops[k], layers[0], layers[3])
    from mathutils.geometry import tessellate_polygon
    for level in (1, 2):
        verts = [v for loop in loops for v in loop[level]]
        flat = [[Vector((v.co.z, v.co.y, 0)) for v in loop[level]] for loop in loops]
        for tri in tessellate_polygon(flat): bm.faces.new([verts[i] for i in tri]).material_index = p.color(gold)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bmesh.ops.transform(bm, matrix=Matrix.Translation((x, 0, 0)), verts=bm.verts)
    p.merge(bm)
    for y in spots:
        p.rod(oldGold, (x, y, 57), (x, y, 65.4 if abs(y) < 20 else 63.4), 3.6, sides=10, tip=2.2, bevel=0.8)
    for s in (-1, 1):
        p.lathe([(0, 0, oldGold), (0, 4.6, oldGold), (0.9, 3.8, gold), (0.9, 0, gold)], sides=14, along=((x + s * (half - 0.4), 0, -3.4), (x + s * (half + 0.6), 0, -3.4)))
        for y in (-17, 17): p.block(oldGold, (x + s * half, y, 1), (0.9, 5.6, 5.6), 0.3, (45, 0, 0))
    return p.finish()


def knuckles():
    reset()
    made = [knuckle('Direita', 1), knuckle('Esquerda', -1)]
    return made, 'soqueira', (0, 0, 24), 210, None, 0


def pose(made, names, turn=None, pivot=(0, 0, 0), shift=(0, 0, 0)):
    old = {}
    for obj in made:
        if obj.name not in names: continue
        old[obj] = obj.matrix_world.copy()
        about = flip @ (Vector(pivot) * 0.001)
        move = flip @ (Vector(shift) * 0.001)
        spun = flip @ turn @ flip.inverted() if turn else Matrix.Identity(4)
        obj.matrix_world = Matrix.Translation(about + move) @ spun @ Matrix.Translation(-about) @ obj.matrix_world
    return old


def reloads(name, made, line, relief):
    base = os.path.join(root, 'shots', 'modelos', name + '_').replace(os.sep, '/')
    shoot(base + '7mira.png', (0, line, -relief), (0, line, 1000), fov=58)
    if name == 'metralhadora_tambor': old = pose(made, ('Tambor', 'Balas'), shift=(-12, -100, 0))
    elif name == 'escopeta_serrada': old = pose(made, ('Canos', 'Cartucho1', 'Cartucho2'), spin(44), (0, 14, 98))
    else: old = pose(made, ['Tambor'] + ['Bala%d' % i for i in range(1, 7)], spin(0, 0, 98), (-18, 10, 36))
    if name == 'escopeta_serrada': old.update({k: v for k, v in pose(made, ('Cartucho1',), shift=(0, 30, -50)).items() if k not in old})
    shoot(base + '8aberta.png', (-420, 330, -430), (0, 20, 90), fov=40)
    shoot(base + '9aberta.png', (-560, 60, 330), (0, 10, 90), fov=40)
    for obj, matrix in old.items(): obj.matrix_world = matrix


makers = {'metralhadora_tambor': thompson, 'escopeta_serrada': sawed, 'revolver_cromado': revolver, 'soqueira': knuckles}
asked = [a for a in sys.argv[sys.argv.index('--') + 1:] if a in makers] if '--' in sys.argv else []
for name in asked or makers:
    made, name, middle, reach, hip, line = makers[name]()
    triangles(made)
    if '--fotos' in sys.argv:
        for obj in made: obj.hide_render = obj.name in ('Avulsa', 'Esquerda')
        aim = (('6mira', (0, line, -300), (0, line, 800), 40),) if hip else ()
        album('modelos', name, middle, reach, hip=hip, extra=aim)
        if hip: reloads(name, made, line, {'metralhadora_tambor': 310}.get(name, 330))
        for obj in made: obj.hide_render = False
    export('ARSENAL/' + name)
