import random, sys
from JAQUETAS_kit import *
from TRAJE_foto import *
from TRAJE_manga import view_spot, view_elbow, view_wrist, shrink, arm_end

wing = [(0.1, 0.35), (0.35, 0.62), (0.7, 0.74), (1.08, 0.7), (0.93, 0.52), (1.01, 0.43), (0.82, 0.31), (0.87, 0.2), (0.64, 0.13), (0.66, 0.0), (0.42, -0.02), (0.36, -0.17), (0.12, -0.1)]
bolt = [(0.1, 0.85), (-0.22, 0.02), (-0.03, 0.06), (-0.12, -0.75), (0.24, 0.2), (0.05, 0.16)]


def bend(low, amp=0.0045, cuff=0.0, end=None):
    ripple = lerps([5, 6.7, 7.5, 8.3, 9.4, 10.4], [0, 1, -0.7, 1, -0.3, 0])
    lift = lambda a, r: low + amp * 1.4 * ripple(r) * (0.7 + 0.3 * math.cos(math.radians(a))) + 0.004 * bell(r, 1.5, 2.2) + cuff * float(smooth(8.5, 10.6, r))
    return lift if end is None else lambda a, r: mix(lift(a, r), 0.012, float(smooth(end - 0.3, end + 0.35, r)))


short_arm = [0, 1, 2.4, 4.6, 6.7, 7.5, 8.3, 9.9, 11.3]


def epaulet(t, side, slot, half=0.021, stud='metalLight', low=1.352, end=1.5):
    spots = [t.T(side * 88, y, 0.006) for y in (low, 1.34)] + [t.arms[side](90, r, 0.006) for r in (0.0, 0.7, end)]
    t.ribbon([p for p, _, _ in spots], [n for _, n, _ in spots], [half * 0.8, half * 0.95, half, half, half], slot, [w for _, _, w in spots], 0.007)
    if stud: t.stamp(t.arms[side], 90, end - 0.35, circle(7, 0.0075), 0.013, stud, dome=0.003, sink=0.006)


def yoke_line(t, y, wave, slot=dark, half=0.0028, reach=42, steps=12): t.strap(t.T, [(u, y + wave * math.cos(math.radians((u - 180) * 4))) for u in np.linspace(180 - reach, 180 + reach, 9)], half, 0.0034, slot, steps, sink=-0.003, round_=0.7)


def edge_facing(t, way, y0, y1, half, lift, slot, steps=8, inset=None): t.strap(t.T, front_line(t, way, y0, y1, half * 0.9 if inset is None else inset, steps + 1), half, lift, slot, steps, sink=-0.004)


def armhole(t, side, slot=dark, r=0.85, lift=0.0045, sides=16): t.band(t.arms[side], r + 0.14, r - 0.14, max(lift, 0.0045), slot, sides, profile=wedge)


def couro():
    t = Corte(lambda u, y: 0.022 + 0.006 * bell(y, 1.19, 0.08) + 0.003 * bell(y, 0.94, 0.03) + 0.006 * bell(near(u), 14, 9) * (1 - smooth(1.2, 1.3, y)) - tucked(y, 0.9, 0.012, 0.018), lerps([0.88, 1.0, 1.1, 1.2, 1.3, 1.36], [0.064, 0.054, 0.052, 0.062, 0.084, 0.096]))
    red, steel, deep = 'outfitCrimson', 'metalLight', 'metalDark'
    t.shell([0.9, 0.921, 0.96, 1.03, 1.1, 1.16], lining=red, arm_lift=bend(0.021, 0.005), edge_slot=dark, line_to=0.0)
    hem_band(t, 0.88, 0.925, 0.033, dark, n=22, ribs=0, lining=red, inner=0.016)
    for way in (-1, 1):
        g = t.gap
        t.flap(way, [(y, g(y) - 0.006, g(y) + w) for y, w in ((1.0, 0.004), (1.07, 0.036), (1.15, 0.066), (1.213, 0.088), (1.232, 0.092), (1.243, 0.058), (1.3, 0.05), (1.345, 0.045))], 2, lambda s, y: 0.013 - 0.004 * s, trim, -0.004)
        for y, x in ((1.205, 0.07), (1.325, 0.034)): t.stamp(t.T, way * t.ux(g(y) + x, y), y, circle(6, 0.0065), 0.016, steel, dome=0.002, sink=0.008)
        epaulet(t, way, main)
        arm = t.arms[way]
        armhole(t, way)
        t.strap(arm, [(140, 12.1), (140, 10.4), (138, 9.0)], 0.005, 0.005, lambda i, k: steel if k == 1 and int(i * 10) % 2 == 0 else deep, 8)
        t.band(arm, 12.27, 11.85, 0.004, dark, 14, profile=thin)
        t.panel(arm, lambda r: 124, lambda r: 236, 9.0, 6.3, 4, 5, 0.0065, lambda a, b: trim if int(b * 5) % 2 == 0 else dark)
        path = [(way * t.ux(x, y), y) for x, y in ((0.108, 1.055), (0.135, 1.015), (0.155, 0.965))]
        t.strap(t.T, path, 0.0095, 0.003, dark, 3)
        t.strap(t.T, path, 0.0045, 0.006, lambda i, k: steel if k == 1 and int(i * 8) % 2 == 0 else deep, 8)
        puller(t, t.T, path[0][0], 1.05, steel)
        seam(t, t.T, [(way * 156, 0.935), (way * 150, 1.05), (way * 145, 1.17), (way * 140, 1.262)], dark, 0.003, steps=5)
    t.strap(t.T, [(-t.ux(0.13, 1.2), 1.205), (-t.ux(0.15, 1.18), 1.18), (-t.ux(0.17, 1.15), 1.15)], 0.0045, 0.004, lambda i, k: steel if k == 1 and int(i * 6) % 2 == 0 else deep, 6)
    buckle(t, t.bare(t.T), t.ux(0.098, 0.9), 0.902, 0.025, 0.025, steel, 0.042, dark)
    t.strap(t.bare(t.T), [(t.ux(x, 0.9), y) for x, y in ((0.1, 0.902), (0.075, 0.902), (0.045, 0.896), (0.02, 0.88))], 0.0145, 0.038, dark, 5, sink=0.026)
    fold_collar(t, 38, [(0, 43, 1.268), (0.09, 52, 1.27), (0.2, 64, 1.302), (0.33, 82, 1.337), (0.44, 98, 1.338), (0.62, 130, 1.3), (1, 180, 1.29)], 1.39, trim, dark, 8)
    yoke_line(t, 1.262, 0.014)
    for x in (1, -1): emblem(t, t.T, 180, 1.095, [(wing, 'outfitSuit', 0.007)], 0.17, flip=x, limit=0.08)
    emblem(t, t.T, 180, 1.115, [(bolt, 'outfitGold', 0.0135)], 0.14, limit=0.2)
    return t


def jeans():
    t = Corte(lambda u, y: 0.022 + 0.004 * bell(y, 1.2, 0.08) + 0.007 * bell(near(u), 16, 9) * (1 - smooth(1.2, 1.3, y)) - tucked(y, 0.9, 0.012, 0.018), lerps([0.88, 1.0, 1.1, 1.2, 1.3, 1.36], [0.068, 0.056, 0.05, 0.05, 0.066, 0.08]))
    fleece, stitch, brass = 'fur', 'outfitGold', 'brass'
    t.shell([0.9, 0.921, 0.96, 1.03, 1.1, 1.16], lining=fleece, arm_lift=bend(0.021, 0.005, 0, 11.2), arm=short_arm[:-1] + [11.5], edge_slot=fleece, line_to=0.0)
    hem_band(t, 0.876, 0.922, 0.03, dark, n=20, ribs=0, lining=fleece, inner=0.015)
    for way in (-1, 1):
        edge_facing(t, way, 0.925, 1.33, 0.013, 0.005, trim, 6)
        for y in (0.955, 1.03, 1.105, 1.18, 1.255): t.stamp(t.T, way * t.ux(t.gap(y) + 0.013, y), y, circle(6, 0.0078), 0.0085, brass, dome=0.002, rigid=True, wall=False)
        x = 0.122
        pocket(t, t.T, way * t.ux(x, 1.17), 1.17, 0.036, 0.042, main, dark, brass, 0.006, point=1.0, flap_h=0.75)
        for a, b in ((0.094, 0.082), (0.15, 0.162)): seam(t, t.T, [(way * t.ux(a, 1.125), 1.125), (way * t.ux(mix(a, b, 0.5), 1.03), 1.03), (way * t.ux(b, 0.94), 0.94)], stitch, 0.0019, 0.0022, 4)
        t.strap(t.T, [(way * t.ux(q, y), y) for q, y in ((0.105, 1.02), (0.122, 0.985), (0.13, 0.955))], 0.0085, 0.004, trim, 3)
        arm = t.arms[way]
        armhole(t, way, dark)
        cuff_band(t, way, 11.0, 12.45, 0.034, fleece, 14, 0.0035, 0.011, fleece)
        seam(t, arm, [(180, 1.4), (180, 4), (180, 7), (180, 10.6)], stitch, 0.0022, 0.0055, 7)
    low = [(0, 22, 1.27), (0.07, 34, 1.262), (0.2, 58, 1.3), (0.34, 80, 1.337), (0.45, 98, 1.338), (0.65, 130, 1.295), (1, 180, 1.28)]
    fold_collar(t, 24, low, 1.392, fleece, fleece, 8, 0.012, 0.0, 0.0022, roll=0.014)
    yoke_line(t, 1.236, -0.012, stitch, 0.0021)
    for way in (-1, 1):
        seam(t, t.T, [(way * 146, 1.215), (way * 154, 1.07), (way * 162, 0.94)], stitch, 0.0021, steps=5)
        t.stamp(t.bare(t.T), way * 146, 0.899, box(0.028, 0.0095, 6, 8), 0.036, main, sink=0.028)
        t.stamp(t.bare(t.T), way * 152, 0.899, circle(6, 0.006), 0.041, brass, sink=0.034, rigid=True)
    ground = [(0.92 * math.cos(a), 0.92 * math.sin(a)) for a in np.linspace(math.radians(-168), math.radians(-12), 9)]
    sun = circle(14, 0.42)
    emblem(t, t.T, 180, 1.09, [(circle(18, 1.0), 'outfitCream', 0.006), (circle(18, 0.92), 'outfitNavy', 0.0075, 0.005), (star(12, 0.74, 0.7), 'outfitGold', 0.009, 0.007), (sun, 'outfitCoral', 0.0105, 0.008)], 0.108, limit=0.12)
    waves = lambda y, h: [(-math.sqrt(max(0, 0.846 - y * y)), y)] + [(x, y + h * (1 if i % 2 else 0)) for i, x in enumerate(np.linspace(-0.72, 0.72, 9))] + [(math.sqrt(max(0, 0.846 - y * y)), y)]
    for y, h, slot, lift in ((-0.18, 0.14, 'outfitRoyal', 0.0115), (-0.46, 0.13, 'featherTip', 0.0135)): emblem(t, t.T, 180, 1.09, [(waves(y, h) + [(0.92 * math.cos(a), 0.92 * math.sin(a)) for a in np.linspace(math.asin(y / 0.92), -math.pi - math.asin(y / 0.92), 9)[1:-1]], slot, lift, 0.006)], 0.108, limit=0.12)
    t.stamp(t.T, -t.ux(0.108, 1.235), 1.235, circle(9, 0.0125), 0.009, 'beadB', dome=0.002, rigid=True)
    for x in (-0.0045, 0.0045): t.stamp(t.T, -t.ux(0.108 + x, 1.238), 1.238, circle(5, 0.0018), 0.0125, 'black', sink=0.008, rigid=True)
    t.stamp(t.T, -t.ux(0.14, 1.243), 1.243, heart(0.0105), 0.009, 'heart', dome=0.002, rigid=True)
    t.stamp(t.T, t.ux(0.135, 1.24), 1.24, star(5, 0.014, 0.5), 0.009, 'outfitCoral', dome=0.002, rigid=True)
    return t


def colegial():
    cream, gold = 'outfitCream', 'outfitGold'
    t = Corte(lambda u, y: 0.023 + 0.012 * bell(y, 0.955, 0.045) - tucked(y, 0.9) + 0.004 * bell(y, 1.2, 0.08) + 0.006 * bell(near(u), 14, 9) * (1 - smooth(1.2, 1.3, y)), lerps([0.88, 1.0, 1.1, 1.2, 1.3, 1.36], [0.06, 0.05, 0.046, 0.046, 0.058, 0.075]))
    t.shell([0.9, 0.93, 0.98, 1.04, 1.1, 1.16], lining=gold, arm_lift=bend(0.022, 0.005, 0.005, 11.0), arm=short_arm, arm_slot=lambda u, r, s, j: main if r < 0 else cream, edge_slot=dark, cuff_slot=dark, line_to=0.0)
    band = lambda i, k: cream if k in (2, 4) else dark
    hem_band(t, 0.866, 0.922, 0.031, band, n=26, ribs=0.002, lining=dark, inner=0.015, rows=(0.22, 0.4, 0.6, 0.78))
    for way in (-1, 1):
        edge_facing(t, way, 0.925, 1.33, 0.0105, 0.004, dark, 6)
        for y in (0.955, 1.04, 1.125, 1.21, 1.295): t.stamp(t.T, way * t.ux(t.gap(y) + 0.011, y), y, circle(6, 0.0085), 0.009, cream, dome=0.003, sink=0.002, rigid=True)
        cuff_band(t, way, 10.9, 12.5, 0.021, lambda i, k: cream if k == 2 else dark, 14, 0.002, 0.009, dark, rows=(0.36, 0.62))
        armhole(t, way, dark, 0.05, 0.004)
        t.strap(t.T, [(way * t.ux(x, y), y) for x, y in ((0.1, 1.045), (0.122, 1.005), (0.138, 0.965))], 0.0085, 0.005, cream, 3)
    stand_collar(t, 21, 0.044, 0.008, dark, 11, 1.35, 0.008, 0.012, 0.003, dark, 0.016)
    glyph = [(-0.26, 1), (0.26, 1), (0.74, -0.5), (1.0, -0.5), (1.0, -1), (0.22, -1), (0.22, -0.5), (0.36, -0.5), (0.0, 0.5), (-0.36, -0.5), (-0.22, -0.5), (-0.22, -1), (-1.0, -1), (-1.0, -0.5), (-0.74, -0.5)]
    felt = [(-0.44, 1.2), (0.44, 1.2), (0.92, -0.3), (1.2, -0.3), (1.2, -1.2), (-1.2, -1.2), (-1.2, -0.3), (-0.92, -0.3)]
    emblem(t, t.T, t.ux(0.12, 1.175), 1.175, [(felt, cream, 0.006), (glyph, gold, 0.0115, 0.004), ([(x, y - 0.68) for x, y in star(4, 0.19, 0.42)], 'outfitCoral', 0.009, 0.004)], 0.034, limit=0.2)
    t.stamp(t.T, -t.ux(0.112, 1.215), 1.215, star(5, 0.015, 0.5), 0.006, gold, dome=0.002, rigid=True, wall=False)
    t.stamp(t.T, -t.ux(0.142, 1.2), 1.2, star(5, 0.011, 0.5), 0.006, cream, dome=0.002, rigid=True, wall=False)
    claw = [(0.72, 0.1), (0.98, 0.18), (1.15, 0.42), (1.12, 0.74), (0.98, 0.9), (0.98, 0.62), (0.88, 0.56), (0.76, 0.82), (0.66, 0.62), (0.7, 0.36), (0.58, 0.2)]
    shapes = [(circle(18, 1.42), cream, 0.006), (circle(18, 1.3), dark, 0.0075, 0.005), (circle(12, 0.72, 2.3, 0, 0.52), 'outfitCoral', 0.0115, 0.006)]
    emblem(t, t.T, 180, 1.085, shapes, 0.088, limit=0.09)
    for x in (1, -1):
        legs = [([(0.56, -0.2 - k * 0.14), (0.95 - k * 0.12, -0.18 - k * 0.24), (0.98 - k * 0.12, -0.42 - k * 0.24), (0.84 - k * 0.1, -0.3 - k * 0.2), (0.48, -0.34 - k * 0.12)], 'outfitCoral', 0.0105, None) for k in range(3)]
        emblem(t, t.T, 180, 1.085, [(claw, 'outfitCoral', 0.0125, 0.007)] + legs + [([(0.14, 0.4), (0.24, 0.4), (0.27, 0.66), (0.16, 0.66)], 'outfitCoral', 0.0115, None), ([(px * 0.17 + 0.22, py * 0.17 + 0.74) for px, py in circle(8, 1.0)], 'white', 0.0135, 0.008), ([(px * 0.08 + 0.2, py * 0.1 + 0.74) for px, py in circle(6, 1.0)], 'black', 0.0148, None)], 0.088, flip=x, limit=0.2)
    emblem(t, t.T, 180, 1.085, [([(-0.26, -0.08), (-0.14, -0.22), (0.14, -0.22), (0.26, -0.08), (0.12, -0.13), (-0.12, -0.13)], 'black', 0.0132, None)], 0.088, limit=0.2)
    for u in (161, 180, 199): t.stamp(t.T, u, 1.252 - 0.012 * abs(u - 180) / 19, star(5, 0.0165 if u == 180 else 0.0125, 0.5), 0.006, gold, dome=0.002, rigid=True, wall=False)
    return t


def bomber():
    gold, pale, white = 'outfitGold', 'outfitRosePale', 'outfitSuit'
    t = Corte(lambda u, y: 0.024 + 0.017 * bell(y, 0.96, 0.05) - tucked(y, 0.9, 0.024) + 0.005 * bell(y, 1.2, 0.08) + 0.006 * bell(near(u), 14, 9) * (1 - smooth(1.2, 1.3, y)), lerps([0.88, 1.0, 1.1, 1.2, 1.3, 1.36], [0.055, 0.052, 0.05, 0.05, 0.06, 0.076]))
    t.shell([0.9, 0.93, 0.98, 1.04, 1.1, 1.16], lining=gold, arm_lift=bend(0.024, 0.006, 0.009, 11.0), arm=short_arm, edge_slot=gold, cuff_slot=dark, line_to=0.0)
    hem_band(t, 0.868, 0.92, 0.031, lambda i, k: gold if k == 3 else dark, n=24, ribs=0.0022, lining=dark, inner=0.015, rows=(0.3, 0.42, 0.58, 0.7))
    stand_collar(t, 21, 0.044, 0.008, dark, 11, 1.35, 0.008, 0.012, 0.003, dark, 0.016)
    for way in (-1, 1):
        zipper(t, way, 0.925, 1.335, inset=0.005, steps=14)
        cuff_band(t, way, 10.9, 12.5, 0.021, lambda i, k: gold if k == 2 else dark, 14, 0.002, 0.009, dark, rows=(0.4, 0.6))
        arm = t.arms[way]
        t.strap(arm, [(90, -0.3), (90, 2), (90, 5), (90, 8), (90, 10.8)], 0.017, 0.0045, lambda i, k: gold if k != 1 else dark, 9, round_=0.72)
        t.strap(t.T, [(way * t.ux(x, y), y) for x, y in ((0.102, 1.045), (0.124, 1.005), (0.14, 0.965))], 0.007, 0.005, gold, 3)
        for x, y, r, slot in ((0.122, 1.195, 0.026, 'outfitRose'), (0.158, 1.155, 0.017, pale), (0.09, 1.145, 0.015, pale)): flower_on(t, t.T, way * t.ux(x, y), y, r, slot, gold, 20 * x * 100, 0.0035, False)
        leaf_ = [(0.0, 0.0), (0.4, 0.22), (1.0, 0.0), (0.4, -0.22)]
        for x, y, spin in ((0.098, 1.215, 200), (0.158, 1.205, -40)): emblem(t, t.T, way * t.ux(x, y), y, [(leaf_, 'outfitLeaf', 0.004)], 0.03, spin, flip=way, limit=0.2)
    puller(t, t.T, t.ux(t.gap(1.05) + 0.005, 1.05), 1.05, gold, 0.034)
    near_wing = [(0.05, 0.02), (0.0, 0.3), (0.12, 0.62), (0.42, 0.92), (0.86, 1.08), (0.74, 0.86), (0.92, 0.84), (0.72, 0.64), (0.86, 0.56), (0.62, 0.42), (0.7, 0.3), (0.45, 0.16), (0.34, -0.04)]
    far_wing = [(-0.06, 0.04), (-0.1, 0.3), (-0.3, 0.62), (-0.72, 0.86), (-0.62, 0.66), (-0.8, 0.6), (-0.6, 0.44), (-0.7, 0.32), (-0.46, 0.2), (-0.36, 0.0)]
    body_ = [(-0.62, -0.42), (-0.5, -0.24), (-0.2, -0.02), (0.1, 0.1), (0.36, 0.06), (0.6, 0.14), (0.86, 0.32), (1.02, 0.3), (0.86, 0.22), (0.64, 0.02), (0.36, -0.12), (0.08, -0.2), (-0.22, -0.28)]
    feet = [(-0.5, -0.3), (-0.42, -0.36), (-1.02, -0.78), (-1.06, -0.72)]
    emblem(t, t.T, 180, 1.115, [(circle(20, 1.0), gold, 0.006), (circle(20, 0.9), 'outfitCream', 0.0075, 0.005)], 0.112, limit=0.09)
    emblem(t, t.T, 180, 1.1, [(far_wing, 'outfitSteel', 0.0105, 0.006), (near_wing, white, 0.0135, 0.007), (body_, white, 0.0125, 0.007), (feet, 'black', 0.0105, None), ([(0.7, 0.2), (0.78, 0.31), (0.9, 0.36), (0.9, 0.28)], 'red', 0.0145, None), ([(0.9, 0.34), (1.18, 0.24), (0.96, 0.27)], 'black', 0.0135, None), ([(0.62, 0.99), (0.86, 1.08), (0.74, 0.86), (0.56, 0.86)], 'black', 0.0145, None), ([(-0.54, 0.76), (-0.72, 0.86), (-0.62, 0.66), (-0.48, 0.62)], 'black', 0.0115, None)], 0.14, limit=0.12)
    cloud = [(-1.0, -0.12), (-0.9, 0.1), (-0.62, 0.14), (-0.5, 0.36), (-0.16, 0.4), (0.04, 0.2), (0.3, 0.3), (0.52, 0.1), (0.86, 0.08), (1.0, -0.12)]
    for u, y, k, f in ((152, 1.0, 0.062, 1), (207, 0.985, 0.07, -1)): emblem(t, t.T, u, y, [(cloud, pale, 0.0145, 0.0)], k, flip=f, limit=0.07)
    return t


def acolchoado():
    high = [0.905, 0.922, 0.965, 0.983, 1.0, 1.043, 1.06, 1.078, 1.12, 1.138, 1.155, 1.198, 1.215, 1.282, 1.338, 1.36]
    tall = [0.022, 0.05, 0.05, 0.026, 0.052, 0.052, 0.026, 0.052, 0.052, 0.026, 0.05, 0.048, 0.03, 0.044, 0.036, 0.028]
    puff_ = lerps(high, tall)
    t = Corte(lambda u, y: min(puff_(y), mix(0.052, 0.046, float(smooth(100, 150, near(u))))), lerps([0.88, 1.0, 1.1, 1.2, 1.3, 1.36], [0.05, 0.046, 0.044, 0.044, 0.058, 0.075]), inside=lambda u, y: 0.015)
    ink, soft = 'outfitInk', 'outfitInkSoft'
    marks = [0, 1.2, 2.2, 2.7, 3.4, 4.9, 5.6, 6.3, 7.6, 8.3, 9.0, 10.7, 11.6]
    swell = [0.032, 0.044, 0.042, 0.022, 0.046, 0.046, 0.022, 0.045, 0.045, 0.021, 0.044, 0.042, 0.014]
    t.shell(high[:-3], slot=lambda u, y, *_: trim if y > 1.215 else main, lining=ink, arm=marks, arm_lift=lambda a, r: float(np.interp(r, marks, swell)), arm_slot=lambda u, r, *_: trim if r < 2.7 else main, edge_slot=ink, hem_slot=ink, line_to=0.0)
    hem_band(t, 0.882, 0.908, 0.029, ink, n=20, ribs=0, lining=ink, inner=0.017)
    for way in (-1, 1):
        zipper(t, way, 0.91, 1.335, inset=0.004, steps=16, slot=('outfitSuit', ink))
        cuff_band(t, way, 11.3, 12.5, 0.02, ink, 14, 0.0, 0.01, ink)
        t.strap(t.T, [(way * t.ux(x, y), y) for x, y in ((0.12, 1.045), (0.135, 1.0), (0.146, 0.955))], 0.008, lambda k: 0.003, ink, 6)
        arm = t.arms[way]
    puller(t, t.T, t.ux(t.gap(1.12) + 0.004, 1.12), 1.12, 'outfitSuit', 0.036)
    tube_collar(t, 30, ((0.2, 0.155, 1.362, 0.026, 0.008), (0.232, 0.192, 1.4, 0.0265, 0.014)), lambda r: trim if r == 0 else main, 9, 8)
    t.stamp(t.T, t.ux(0.115, 1.262), 1.262, box(0.03, 0.015, 6, 10), 0.006, ink, bevel=0.06)
    emblem(t, t.T, t.ux(0.115, 1.262), 1.262, [([(-0.9, -0.5), (-0.3, 0.55), (0.0, 0.1), (0.25, 0.4), (0.9, -0.5)], 'outfitSuit', 0.0095, None)], 0.0165, limit=0.3)
    t.panel(t.T, lambda y: 154, lambda y: 206, 1.232, 1.312, 4, 2, 0.006, ink)
    emblem(t, t.T, 180, 1.28, [([(-1.6, -0.62), (-0.62, 0.72), (-0.2, 0.18), (0.32, 0.92), (1.6, -0.62)], 'outfitSuit', 0.0105, None), ([(0.32, 0.92), (0.02, 0.5), (0.2, 0.34), (0.36, 0.5), (0.52, 0.32), (0.66, 0.52)], 'outfitCoral', 0.0125, None)], 0.036, limit=0.1)
    return t


def cortavento():
    pink, plum, white, yellow = 'petal', 'outfitPlum', 'white', 'beadB'
    across = lambda u: abs(math.sin(math.radians(u))) ** 0.74
    rise = lambda u, y: (0.105 * across(u) - 0.066) * float(np.interp(y, [0.94, 0.985, 1.03, 1.11, 1.14, 1.2], [0, 0.45, 0.95, 0.95, 0.75, 0]))
    t = Corte(lambda u, y: 0.026 + 0.018 * bell(y, 0.95, 0.045) + 0.006 * bell(y, 1.18, 0.08) - tucked(y, 0.9, 0.026), None)
    tones = lambda u, y, *_: main if y < 1.035 else white if y < 1.065 else pink if y < 1.095 else yellow if y < 1.12 else plum
    t.shell([0.9, 0.93, 0.98, 1.03, 1.055, 1.085, 1.11, 1.14], slot=tones, lining=dark, arm_lift=bend(0.026, 0.006, 0.01, 11.1), line_to=0.0, arm_slot=lambda u, r, *_: plum if r < 3.2 else white if r < 5 else main, front=3, rise=rise, cuff_slot=dark, arm=[0, 1, 2, 3.2, 5, 6.7, 7.5, 8.3, 9.9, 11.4])
    hem_band(t, 0.874, 0.918, 0.033, dark, n=32, ribs=0.0025, lining=dark, inner=0.015)
    for way in (-1, 1):
        cuff_band(t, way, 11.0, 12.5, 0.02, dark, 18, 0.002, 0.009, dark)
        arm = t.arms[way]
        t.band(arm, 5.35, 4.9, 0.003, pink, 14, profile=thin)
        t.strap(t.T, [(way * t.ux(x, y), y) for x, y in ((0.108, 1.0), (0.14, 0.965), (0.16, 0.925))], 0.0085, 0.005, yellow, 3)
        t.strap(arm, [(90, 5.7), (90, 8), (90, 10.7)], 0.008, 0.0055, pink, 7)
    t.strap(t.T, [(0, 1.075), (0, 1.16), (0, 1.25), (0, 1.35)], 0.012, 0.005, white, 6)
    t.strap(t.T, [(0, 1.08), (0, 1.16), (0, 1.25), (0, 1.352)], 0.0045, 0.008, lambda i, k: yellow if k == 1 and int(i * 14) % 2 == 0 else dark, 14)
    puller(t, t.T, 0, 1.335, pink, 0.042, 0.012)
    stand_collar(t, 7, 0.046, 0.014, lambda i, k: yellow if k in (2, 3) else main, 11, 1.345, 0.012, 0.014, 0, yellow, 0.02)
    t.strap(t.T, [(-t.ux(0.045, 0.975), 0.975), (0, 0.975), (t.ux(0.045, 0.975), 0.975)], 0.003, 0.003, dark, 6)
    emblem(t, t.T, t.ux(0.115, 1.225), 1.225, [([(-1, -0.7), (0, 1), (1, -0.7)], yellow, 0.006, -0.002), ([(-0.42, -0.42), (0, 0.32), (0.42, -0.42)], main, 0.0075, None)], 0.021, limit=0.2)
    zag = [(-1.7, 0.3), (-1.05, 0.95), (-0.35, 0.28), (0.35, 0.95), (1.05, 0.28), (1.7, 0.9), (1.7, 0.42), (1.05, -0.24), (0.35, 0.42), (-0.35, -0.24), (-1.05, 0.42), (-1.7, -0.22)]
    emblem(t, t.T, 180, 1.15, [(zag, yellow, 0.008)], 0.088, limit=0.12)
    t.stamp(t.T, 154, 1.278, circle(12, 0.03), 0.007, pink)
    t.stamp(t.T, 154, 1.278, circle(9, 0.0135), 0.0095, plum, sink=0.004)
    emblem(t, t.T, 206, 1.276, [([(-1, -0.75), (0, 0.95), (1, -0.75)], white, 0.007)], 0.034, 14, limit=0.2)
    return t


behind = lambda u, y: 0.005 * float(smooth(110, 150, near(u))) * bell(y, 0.845, 0.065)


def blazer():
    satin, gold = 'outfitPlum', 'outfitGold'
    around = lambda u, e: (near(u) - e)
    open_ = lerps([0.78, 0.86, 0.94, 1.0, 1.06, 1.15, 1.25, 1.33, 1.36], [0.115, 0.075, 0.045, 0.03, 0.028, 0.042, 0.06, 0.074, 0.08])
    t = Corte(lambda u, y: 0.023 + behind(u, y) + 0.005 * bell(y, 0.88, 0.07) + 0.006 * bell(y, 1.2, 0.08) - 0.002 * bell(y, 1.02, 0.05) + 0.004 * bell(near(u), 14, 9) * (1 - smooth(1.2, 1.3, y)), open_, (0.16, 0.14), thick=0.005)
    rise = lambda u, y: 0.045 * bell(near(u), 14, 16) * (1 - smooth(0.8, 0.93, y))
    t.shell([0.79, 0.835, 0.89, 0.95, 1.01, 1.07, 1.15], lining=satin, arm_lift=lambda a, r: bend(0.02, 0.004)(a, r) + 0.007 * bell(r, 0.4, 1.0) * max(0, math.sin(math.radians(a))), edge_slot=main, rise=rise, line_to=0.96)
    for way in (-1, 1):
        g = t.gap
        t.flap(way, [(y, g(y) - 0.006, g(y) + w) for y, w in ((1.035, 0.002), (1.08, 0.034), (1.15, 0.064), (1.215, 0.086), (1.247, 0.096), (1.254, 0.056), (1.3, 0.05), (1.345, 0.042))], 2, lambda s, y: 0.012 - 0.004 * s, trim, -0.004)
        t.strap(t.T, [(way * t.ux(x, 0.915), 0.915) for x in (0.1, 0.128, 0.156)], 0.0135, 0.0095, trim, 5)
        arm = t.arms[way]
        for r in (10.5, 11.1, 11.7): t.stamp(arm, 128, r, circle(6, 0.0062), 0.006, gold, dome=0.002, rigid=True)
        armhole(t, way, dark, 0.75, 0.0025)
        t.stamp(arm, 180, 7.6, box(0.036, 0.05, 2.8, 14), 0.0055, 'outfitCaramelDeep', dome=0.002, bevel=0.1)
        seam(t, t.T, [(way * 150, 0.8), (way * 153, 0.95), (way * 150, 1.1), (way * 140, 1.25)], dark, 0.0022, steps=6)
    for y in (0.985, 1.03): t.stamp(t.T, t.ux(t.gap(y) + 0.017, y), y, circle(9, 0.0105), 0.007, gold, dome=0.002, bevel=0.15, rigid=True)
    fold_collar(t, 40, [(0, 42, 1.276), (0.09, 51, 1.277), (0.2, 63, 1.304), (0.33, 82, 1.337), (0.44, 98, 1.338), (0.62, 130, 1.302), (1, 180, 1.294)], 1.39, trim, dark, 8)
    t.strap(t.T, [(t.ux(x, y), y) for x, y in ((0.128, 1.168), (0.148, 1.171), (0.17, 1.174))], 0.009, 0.005, trim, 3)
    emblem(t, t.T, t.ux(0.149, 1.178), 1.178, [([(-1, 0), (-0.75, 1.15), (-0.35, 0.62), (0.05, 1.45), (0.4, 0.66), (0.85, 1.05), (1, 0)], 'outfitRibbon', 0.0085, -0.002)], 0.019, limit=0.2)
    p = t.ux(open_(1.225) + 0.062, 1.225)
    flower_on(t, t.T, p, 1.228, 0.0165, 'white', gold, 10, 0.017)
    t.strap(t.T, [(180, 0.795), (180, 0.87), (180, 0.93)], 0.004, 0.0015, satin, 3)
    seam(t, t.T, [(180, 0.93), (180, 1.05), (180, 1.18), (180, 1.29)], dark, 0.0022, steps=6)
    t.strap(t.T, [(152, 1.0), (166, 1.0), (180, 1.0), (194, 1.0), (208, 1.0)], 0.0135, 0.006, trim, 8)
    for u in (157, 203): t.stamp(t.T, u, 1.0, circle(8, 0.009), 0.0115, gold, dome=0.002, sink=0.004, rigid=True)
    return t


coat = lambda leg=0.9, top=0.88, low=0.64, spread=0.08: lambda p: drape(p, leg, top, low, spread)


def jaleco():
    white, ink, glow = 'outfitSuitShade', 'outfitInkSoft', 'emerald'
    open_ = lerps([0.48, 0.7, 0.86, 0.95, 1.03, 1.12, 1.22, 1.32, 1.36], [0.11, 0.08, 0.054, 0.042, 0.036, 0.042, 0.056, 0.072, 0.08])
    t = Corte(lambda u, y: 0.022 + behind(u, y) + 0.007 * bell(y, 0.92, 0.09) + 0.004 * bell(y, 1.2, 0.08) + 0.006 * (1 - smooth(0.75, 0.9, y)) + 0.005 * math.cos(math.radians(near(u) * 7)) * (1 - smooth(0.55, 0.85, y)), open_, (0.2, 0.24), coat(), 0.006)
    t.shell([0.5, 0.58, 0.66, 0.735, 0.795, 0.85, 0.91, 0.98, 1.05, 1.13], lining=white, arm_lift=bend(0.02, 0.005, 0.004), edge_slot=trim, line_to=0.92)
    for way in (-1, 1):
        g = t.gap
        t.flap(way, [(y, g(y) - 0.006, g(y) + w) for y, w in ((1.06, 0.002), (1.1, 0.03), (1.16, 0.058), (1.218, 0.08), (1.25, 0.09), (1.257, 0.055), (1.3, 0.05), (1.345, 0.042))], 2, lambda s, y: 0.012 - 0.004 * s, main, -0.004, side_slot=dark)
        pocket(t, t.T, way * t.ux(0.15, 0.8), 0.8, 0.056, 0.064, main, None, None, 0.009, lip=dark)
        arm = t.arms[way]
        t.band(arm, 12.27, 10.9, 0.0055, main, 16, profile=((0, -0.004), (0.06, 0.95), (0.94, 1), (1, -0.002)))
        t.band(arm, 11.0, 10.8, 0.0062, dark, 14, profile=wedge)
        armhole(t, way, dark, 0.8, 0.0025)
        seam(t, t.T, [(way * 152, 0.98), (way * 150, 1.1), (way * 141, 1.25)], dark, 0.0022, steps=4)
    for y in (0.72, 0.82, 0.92, 1.01): t.stamp(t.T, -t.ux(t.gap(y) + 0.016, y), y, circle(8, 0.009), 0.006, ink, dome=0.002, rigid=True)
    fold_collar(t, 40, [(0, 42, 1.276), (0.09, 51, 1.277), (0.2, 63, 1.304), (0.33, 82, 1.337), (0.44, 98, 1.338), (0.62, 130, 1.302), (1, 180, 1.294)], 1.39, main, dark, 8)
    chest = t.ux(0.146, 1.14)
    pocket(t, t.T, chest, 1.14, 0.034, 0.038, main, None, None, 0.008, lip=dark)
    for x, slot, tip in ((-0.016, 'outfitRibbon', 0.03), (-0.004, 'outfitRoyal', 0.036), (0.008, 'pencil', 0.026)):
        p, m, w = frame_at(t.T, t.ux(0.146 + x, 1.17), 1.17, 0.005)
        t.tube([p, p + (0, tip, 0)], 0.0042, slot, w, 5)
    p, m, w = frame_at(t.T, -t.ux(0.146, 1.15), 1.15, 0.006)
    t.stamp(t.T, -t.ux(0.146, 1.145), 1.145, box(0.023, 0.032, 6, 10), 0.007, 'white', bevel=0.05)
    t.stamp(t.T, -t.ux(0.146, 1.166), 1.166, box(0.023, 0.008, 6, 8), 0.0095, 'outfitRoyal', sink=0.005)
    t.stamp(t.T, -t.ux(0.146, 1.142), 1.144, circle(8, 0.0085), 0.0095, skin_slot, sink=0.005)
    t.stamp(t.T, -t.ux(0.146, 1.125), 1.125, box(0.015, 0.0025, 6, 8), 0.0095, ink, sink=0.005)
    for x, slot in ((-0.026, glow), (0.0, 'outfitRose'), (0.026, 'beadC')):
        p, m, w = frame_at(t.T, -t.ux(0.15 + x, 0.855), 0.855, 0.011)
        t.tube([p + (0, -0.01, 0), p + (0, 0.024, 0)], 0.0092, slot, w, 7)
        t.tube([p + (0, 0.024, 0), p + (0, 0.038, 0)], 0.0098, 'glass', w, 6)
        t.tube([p + (0, 0.036, 0), p + (0, 0.047, 0)], 0.0075, 'outfitCaramel', w, 6)
    t.strap(t.T, [(146, 0.985), (163, 0.985), (180, 0.985), (197, 0.985), (214, 0.985)], 0.017, 0.007, trim, 8)
    for u in (152, 208): t.stamp(t.T, u, 0.985, circle(8, 0.0095), 0.0125, ink, dome=0.002, sink=0.004, rigid=True)
    seam(t, t.T, [(180, 0.52), (180, 0.65), (180, 0.8), (180, 0.95)], dark, 0.0035, 0.002, 6)
    flask = [(-0.22, 1.0), (0.22, 1.0), (0.22, 0.45), (0.86, -0.7), (0.74, -0.95), (-0.74, -0.95), (-0.86, -0.7), (-0.22, 0.45)]
    juice = [(-0.42, -0.08), (-0.14, 0.02), (0.12, -0.1), (0.42, -0.08), (0.74, -0.7), (0.66, -0.84), (-0.66, -0.84), (-0.74, -0.7)]
    emblem(t, t.T, 180, 1.14, [(flask, ink, 0.005), ([(x * 0.84, y * 0.88) for x, y in flask], 'outfitSuit', 0.0065, None), (juice, glow, 0.008, None), ([(-0.34, 1.12), (0.34, 1.12), (0.34, 0.94), (-0.34, 0.94)], ink, 0.0085, None)], 0.092, limit=0.1)
    for x, y, r in ((-0.022, 1.098, 0.011), (0.022, 1.112, 0.008), (0.004, 1.086, 0.0065)): t.stamp(t.T, 180 - t.ux(x, 1.12), y, circle(8, r), 0.0105, 'beadB', sink=0.006, wall=False)
    return t


def punk():
    dice = random.Random(77)
    steel, deep, white = 'metalLight', 'metalDark', 'outfitSuit'
    t = Corte(lambda u, y: 0.023 + 0.007 * (1 - smooth(0.94, 1.02, y)) + 0.004 * bell(y, 1.2, 0.08) + 0.008 * bell(near(u), 16, 9) * (1 - smooth(1.2, 1.3, y)), lerps([0.88, 1.0, 1.1, 1.2, 1.3, 1.36], [0.074, 0.064, 0.058, 0.058, 0.074, 0.088]))
    jag = lambda u, y: (0.011 * math.sin(u * 0.9) + 0.008 * math.sin(u * 2.3) - 0.004) if y < 0.91 else 0.0
    t.shell([0.89, 0.935, 0.98, 1.04, 1.1, 1.16], lining='outfitCrimson', arm=[0, 0.8], arm_lift=0.021, edge_slot=trim, rise=jag, hem_slot=trim, arm_inside=0.008, cuff_slot=dark)
    tone_ = (trim, dark, trim)
    e = t.edge(0.89)
    hem = []
    for k in range(41):
        u = e + (360 - 2 * e) * k / 40
        p, n, w = t.T(u, 0.893 + jag(u, 0.89), -0.001)
        hem.append((p, n, np.array((0, -1.0, 0)), w))
    fray(t, hem, 0.034, tone_, dice)
    for way in (-1, 1):
        arm = t.arms[way]
        axis = t.station(way, 0.8)[1]
        rim = []
        for k in range(23):
            p, n, w = arm(360 * k / 22, 0.76, -0.001)
            rim.append((p, n, axis, w))
        fray(t, rim, 0.032, tone_, dice)
        for r, us in ((0.0, (50, 70, 90, 110, 130)), (-0.75, (62, 90, 118))):
            for u in us:
                spot = arm(u, 0.0, -0.002) if r == 0 else t.T(way * u, 1.343, -0.001)
                p, n, w = spot
                t.spike(p, n, (0, 0, 1), 0.027, 0.0105, 0.0105, steel, w, 0, 1, 6)
        edge_facing(t, way, 0.91, 1.33, 0.012, 0.005, dark, 6)
        for y in (0.955, 1.04, 1.125, 1.21): t.stamp(t.T, way * t.ux(t.gap(y) + 0.012, y), y, circle(6, 0.0075), 0.009, steel, dome=0.002, sink=0.002, rigid=True)
        pocket(t, t.T, way * t.ux(0.138, 1.165), 1.165, 0.034, 0.04, main, dark, steel, 0.006, point=1.0, flap_h=0.7)
    low = [(0, 26, 1.265), (0.08, 40, 1.258), (0.2, 60, 1.3), (0.33, 80, 1.337), (0.45, 98, 1.338), (0.65, 130, 1.3), (1, 180, 1.288)]
    fold_collar(t, 28, low, 1.392, dark, trim, 9)
    for way in (-1, 1):
        for u, y in ((35, 1.292), (43, 1.277), (47, 1.302)):
            p, n, w = t.T(way * u, y, 0.012)
            t.spike(p, n, (0, 1, 0), 0.016, 0.0075, 0.0075, steel, w, 0, 1, 5)
    a, b = t.T(t.ux(0.085, 1.0), 1.0, 0.004)[0], t.T(t.ux(0.185, 0.985), 0.985, 0.004)[0]
    for drop in (0.045, 0.075):
        line = [mix(a, b, k / 7) + (0, -drop * math.sin(math.pi * k / 7), 0.012 * math.sin(math.pi * k / 7)) for k in range(8)]
        t.tube(line, 0.0042, steel, [torso_skin(p) for p in line], 4)
    t.stamp(t.T, -t.ux(0.128, 1.02), 1.02, box(0.034, 0.028, 5, 10), 0.005, 'outfitCrimson', 8, bevel=0.04)
    emblem(t, t.T, -t.ux(0.128, 1.02), 1.02, [(bolt, 'beadB', 0.0075, None)], 0.024, 20, limit=0.2)
    t.stamp(t.T, t.ux(0.118, 1.055), 1.055, circle(10, 0.021), 0.005, 'petal', bevel=0.04)
    t.stamp(t.T, t.ux(0.118, 1.055), 1.055, star(5, 0.014, 0.45), 0.0075, 'black', sink=0.003)
    skull = [(-0.62, 0.1), (-0.66, 0.5), (-0.5, 0.86), (-0.2, 1.02), (0.2, 1.02), (0.5, 0.86), (0.66, 0.5), (0.62, 0.1), (0.5, -0.12), (0.36, -0.2), (0.34, -0.56), (-0.34, -0.56), (-0.36, -0.2), (-0.5, -0.12)]
    mohawk = [(-0.3, 0.92), (-0.62, 1.28), (-0.3, 1.24), (-0.36, 1.72), (-0.06, 1.38), (0.06, 1.86), (0.22, 1.38), (0.5, 1.68), (0.4, 1.24), (0.68, 1.24), (0.3, 0.92)]
    frame = [(-1.35, 1.95), (1.35, 1.95), (1.42, -0.9), (0.6, -0.98), (0, -1.16), (-0.6, -0.98), (-1.42, -0.9)]
    emblem(t, t.T, 180, 1.055, [(frame, 'outfitInk', 0.004), (mohawk, 'heart', 0.009, 0.003), (skull, white, 0.012, 0.003)], 0.09, limit=0.1)
    for x in (1, -1): emblem(t, t.T, 180, 1.055, [([(0.12, 0.3), (0.2, 0.52), (0.46, 0.5), (0.52, 0.26), (0.36, 0.1)], 'black', 0.0135, None), ([(0.09, -0.56), (0.13, -0.56), (0.13, -0.24), (0.09, -0.24)], 'black', 0.0132, None)], 0.09, flip=x, limit=0.2)
    emblem(t, t.T, 180, 1.055, [([(0, 0.12), (-0.1, -0.08), (0.1, -0.08)], 'black', 0.0135, None)], 0.09, limit=0.2)
    for x in (-1, 1):
        for y in (0.99, 1.06, 1.13, 1.2): t.stamp(t.T, 180 - x * t.ux(0.152, y), y, box(0.0085, 0.0085, 6, 4), 0.005, steel, 45, dome=0.006, rigid=True)
    return t


rhomb = lambda w, h: [(-w, 0), (0, h), (w, 0), (0, -h)]


def cardiga():
    cream, wood = 'outfitCream', 'outfitCaramelDeep'
    open_ = lerps([0.8, 0.9, 1.0, 1.1, 1.2, 1.28, 1.33, 1.36], [0.078, 0.066, 0.058, 0.054, 0.058, 0.068, 0.08, 0.088])
    t = Corte(lambda u, y: 0.024 + 0.01 * bell(y, 0.88, 0.06) - tucked(y, 0.832, 0.011, 0.024) + 0.005 * bell(near(u), 14, 9) * (1 - smooth(1.2, 1.3, y)), open_, (0.12, 0.14), coat(0.72, 0.88, 0.66, 0.1), 0.007)
    marks = lambda y: trim if 1.05 < y < 1.09 else cream if 1.09 < y < 1.125 else main
    t.shell([0.83, 0.88, 0.94, 1.0, 1.06, 1.12, 1.17], lining=dark, arm_lift=bend(0.024, 0.007, 0.006, 10.5), arm=[0, 1, 2, 3.2, 5, 6.7, 7.5, 8.3, 9.4, 10.2, 10.9], edge_slot=dark, cuff_slot=dark, line_to=0.0)
    hem_band(t, 0.795, 0.852, 0.033, lambda i, k: trim if i % 2 else main, n=46, ribs=0.0, lining=dark, inner=0.018)
    shawl(t, lerps([0.8, 1.0, 1.12, 1.24, 1.32], [0.03, 0.033, 0.045, 0.062, 0.058]), trim, 0.8, 15, 0.014, 0.0, 1.285, 7)
    for way in (-1, 1):
        cuff_band(t, way, 10.2, 12.4, 0.034, lambda i, k: trim if i % 2 else main, 20, 0.0, 0.01, dark)
        pocket(t, t.T, way * t.ux(0.155, 0.93), 0.925, 0.042, 0.045, main, None, None, 0.011, lip=trim)
        for k, y in enumerate((1.018, 1.086, 1.154, 1.222)): t.stamp(t.T, way * t.ux(0.148 - 0.02 * (1 - k % 2), y), y, rhomb(0.03, 0.044), 0.0032, (cream, 'outfitCoral')[k % 2], wall=False)
        for r in (3.4, 5.0): t.stamp(t.arms[way], 90, r, rhomb(0.03, 0.044), 0.004, cream if r < 4 else 'outfitCoral', wall=False)
        t.stamp(t.arms[way], 180, 7.6, heart(0.034), 0.006, 'outfitCoral', dome=0.003, bevel=0.1)
    for y in (0.87, 0.95, 1.03): t.stamp(t.T, t.ux(t.gap(y) + 0.012, y), y, circle(9, 0.0135), 0.022, wood, dome=0.002, bevel=0.15, sink=0.012, rigid=True)
    for row, y in enumerate((0.905, 0.977, 1.049, 1.121, 1.193)):
        for x in ((-0.13, -0.065, 0.0, 0.065, 0.13) if row % 2 else (-0.0975, -0.0325, 0.0325, 0.0975)): t.stamp(t.T, 180 - t.ux(x, y), y, rhomb(0.03, 0.0465), 0.0032, (cream, 'outfitCoral', dark)[row % 3], wall=False)
    return t


def chuva():
    navy, steel, shine = 'outfitNavy', 'outfitSteel', 'outfitSteelLight'
    t = Corte(lambda u, y: 0.026 + behind(u, y) + 0.005 * bell(y, 0.94, 0.09) + 0.004 * bell(y, 1.2, 0.08) + 0.006 * math.cos(math.radians(near(u) * 6)) * (1 - smooth(0.62, 0.95, y)), None, (0.36, 0.42), coat(0.88, 0.9, 0.66, 0.09), 0.006)
    t.shell([0.55, 0.61, 0.68, 0.76, 0.84, 0.92, 1.0, 1.08, 1.15], lining=navy, arm_lift=lambda a, r: bend(0.024, 0.005)(a, r) + 0.014 * float(smooth(4, 12, r)), front=3, line_to=0.86, arm_inside=0.02)
    t.flap(1, [(y, -0.022, 0.03) for y in (0.553, 0.65, 0.76, 0.88, 1.0, 1.12, 1.24, 1.34)], 2, 0.008, main, -0.003, side_slot=dark)
    for y in (0.66, 0.78, 0.9, 1.02, 1.14, 1.26):
        t.stamp(t.T, t.ux(0.004, y), y, circle(8, 0.0105), 0.0125, steel, dome=0.003, sink=0.006, rigid=True)
    for way in (-1, 1):
        pocket(t, t.T, way * t.ux(0.152, 0.8), 0.8, 0.056, 0.062, main, dark, steel, 0.011, flap_h=0.55)
        arm = t.arms[way]
        t.band(arm, 9.6, 8.9, 0.004, shine, 16, profile=thin)
        t.strap(arm, [(60, 11.5), (90, 11.5), (120, 11.5), (150, 11.5)], 0.009, 0.006, dark, 5)
        t.stamp(arm, 66, 11.5, circle(6, 0.007), 0.011, steel, sink=0.004, rigid=True)
        t.band(arm, 12.27, 12.05, 0.003, dark, 14, profile=wedge)
        t.panel(t.T, lambda y, w=way: t.ux(0.05, 1.25) if w > 0 else -46, lambda y, w=way: 46 if w > 0 else -t.ux(0.05, 1.25), 1.2, 1.33, 3, 3, 0.007, main)
    t.band(t.T, 0.625, 0.66, 0.0065, shine, 36, profile=thin)
    t.panel(t.T, lambda y: 133, lambda y: 227, 1.165, 1.3, 8, 3, lambda s, k: 0.007 + 0.005 * (1 - k), main)
    t.strap(t.T, [(134, 1.168), (157, 1.162), (180, 1.16), (203, 1.162), (226, 1.168)], 0.004, 0.013, dark, 10)
    for u in (150, 210): t.stamp(t.T, u, 1.13, circle(6, 0.006), 0.004, steel, rigid=True)
    seam(t, t.T, [(180, 0.57), (180, 0.7), (180, 0.85), (180, 1.0), (180, 1.13)], dark, 0.003, steps=7)
    hood_down(t, 26, main, navy, 1.2, 0.027, 9, 1.325)
    for way in (-1, 1):
        p, n, w = t.T(way * 17, 1.325, 0.016)
        t.tube([p + (0, 0.02, -0.012), p, p + (way * 0.004, -0.05, 0.006), p + (way * 0.006, -0.085, 0.004)], 0.0042, 'white', w, 5)
        t.blob(p + (way * 0.006, -0.095, 0.004), (0.0075, 0.012, 0.0075), navy, w, None, 2, 2, 4, 6)
    return t


def militar():
    brass, canvas = 'brass', 'canvas'
    t = Corte(lambda u, y: 0.025 + behind(u, y) + 0.006 * bell(y, 1.19, 0.08) + 0.008 * bell(y, 0.86, 0.05) - 0.003 * bell(y, 1.0, 0.03), None, (0.14, 0.14), coat(0.72, 0.88, 0.66, 0.1), 0.006)
    t.shell([0.78, 0.84, 0.91, 0.99, 1.06, 1.14], lining=canvas, arm_lift=bend(0.022, 0.006, 0.003), front=3, line_to=0.9)
    t.flap(1, [(y, -0.02, 0.026) for y in (0.783, 0.88, 0.98, 1.08, 1.18, 1.27, 1.34)], 2, 0.007, main, -0.003, side_slot=dark)
    for y in (0.84, 0.92, 1.07, 1.15, 1.23, 1.3): t.stamp(t.T, t.ux(0.003, y), y, circle(7, 0.0085), 0.011, brass, dome=0.002, sink=0.005, rigid=True)
    t.band(t.T, 0.982, 1.006, 0.007, dark, 30, profile=thin)
    for way in (-1, 1):
        pocket(t, t.T, way * t.ux(0.115, 1.155), 1.15, 0.042, 0.048, main, trim, brass, 0.011, point=0.6, flap_h=0.6)
        pocket(t, t.T, way * t.ux(0.135, 0.875), 0.872, 0.05, 0.055, main, trim, brass, 0.014, point=0.6, flap_h=0.6)
        epaulet(t, way, trim, 0.021, brass)
        arm = t.arms[way]
        t.band(arm, 12.27, 11.0, 0.005, main, 14, profile=((0, -0.004), (0.06, 0.95), (0.94, 1), (1, -0.002)))
        t.strap(arm, [(70, 11.6), (95, 11.6), (120, 11.6)], 0.0085, 0.009, trim, 3)
        t.stamp(arm, 76, 11.6, circle(6, 0.0065), 0.0135, brass, sink=0.006, rigid=True)
        t.stamp(arm, 180, 7.6, box(0.037, 0.05, 3.2, 14), 0.006, dark, dome=0.002, bevel=0.08)
        armhole(t, way, dark, 0.8, 0.0025)
        pts = t.T(way * 8, 0.994, 0.012)
        t.tube([pts[0], pts[0] + (way * 0.004, -0.03, 0.008), pts[0] + (way * 0.01, -0.062, 0.006)], 0.0036, canvas, pts[2], 4)
    shield = [(-0.8, 1), (0.8, 1), (0.86, 0.1), (0.5, -0.65), (0, -1.05), (-0.5, -0.65), (-0.86, 0.1)]
    arm = t.arms[1]
    emblem(t, arm, 90, 3.1, [(shield, 'outfitGold', 0.005), ([(x * 0.82, y * 0.82) for x, y in shield], 'outfitNavy', 0.0065, None), (star(4, 0.6, 0.32), 'outfitSuit', 0.008, None)], 0.036, limit=0.045)
    arm = t.arms[-1]
    for k in range(3): emblem(t, arm, 90, 3.5 - k * 0.5, [([(-1, -0.1), (0, 0.5), (1, -0.1), (1, -0.42), (0, 0.18), (-1, -0.42)], 'outfitGold', 0.005)], 0.03, limit=0.05)
    t.stamp(t.T, t.ux(0.115, 1.236), 1.236, box(0.04, 0.0095, 7, 8), 0.005, canvas)
    for x, w in ((-0.018, 0.012), (0.014, 0.014)): t.stamp(t.T, t.ux(0.115 + x, 1.236), 1.236, box(w, 0.0032, 7, 4), 0.0068, 'leatherDark', sink=0.003, wall=False)
    for k, slot in enumerate(('outfitRibbon', 'outfitGold', 'outfitRoyal')): t.stamp(t.T, -t.ux(0.092 + k * 0.023, 1.236), 1.236, box(0.0105, 0.0085, 8, 4), 0.0055, slot, 0, rigid=True)
    low = [(0, 9, 1.29), (0.08, 27, 1.262), (0.17, 48, 1.295), (0.32, 74, 1.336), (0.45, 98, 1.338), (0.65, 130, 1.3), (1, 180, 1.29)]
    fold_collar(t, 9, low, 1.392, trim, dark, 10)
    yoke_line(t, 1.25, -0.004, dark, 0.0026)
    emblem(t, t.T, 180, 1.108, [(circle(20, 1.0), 'outfitGold', 0.005), (circle(20, 0.9), 'outfitNavy', 0.0065, 0.004), (star(8, 0.8, 0.3), 'outfitSteelLight', 0.0085, 0.005), (star(4, 0.84, 0.24), 'outfitSuit', 0.0115, 0.007), (circle(8, 0.13), 'outfitRibbon', 0.0135, None)], 0.096, limit=0.09)
    for x in (1, -1):
        for k in range(5):
            a = math.radians(-70 + k * 30)
            c, turn = np.array((1.2 * math.cos(a), 1.2 * math.sin(a))), a + math.radians(62)
            tip = lambda l, w: tuple(c + np.array((math.cos(turn) * l - math.sin(turn) * w, math.sin(turn) * l + math.cos(turn) * w)))
            emblem(t, t.T, 180, 1.108, [([tip(-0.24, 0), tip(0, -0.12), tip(0.3, 0), tip(0, 0.12)], 'outfitGold', 0.0055, None)], 0.096, flip=x, limit=0.2)
    return t


def parka():
    cream, shade, steel = 'fur', 'gauzeShade', 'metalLight'
    open_ = lerps([0.55, 0.75, 0.9, 1.02, 1.12, 1.22, 1.32, 1.36], [0.085, 0.07, 0.058, 0.05, 0.05, 0.056, 0.07, 0.08])
    t = Corte(lambda u, y: 0.027 + behind(u, y) + 0.008 * bell(y, 1.18, 0.09) + 0.006 * bell(y, 0.86, 0.08) - 0.004 * bell(y, 1.0, 0.035) + 0.006 * bell(near(u), 14, 9) * (1 - smooth(1.2, 1.3, y)), open_, (0.2, 0.22), coat(0.88, 0.89, 0.66, 0.08), 0.009)
    t.shell([0.58, 0.65, 0.72, 0.785, 0.85, 0.92, 1.0, 1.06, 1.13], lining=cream, arm_lift=bend(0.027, 0.006, 0.0, 11.4), arm=short_arm[:-1] + [11.6], edge_slot=cream, line_to=0.8, cuff_slot=cream)
    t.band(t.T, 0.99, 1.01, 0.006, dark, 26, profile=thin, start=t.edge(1.0) + 3, arc=354 - 2 * t.edge(1.0))
    for way in (-1, 1):
        edge_facing(t, way, 0.585, 1.33, 0.014, 0.006, dark, 9)
        for y in (0.66, 0.79, 0.92, 1.07, 1.18, 1.29): t.stamp(t.T, way * t.ux(t.gap(y) + 0.014, y), y, circle(7, 0.0085), 0.009, steel, dome=0.002, rigid=True, wall=False)
        pocket(t, t.T, way * t.ux(0.158, 0.83), 0.825, 0.054, 0.062, main, dark, steel, 0.012, flap_h=0.6)
        t.strap(t.T, [(way * t.ux(x, y), y) for x, y in ((0.112, 1.12), (0.128, 1.085), (0.138, 1.05))], 0.0085, 0.004, dark, 3)
        arm = t.arms[way]
        cuff_band(t, way, 11.2, 12.45, 0.036, cream, 14, 0.004, 0.012, cream)
        t.band(arm, 9.8, 9.2, 0.0065, 'outfitSteelLight', 14, profile=thin)
        p, n, w = t.T(way * t.ux(t.gap(1.0) + 0.03, 1.0), 1.0, 0.01)
        t.tube([p, p + (way * 0.006, -0.035, 0.01), p + (way * 0.012, -0.07, 0.008)], 0.0038, cream, w, 4)
        t.blob(p + (way * 0.012, -0.076, 0.008), (0.008, 0.01, 0.008), dark, w, None, 2, 2, 3, 6)
    arm = t.arms[1]
    emblem(t, arm, 90, 3.4, [(box(1.0, 1.0, 5, 12), 'outfitNavy', 0.005), ([(-0.86, -0.7), (-0.3, 0.45), (0.0, 0.0), (0.28, 0.62), (0.86, -0.7)], 'outfitSuit', 0.0068, None), (circle(7, 0.2), 'outfitGold', 0.0069, None)], 0.034, limit=0.045)
    t.panel(t.T, lambda y: 136, lambda y: 224, 1.055, 1.085, 8, 1, 0.005, 'outfitSteelLight')
    seam(t, t.T, [(180, 0.59), (180, 0.7), (180, 0.82), (180, 0.97)], dark, 0.003, steps=5)
    hood_down(t, 36, main, cream, 1.145, 0.021, 8, 1.33)
    us = around_neck(27, 12)
    path = [ring_at(u, 0.216, 0.184 if near(u) > 90 else 0.172, 1.377 - 0.024 * max(0, math.cos(math.radians(u))) ** 2) for u in us]
    fur_ring(t, path, 0.036, (cream, cream, cream, 'gauze', shade), [neck_skin(0.08)(p, 0) for p in path], 7, 0.2, random.Random(18))
    return t


skin_slot = 'outfitPlush'


pieces = {6: couro, 7: jeans, 8: colegial, 9: bomber, 10: acolchoado, 11: cortavento, 12: blazer, 13: jaleco, 14: punk, 15: cardiga, 16: chuva, 17: militar, 18: parka}
tints = {6: (48, 44, 50), 7: (78, 112, 164), 8: (30, 92, 72), 9: (118, 36, 62), 10: (244, 124, 60), 11: (34, 160, 166), 12: (62, 72, 112), 13: (238, 240, 244), 14: (82, 84, 104), 15: (208, 150, 62), 16: (250, 202, 48), 17: (106, 114, 72), 18: (166, 54, 48)}
others = {6: (40, 92, 62), 7: (46, 46, 54), 8: (116, 28, 52), 9: (38, 52, 106), 10: (112, 62, 172), 11: (222, 56, 148), 12: (226, 200, 156), 13: (246, 146, 184), 14: (212, 48, 50), 15: (64, 160, 84), 16: (52, 190, 184), 17: (138, 144, 156), 18: (38, 52, 106)}
sleeves = {6: main, 7: main, 8: 'outfitCream', 9: main, 10: main, 11: main, 12: main, 13: main, 15: main, 16: main, 17: main, 18: main}
shirt_tones = [(236, 236, 240), (206, 60, 58), (70, 112, 214), (250, 208, 58), (52, 56, 70)]
pants_tones = [(66, 88, 138), (74, 70, 72), (150, 126, 90), (52, 60, 56)]


text_ = open(os.path.join(root, 'Assets/Ilhado/Scripts/Player/CharacterLookClothes.cs'), encoding='utf8').read()
for k, c in enumerate(re.findall(r'new Color32\((\d+), (\d+), (\d+)', text_)): slot_colors[100 + k] = tuple(map(int, c))
sleeveless = (14,)


def snipped(items):
    arms_ = [bone[n + s] for n in ('Arm', 'Forearm', 'Hand') for s in 'LR']
    for item in items:
        if item['tag'] != 'Shirt': continue
        keep = item['w'][item['t']][:, :, arms_].sum(2).min(1) < 0.75
        item['t'], item['c'] = item['t'][keep], item['c'][keep]
    return items


def wearing(index, color, shirt=64, pants=0, tops=0, legs=0, hair=1):
    tinted(color)
    c, d = np.array(shirt_tones[tops], float), np.array(pants_tones[legs], float)
    for k, base in ((16, c), (19, d)): slot_colors[k], slot_colors[k + 1], slot_colors[k + 2] = tuple(base), tuple(base * 0.8), tuple(base * 0.62)
    long = shirt in (65, 66, 67, 68, 69, 72)
    paint = {'tronco': [(0, 0.95, 'pants'), (0.95, 9, 'shirt')], 'braco': [(0.02 if long else 0.34, 9, 'shirt')], 'perna': [(-9, 9, 'pants')]}
    items = person(paint, hair, [('Shirt', shirt), ('Pants', pants), ('FootRight', 0), ('FootLeft', 0)])
    return (items if index in sleeveless else snipped(items)) + [dressed(meshes[index])]


meshes = {}


def build(index):
    if index not in meshes: meshes[index] = pieces[index]().finish()
    return meshes[index]


def many(which):
    from multiprocessing import Pool
    missing = [i for i in which if i not in meshes]
    if len(missing) < 2: return [build(i) for i in which]
    with Pool(min(8, len(missing))) as pool: meshes.update(zip(missing, pool.map(build, missing)))


def arm_view(p, side):
    c, _, w, d, _ = arm_station(side, arm_row(p[1]))
    x, z = p[0] - c[0], p[2] - c[2]
    size = math.hypot(x, z)
    r = (abs(x / w) ** 2.2 + abs(z / d) ** 2.2) ** (-1 / 2.2) * size if size > 1e-6 else 0
    up = p[1] - arm_end
    return view_spot(side, max(-0.014, up * shrink if up < 0.2 else 0.2 * shrink + (up - 0.2) * 1.3), math.atan2(-side * z, side * x), (size - r) * shrink)


def sleeve(t, side, slot, high=1.11):
    names = [bone[n + tag(side)] for n in ('Arm', 'Forearm', 'Hand')]
    out, moved = Traje(), {}
    out.crease = t.crease
    for a, b, c, s in t.faces:
        if any(t.points[k][0] * side < 0.15 or not 0.755 < t.points[k][1] < high or t.skins[k][names].sum() < 0.97 for k in (a, b, c)): continue
        for k in (a, b, c):
            if k not in moved: moved[k] = out.add(arm_view(t.points[k], side), 'Rig')
        out.faces.append((moved[a], moved[b], moved[c], s))
    axis, wrist = view_elbow * (side, 1, 1), view_wrist * (side, 1, 1)
    reach = max((out.points[m] - wrist) @ axis for k, m in moved.items() if k in t.arm_ids)
    before = None
    lift = max(0.008, t.lift_a(90, 6.2) * shrink)
    for distance, grow in ((reach - 0.022, 0.8), (reach + 0.016, 1), (max(0.36, reach + 0.05), 1.06), (0.455, 1.06)):
        ring = [out.add(view_spot(side, distance, math.tau * k / 14, lift * grow), 'Rig') for k in range(14)]
        if before: out.bridge(before, ring, slot)
        before = ring
    mesh = out.finish()
    mesh['w'] = np.tile(one('Rig'), (len(mesh['p']), 1))
    return mesh


def group_number(name):
    text_ = open(os.path.join(root, 'Assets/Ilhado/Scripts/Player/CharacterModel.cs'), encoding='utf8').read()
    return re.findall(r'\w+', re.search(r'enum CharacterPartGroup : byte\s*\{(.*?)\}', text_, re.S).group(1)).index(name)


def family(index):
    t = pieces[index]()
    out = [(group_number('CosmeticJacket'), index, t.finish())]
    if index in sleeves: out += [(group_number('ViewSleeveRight' if side > 0 else 'ViewSleeveLeft'), 100 + index, sleeve(t, side, sleeves[index])) for side in (1, -1)]
    return out


def export():
    from multiprocessing import Pool
    from TRAJE_exporta import pack
    with Pool(8) as pool: sets = [part for parts in pool.map(family, sorted(pieces)) for part in parts]
    for group, variant, mesh in sets: print(group, variant, len(mesh['t']), 'tri', 'fundo %.3f' % mesh['p'][(mesh['p'][:, 1] > 1.12) & (mesh['p'][:, 1] < 1.32), 2].min() if variant < 100 else '')
    pack(os.path.join(root, 'Assets/Ilhado/Modelos/COSM/pecas_jaquetas.bytes'), sets)
    cells = []
    for index in sorted(sleeves):
        tinted(tints[index])
        items = []
        for side, name, group in ((1, 'ViewArmRight', 'ViewSleeveRight'), (-1, 'ViewArmLeft', 'ViewSleeveLeft')):
            arm, away = library[name, 0], np.array((side * 0.13, 0, 0))
            items.append(dict(p=arm['p'] + away, n=arm['n'], w=arm['w'], t=arm['t'], c=np.array([skin_tone] * len(arm['t']), float)))
            view = next(mesh for g, v, mesh in sets if g == group_number(group) and v == 100 + index)
            items.append(dict(dressed(view), p=view['p'] + away))
        cells.append((items, dict(yaw=158, pitch=34, center=(0, -0.05, -0.16), span=0.44, size=(400, 320), floor=False)))
    sheet('shots/mangas_jaquetas.png', shoot_all(cells, 6), 4)


views = ((0, 5), (38, 9), (90, 5), (180, 7))


def showcase(which):
    many(which)
    jobs, labels = [], []
    for yaw in (28, 200):
        for index in which:
            k = index % 5
            items = place(wearing(index, tints[index], (64, 69, 72, 67, 71)[k], (0, 2, 5, 0, 3)[k], k, index % 4, 1))
            jobs.append((items, dict(yaw=yaw, pitch=8, size=(290, 400), span=1.36, center=(0, 0.98, 0))))
            labels.append('%d %s' % (index, pieces[index].__name__))
    sheet('shots/vitrine_jaquetas.png', shoot_all(jobs, 6), 7, labels)


def photo(index, mode, tag_=''):
    build(index)
    print(index, pieces[index].__name__, len(meshes[index]['t']), 'tri', len(meshes[index]['p']), 'pontos')
    name = 'shots/jaq%02d_%s%s.png' % (index, mode, tag_)
    k = index % 5
    if mode == 'vista':
        items = place(wearing(index, tints[index], (64, 69, 72, 67, 71)[k], (0, 2, 5, 0, 3)[k], k, index % 4, (1, 16, 22)[index % 3]))
        sheet(name, shoot_all([(items, dict(yaw=y, pitch=p, size=(470, 640), span=1.62, center=(0, 1.03, 0))) for y, p in views], 4), 4)
    elif mode == 'perto':
        items = place(wearing(index, tints[index], 64, 0, k, index % 4))
        jobs = [(items, dict(yaw=y, pitch=p, size=(620, 620), span=s, center=c)) for y, p, s, c in ((14, 8, 0.72, (0, 1.12, 0)), (200, 12, 0.76, (0, 1.08, 0)), (30, -28, 0.8, (0, 1.0, 0)))]
        sheet(name, shoot_all(jobs), 3)
    elif mode == 'duas':
        a = place(wearing(index, tints[index], (64, 69, 72, 67, 71)[k], (0, 2, 5, 0, 3)[k], k, index % 4, (1, 16, 22)[index % 3]))
        b = place(wearing(index, others[index], (69, 64, 71, 64, 65)[k], (3, 0, 1, 8, 0)[k], (k + 2) % 5, (index + 1) % 4, (22, 1, 16)[index % 3]))
        sheet(name, shoot_all([(items, dict(yaw=y, pitch=p, size=(400, 560), span=1.66, center=(0, 1.02, 0))) for items in (a, b) for y, p in views], 8), 4)
    elif mode == 'poses':
        people = wearing(index, tints[index], 69, 0, k, index % 4)
        jobs = [(place(people, q), dict(yaw=y, pitch=p, size=(430, 430), span=s, center=c)) for q, y, p, s, c in (('correndo', 50, 8, 1.8, (0, 0.9, 0)), ('correndo2', 215, 8, 1.8, (0, 0.9, 0)), ('agachado', 35, 8, 1.5, (0, 0.62, 0)), ('deitado', 60, 22, 2.0, (0, 0.2, -0.3)), ('sentado', 50, 10, 1.5, (0, 1.05, 0.15)), ('mirando', 25, 8, 1.5, (0, 1.05, 0)), ('sentado', 150, 14, 1.5, (0, 1.0, 0.1)), ('agachado', 200, 8, 1.5, (0, 0.62, 0)))]
        sheet(name, shoot_all(jobs, 8), 4)
    elif mode == 'corpos':
        people = wearing(index, tints[index], 69, 0, k, index % 4)
        jobs = [(place(people, 'parado', b), dict(yaw=y, pitch=8, size=(300, 440), span=1.6, center=(0, 1.02, 0))) for y in (28, 205) for b in range(7)]
        sheet(name, shoot_all(jobs, 8), 7)


if __name__ == '__main__' and sys.argv[1:] == ['exporta']: export()
elif __name__ == '__main__' and sys.argv[1:] == ['vitrine']: showcase(sorted(pieces))
elif __name__ == '__main__':
    which = [int(x) for x in sys.argv[1].split(',')] if len(sys.argv) > 1 and sys.argv[1] != 'todas' else sorted(pieces)
    many(which)
    for mode in (sys.argv[2] if len(sys.argv) > 2 else 'vista').split(','):
        for index in which: photo(index, mode)
