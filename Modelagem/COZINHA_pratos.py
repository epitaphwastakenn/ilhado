import sys
from COZINHA_kit import *

quarter = math.pi / 2


def pizza(toppings, seed):
    def build():
        parts = []
        for i in range(4):
            a0, a1 = i * quarter + 0.03, (i + 1) * quarter - 0.03
            def paint(c, n):
                d = math.hypot(c.x, c.y)
                if d > 0.147 or c.z < 0.006: return mottle(crust, 55, seed)(c, n)
                if d > 0.136: return mottle(sauce, 70, seed)(c, n)
                return mottle(['BlossomYellow', 'Gold', 'BlossomYellow', 'Gold'], 75, seed)(c, n)
            pieces = [wedge([(0.006, 0.013), (0.05, 0.014), (0.095, 0.014), (0.136, 0.013), (0.147, 0.02), (0.157, 0.026), (0.167, 0.022), (0.172, 0.011)], a0, a1, paint, 7, bump=0.004, seed=i)]
            middle = (a0 + a1) / 2
            for k, (d, off) in enumerate([(0.05, 0.0), (0.09, -0.42), (0.092, 0.42), (0.12, -0.5), (0.122, 0.5)]):
                a = middle + off
                made = toppings[(k + i) % len(toppings)]((math.cos(a) * d, math.sin(a) * d, 0.015), (i * 7 + k * 3) % 11 + seed)
                pieces += made if isinstance(made, list) else [made]
            for k, (d, off) in enumerate([(0.07, 0.25), (0.108, -0.2), (0.125, 0.3)]): pieces.append(ball((math.cos(middle + off) * d, math.sin(middle + off) * d, 0.0145), (0.012, 0.009, 0.0018), ['PlasterOchre', 'ScorpionAmber', 'BirchLeafGold'][(k + i) % 3], 1, 0.3, (0, 0, k * 50 + i * 30), k + i))
            parts.append(join('Porcao%d' % i, pieces))
        return parts
    return build


def salami(p, s): return lathe([(0, -0.002), (0.017, -0.002), (0.018, 0.004), (0.0145, 0.005), (0, 0.004)], ['TimberRed', 'RoofRed', 'TimberRed'], 11, p, (4, 3, s * 30))
def beef(p, s): return ball((p[0], p[1], p[2] + 0.004), (0.014, 0.011, 0.008), roast, 1, 0.5, (0, 0, s * 40), s)
def basil(p, s): return leaf((p[0], p[1], p[2] + 0.005), 0.012, green, s, (8, 0, s * 50), 0.15, 0.002, 7)
def fungus(p, s): return [box((0.026, 0.009, 0.006), (p[0], p[1], p[2] + 0.004), ['MushroomCream', 'LogEnd'], (0, 0, s * 47), 0), ball((p[0], p[1], p[2] + 0.006), (0.016, 0.013, 0.005), ['BirchBark', 'LogEnd', 'MushroomCream'], 1, 0, (0, 0, s * 47))]
def tomato(p, s): return [lathe([(0, 0), (0.017, 0), (0.017, 0.005), (0.013, 0.006), (0, 0.005)], 'Red', 9, p, (3, 0, s * 20), rows=lambda k: 'CrabRed' if k >= 3 else 'Red')]
def chili(p, s): return torus(0.011, 0.0038, (p[0], p[1], p[2] + 0.003), ['LeafMid', 'GrassMid'], (0, 0, s * 30), 8, 4)
def ring(p, s): return torus(0.014, 0.003, (p[0], p[1], p[2] + 0.003), ['White', 'FleaLight', 'White'], (0, 0, 0), 9, 4)
def fillet(p, s): return ball((p[0], p[1], p[2] + 0.005), (0.018, 0.009, 0.007), ['PlasterPeach', 'PlasterPink', 'PlasterCream'], 1, 0.3, (0, 0, s * 37), s)
def olive(p, s): return torus(0.006, 0.0036, (p[0], p[1], p[2] + 0.003), 'ClothBlack', (0, 0, 0), 7, 4)
def egg(p, s): return [lathe([(0, 0), (0.021, 0), (0.019, 0.004), (0, 0.005)], ['White', 'CharLace'], 11, p, (0, 0, s * 20)), ball((p[0], p[1], p[2] + 0.006), (0.009, 0.009, 0.006), 'BlossomYellow', 1)]
def blob(p, s): return ball((p[0], p[1], p[2] + 0.001), (0.018, 0.016, 0.004), ['PlasterCream', 'CharLace'], 1, 0.3, (0, 0, s * 20), s)


def loaf(scale=1.0, pos=(0, 0, 0), turn=(0, 0, 0), cut=False, half=None):
    def shape(c, n):
        if n.z < -0.6 and half != 'top': return 'PlasterOchre'
        return mottle(['ScorpionAmber', 'PlasterOchre', 'ScorpionAmber', 'Sandstone', 'LogLight'], 45)(c, n)
    return ball(pos, (0.085 * scale, 0.045 * scale, 0.036 * scale), shape, 3, 0.05, turn, 2, -0.55 if half != 'top' else -0.2)


def sandwich(layers, r=(0.08, 0.05), seeds=0, wood=True):
    def build():
        z = 0.008 if wood else 0
        pieces = [box((0.25, 0.16, 0.014), (0, 0, 0.007), ['PlankLight', 'LogLight', 'PlankLight'], bevel=0.006)] if wood else []
        z = 0.014 if wood else 0
        pieces.append(ball((0, 0, z + 0.011), (r[0], r[1], 0.02), lambda c, n: 'DuneLight' if n.z > 0.75 else mottle(crust, 45)(c, n), 2, 0.03, floor=-0.55))
        z += 0.02
        for layer in layers:
            made, step = layer(z, r)
            pieces += made
            z += step
        pieces.append(ball((0, 0, z + 0.004), (r[0] * 1.02, r[1] * 1.04, 0.034), lambda c, n: 'DuneLight' if n.z < -0.6 else mottle(['ScorpionAmber', 'PlasterOchre', 'ScorpionAmber', 'Sandstone'], 45)(c, n), 3, 0.05, floor=-0.1))
        for x, y, a, _ in scatter(seeds, r[1] * 0.75, 3): pieces.append(ball((x * r[0] / r[1], y, z + 0.004 + 0.034 * math.sqrt(max(0.1, 1 - (x / r[1]) ** 2 - (y / r[1]) ** 2)) ), (0.004, 0.0024, 0.002), 'PlasterCream', 1, 0, (0, 0, a)))
        return [join('Corpo', pieces)]
    return build


def l_cheese(z, r): return [box((r[0] * 2.02, r[1] * 2.02, 0.005), (0, 0, z + 0.003), cheese, (0, 0, 9), 0.002), ball((r[0] * 0.62, -r[1] * 1.0, z - 0.004), (0.014, 0.006, 0.014), 'BlossomYellow', 1), ball((-r[0] * 0.5, -r[1] * 1.0, z - 0.002), (0.01, 0.005, 0.011), 'Gold', 1)], 0.006
def l_meat(z, r): return [ball((0, 0, z + 0.009), (r[0] * 1.06, r[1] * 1.08, 0.013), roast, 2, 0.12, seed=4)], 0.019
def l_slices(z, r): return [ball((x * r[0], y * 0.01 - 0.006, z + 0.008 + k * 0.003), (r[0] * 0.42, r[1] * 1.1, 0.008), ['Clay', 'WoodDark', 'PlasterPink', 'Clay'] if k % 2 else roast, 2, 0.25, (8 * y, 10 * x, 20 * k), k) for k, (x, y) in enumerate([(-0.55, 1), (0.0, -1), (0.55, 1)])], 0.019
def l_lettuce(z, r): return [leaf((x * r[0], y * r[1], z + 0.003), r[1] * 0.72, green, k, (0, 0, k * 40), 0.16, 0.003) for k, (x, y) in enumerate([(-0.55, -0.3), (0.5, -0.35), (0.0, 0.3)])], 0.008
def l_tomato(z, r): return [lathe([(0, 0), (r[1] * 0.62, 0), (r[1] * 0.62, 0.006), (0, 0.006)], ['Red', 'CrabRed', 'Red'], 14, (x * r[0], y * r[1], z)) for x, y in [(-0.5, -0.35), (0.48, -0.38), (0, 0.3)]], 0.007
def l_onion(z, r): return [torus(r[1] * 0.45, 0.003, (x * r[0], y * r[1], z + 0.003), ['White', 'FleaLight'], sides=12, tube=5) for x, y in [(-0.45, -0.4), (0.45, -0.4), (0, 0.3)]], 0.005


def toast(top, extra=None):
    def build():
        pieces = plate(0.11, 'ClothWhite', 'ClothBlue')
        for k, (x, y, a, t) in enumerate([(-0.02, 0.022, 12, 0), (0.018, -0.02, -16, 20)]):
            z = 0.017 + k * 0.02
            pieces.append(box((0.1, 0.085, 0.017), (x, y, z), lambda c, n: mottle(['PlasterOchre', 'DuneLight', 'ScorpionAmber'], 60)(c, n) if abs(n.z) > 0.8 else 'LogLight', (t * 0.4, 0, a), 0.011, 2))
            pieces.append(ball((x, y, z + 0.009), (0.04, 0.032, 0.005), top, 2, 0.25, (t * 0.4, 0, a), k))
        if extra: pieces += extra()
        return [join('Corpo', pieces)]
    return build


def grilled():
    pieces = plate(0.115, 'ClothWhite', 'ClothRed')
    for k, x in enumerate((-0.036, 0.036)):
        stripes = lambda c, n: 'LogEnd' if n.z > 0.7 and c.length < 0.02 else 'WoodLight' if n.z > 0.5 and int((c.y + 1) * 90) % 3 == 0 else mottle(['PlasterOchre', 'ScorpionAmber', 'PlasterOchre'], 50)(c, n)
        pieces.append(ball((x, 0, 0.018), (0.034, 0.082, 0.017), stripes, 3, 0.04, (0, 0, 7 - 14 * k), floor=-0.6))
    pieces.append(box((0.026, 0.026, 0.01), (-0.03, -0.01, 0.038), ['BlossomYellow', 'LureGlow'], (6, 8, 25), 0.003))
    pieces.append(ball((-0.03, -0.012, 0.033), (0.027, 0.03, 0.003), 'BirchLeafGold', 2, 0.3))
    return [join('Corpo', pieces)]


def buns():
    pieces = [lathe([(0, 0), (0.075, 0), (0.105, 0.03), (0.11, 0.034), (0.1, 0.034), (0.074, 0.01), (0, 0.009)], ['Hay', 'HayDark', 'Hay', 'Rope'], 20)]
    for k, (x, y, z) in enumerate([(0.045, 0, 0.035), (-0.022, 0.04, 0.035), (-0.024, -0.04, 0.036), (0.006, 0.004, 0.075), (0.05, -0.052, 0.045), (-0.062, 0.002, 0.042)]): pieces.append(ball((x, y, z), 0.032 if k < 4 else 0.027, ['PlasterOchre', 'BirchLeafGold', 'DuneLight', 'PlasterOchre', 'ScorpionAmber'], 2, 0.14, seed=k, freq=3))
    return [join('Corpo', pieces)]


def cake(body, icing, extra=None, drip=True, height=0.07):
    def build():
        parts = [join('Base', plate(0.155, 'ClothWhite', 'Brass'))]
        for i in range(4):
            a0, a1 = i * quarter + 0.035, (i + 1) * quarter - 0.035
            def paint(c, n):
                if c.z > height * 0.86: return mottle(icing, 50)(c, n)
                if height * 0.42 < c.z < height * 0.56: return icing[0]
                return mottle(body, 90)(c, n)
            pieces = [wedge([(0.004, height * 0.84), (0.04, height * 0.84), (0.08, height * 0.84), (0.118, height * 0.84), (0.122, height * 0.45)], a0, a1, paint, 7, (0, 0, 0.008))]
            def cap(c, n): return icing[0]
            pieces.append(wedge([(0.003, 0.014), (0.06, 0.015), (0.11, 0.014), (0.124, 0.009)], a0 - 0.01, a1 + 0.01, cap, 7, (0, 0, 0.008 + height * 0.82), 0.002, i))
            if drip:
                for k in range(4):
                    a, long = a0 + (a1 - a0) * (k + 0.5) / 4, 0.014 + 0.011 * ((k * 7 + i * 3) % 4) / 3
                    pieces.append(ball((math.cos(a) * 0.119, math.sin(a) * 0.119, 0.008 + height * 0.86 - long * 0.5), (0.0085, 0.0085, long), cap, 1, 0, (0, 0, math.degrees(a))))
            if extra: pieces += extra(i, (a0 + a1) / 2, height + 0.016)
            parts.append(join('Porcao%d' % i, pieces))
        return parts
    return build


def carrot_top(i, a, z):
    x, y = math.cos(a) * 0.08, math.sin(a) * 0.08
    return [ball((x, y, z + 0.004), (0.02, 0.007, 0.006), ['ClothOrange', 'JumpOrange'], 1, 0, (0, 0, math.degrees(a))), leaf((x * 1.28, y * 1.28, z + 0.003), 0.01, green, i, (10, 0, 0), 0.25, 0.002, 7)]


def berry_top(i, a, z):
    x, y = math.cos(a) * 0.085, math.sin(a) * 0.085
    return [ball((x, y, z + 0.008), (0.017, 0.017, 0.016), ['ClothWhite', 'CharLace'], 1, 0.1), ball((x, y, z + 0.026), (0.011, 0.011, 0.014), ['Red', 'Berry'], 1), leaf((x, y, z + 0.037), 0.007, green, i, (0, 0, 0), 0.2, 0.0015, 6)]


def pie(fill, lattice=True, extra=None):
    def build():
        tin = lathe([(0, 0), (0.115, 0), (0.15, 0.036), (0.156, 0.037), (0.152, 0.04), (0.144, 0.037), (0.11, 0.005), (0, 0.004)], ['MetalPlate', 'SteelGrayLight', 'MetalPlate'], 24)
        parts = [join('Base', [tin])]
        for i in range(4):
            a0, a1 = i * quarter + 0.03, (i + 1) * quarter - 0.03
            def paint(c, n):
                d = math.hypot(c.x, c.y)
                return mottle(fill, 70)(c, n) if n.z > 0.3 and d < 0.128 else mottle(crust, 50)(c, n)
            pieces = [wedge([(0.005, 0.036), (0.05, 0.037), (0.09, 0.037), (0.126, 0.036), (0.133, 0.043), (0.143, 0.045), (0.15, 0.037)], a0, a1, paint, 9, (0, 0, 0.005), 0.003, i)]
            for k in range(4):
                a = a0 + (a1 - a0) * (k + 0.5) / 4
                pieces.append(ball((math.cos(a) * 0.141, math.sin(a) * 0.141, 0.047), (0.011, 0.016, 0.009), crust, 1, 0.1, (0, 0, math.degrees(a)), k))
            if lattice:
                for k in range(3):
                    u = 0.032 + 0.036 * k
                    for flip in (0, 1):
                        reach = math.sqrt(0.131 ** 2 - u * u)
                        a = i * quarter
                        ends = [(u, 0.006), (u, reach)] if flip == 0 else [(0.006, u), (reach, u)]
                        turned = [(math.cos(a) * x - math.sin(a) * y, math.sin(a) * x + math.cos(a) * y) for x, y in ends]
                        pieces.append(rod([(x, y, 0.0445 + 0.003 * flip) for x, y in [turned[0], ((turned[0][0] + turned[1][0]) / 2, (turned[0][1] + turned[1][1]) / 2), turned[1]]], 0.0065, crust, 4, 0.6))
            if extra: pieces += extra(i, (a0 + a1) / 2, 0.046)
            parts.append(join('Porcao%d' % i, pieces))
        return parts
    return build


def cream(i, a, z): return [ball((math.cos(a) * 0.075, math.sin(a) * 0.075, z + 0.006), (0.021, 0.021, 0.013), ['White', 'CharLace'], 2, 0.2, seed=i), ball((math.cos(a) * 0.075, math.sin(a) * 0.075, z + 0.02), (0.009, 0.009, 0.009), 'White', 1)]


def cookies():
    pieces = plate(0.1, 'PlasterMint', 'White')
    for k, (x, y, z, t) in enumerate([(-0.04, 0.02, 0.014, 0), (0.035, 0.03, 0.014, 0), (0.0, -0.04, 0.014, 0), (0.0, 0.01, 0.028, 8), (0.052, -0.028, 0.024, 24)]):
        pieces.append(lathe([(0, 0), (0.032, 0), (0.036, 0.005), (0.031, 0.011), (0, 0.013)], ['PlasterOchre', 'DuneLight', 'ScorpionAmber'], 14, (x, y, z), (t, 0, k * 50)))
        for m in range(4): pieces.append(ball((x + math.cos(m * 1.7 + k) * 0.018, y + math.sin(m * 1.7 + k) * 0.018, z + 0.012), 0.0045, choco, 1))
    return [join('Corpo', pieces)]


def truffles():
    pieces = [box((0.15, 0.12, 0.008), (0, 0, 0.004), 'PlasterPink', bevel=0.003)]
    for k, (x, y, z) in enumerate([(-0.042, 0.026, 0), (0.0, 0.03, 0), (0.042, 0.026, 0), (-0.022, -0.02, 0), (0.024, -0.02, 0)]):
        pieces.append(lathe([(0, 0), (0.014, 0), (0.021, 0.013), (0.018, 0.013), (0, 0.006)], ['ClothRed', 'White'][k % 2], 12, (x, y, 0.008), shape=lambda p, a, i: p * (1.08 if int(a * 12 / tau) % 2 else 0.97) if i > 1 else p))
        pieces.append(ball((x, y, 0.027), 0.0165, choco, 2))
        for m in range(7): pieces.append(rod([(x + math.cos(m * 2.4) * 0.011, y + math.sin(m * 2.4) * 0.011, 0.0385 + 0.002 * (m % 2)), (x + math.cos(m * 2.4 + 0.5) * 0.013, y + math.sin(m * 2.4 + 0.5) * 0.013, 0.0375)], 0.0016, ['Leather', 'PlankDark'][m % 2], 4))
    return [join('Corpo', pieces)]


def pancakes():
    pieces = plate(0.118, 'ClothWhite', 'ClothBlue')
    for k in range(5): pieces.append(lathe([(0, 0), (0.072, 0), (0.079, 0.006), (0.073, 0.012), (0, 0.0125)], lambda c, n: 'PlasterCream' if abs(n.z) < 0.6 else mottle(['ScorpionAmber', 'WoodLight', 'ScorpionAmber', 'PlasterOchre'], 45)(c, n), 20, (0.005 * math.sin(k * 2.3), 0.005 * math.cos(k * 3.1), 0.007 + 0.0125 * k)))
    z = 0.0705
    pieces.append(ball((0, 0, z), (0.045, 0.038, 0.004), ['BirchLeafGold', 'ScorpionAmber'], 2, 0.3))
    for a, long in [(0.3, 0.03), (2.2, 0.02), (4.1, 0.034), (5.2, 0.018)]: pieces.append(ball((math.cos(a) * 0.077, math.sin(a) * 0.077, z - long * 0.7), (0.0085, 0.0085, long), 'BirchLeafGold', 1))
    for a in (0.3, 2.2, 4.1, 5.2): pieces.append(rod([(math.cos(a) * 0.03, math.sin(a) * 0.03, z + 0.001), (math.cos(a) * 0.077, math.sin(a) * 0.077, z - 0.001)], 0.008, 'BirchLeafGold', 6, 0.4))
    pieces.append(box((0.027, 0.027, 0.013), (0, 0, z + 0.009), ['LureGlow', 'BlossomYellow'], (5, 4, 30), 0.003))
    return [join('Corpo', pieces)]


def omelet():
    pieces = plate(0.118, 'ClothWhite', 'GrassDark')
    pieces.append(ball((0, 0.004, 0.02), (0.085, 0.044, 0.023), ['BlossomYellow', 'Gold', 'BirchLeafGold', 'BlossomYellow', 'ScorpionAmber'], 3, 0.12, (0, 0, 8), floor=-0.6))
    pieces.append(ball((0, -0.03, 0.014), (0.07, 0.014, 0.009), cheese, 2, 0.3, (0, 0, 8)))
    for x, y, a, _ in scatter(9, 0.05, 5): pieces.append(rod([(x, y * 0.5, 0.043 - abs(x) * 0.18), (x + 0.005, y * 0.5 + 0.002, 0.044 - abs(x) * 0.18)], 0.0024, 'LeafMid', 5))
    return [join('Corpo', pieces + [tomato((0.08, 0.055, 0.016), 1)[0], tomato((0.055, 0.072, 0.018), 2)[0]])]


def fried_egg():
    pieces = [lathe([(0, 0), (0.07, 0), (0.088, 0.022), (0.083, 0.022), (0.066, 0.006), (0, 0.005)], iron, 20), rod([(0.082, 0, 0.018), (0.13, 0, 0.026), (0.19, 0, 0.03)], [0.007, 0.008, 0.01], ['WoodDark', 'BarkDark'], 7, 0.7)]
    pieces.append(lathe([(0, 0.005), (0.056, 0.005), (0.059, 0.008), (0.05, 0.011), (0, 0.012)], lambda c, n: 'PlasterOchre' if math.hypot(c.x, c.y) > 0.05 else 'White', 20, shape=lambda p, a, k: Vector((p.x * (1 + 0.14 * math.sin(a * 3) + 0.06 * math.sin(a * 7)), p.y * (1 + 0.14 * math.sin(a * 3) + 0.06 * math.sin(a * 7)), p.z))))
    pieces.append(ball((0.006, 0.004, 0.014), (0.02, 0.02, 0.013), ['Gold', 'LifeVest', 'Gold'], 2))
    return [join('Corpo', pieces)]


def fries():
    pieces = [lathe([(0, 0), (0.034, 0), (0.05, 0.085), (0.046, 0.085), (0.031, 0.006), (0, 0.006)], 'ClothRed', 4, turn=(0, 0, 45), shape=lambda p, a, k: Vector((p.x, p.y, p.z)), rows=lambda k: 'White' if k == 2 else 'ClothRed')]
    rng = random.Random(4)
    for k in range(19):
        x, y = (k % 5 - 2) * 0.0125, (k // 5 - 1.5) * 0.013
        long = 0.075 + rng.random() * 0.035
        pieces.append(box((0.0092, 0.0092, long), (x * 1.15, y * 1.15, 0.035 + long * 0.5), ['BlossomYellow', 'BirchLeafGold', 'PlasterOchre'], (-y * 480 + rng.uniform(-5, 5), x * 420 + rng.uniform(-5, 5), rng.uniform(0, 90)), 0.0015, 1))
    return [join('Corpo', pieces)]


def mash():
    pieces = bowl(0.085, 0.055, 'PlasterSky', pale, 0.8, 'White')
    pieces.append(ball((0, 0, 0.045), (0.07, 0.07, 0.034), ['PlasterCream', 'DuneLight', 'PlasterCream'], 3, 0.22, freq=3))
    pieces += [ball((0, 0, 0.075), (0.028, 0.025, 0.005), 'LureGlow', 2, 0.25), box((0.02, 0.02, 0.009), (0.002, 0, 0.082), 'BlossomYellow', (8, 0, 20), 0.003)]
    return [join('Corpo', pieces + [basil((0.03, -0.03, 0.065), 3)])]


def baked_potato():
    pieces = plate(0.11, 'ClothWhite', 'TimberRed')
    for k, (x, a) in enumerate([(-0.036, 12), (0.04, -14)]):
        pieces.append(ball((x, 0, 0.028), (0.034, 0.062, 0.03), ['WoodLight', 'LogLight', 'WoodLight', 'PlankDark'], 2, 0.14, (0, 0, a), k))
        pieces.append(ball((x, 0, 0.052), (0.017, 0.045, 0.012), ['PlasterCream', 'DuneLight'], 2, 0.3, (0, 0, a), k))
        pieces.append(ball((x, -0.004, 0.061), (0.014, 0.034, 0.007), cheese, 2, 0.35, (0, 0, a), k + 3))
        for m in range(5): pieces.append(rod([(x + 0.005 * math.sin(m * 2), 0.024 - m * 0.012, 0.067), (x + 0.005 * math.sin(m * 2) + 0.004, 0.026 - m * 0.012, 0.068)], 0.0022, 'LeafMid', 5))
    return [join('Corpo', pieces)]


def popcorn():
    pieces = [lathe([(0, 0), (0.042, 0), (0.06, 0.1), (0.056, 0.1), (0.05, 0.075), (0, 0.075)], 'White', 16, rows=None)]
    work = pieces[0].data
    names = [m.name for m in work.materials]
    work.materials.append(swatch('ClothRed'))
    for p in work.polygons:
        if abs(p.normal.z) < 0.5 and int((math.atan2(p.center.y, p.center.x) + math.pi) / tau * 16) % 2: p.material_index = len(work.materials) - 1
    for k, (x, y, a, rng) in enumerate(scatter(26, 0.05, 8)):
        z = 0.1 + 0.03 * (1 - (x * x + y * y) / 0.0025)
        pieces.append(ball((x, y, z), 0.0125, ['CharLace', 'PlasterCream', 'White', 'LureGlow'], 1, 0.9, (a, a, 0), k, freq=3.5))
    return [join('Corpo', pieces)]


def tapioca():
    pieces = plate(0.112, 'PlasterMint', 'White')
    def half(p, a, k): return Vector((p.x, abs(p.y) * 0.95, p.z + abs(p.y) * 0.05))
    for k in (0, 1): pieces.append(lathe([(0, 0), (0.08, 0), (0.084, 0.005), (0.08, 0.01), (0, 0.011)], ['White', 'CharLace'], 20, (0, -0.035, 0.011 + 0.017 * k), (0, 0, 0), None if False else (lambda p, a, i: Vector((p.x, p.y * 0.62 + 0.03, p.z)))))
    pieces.append(ball((0, -0.03, 0.022), (0.066, 0.034, 0.009), cheese, 2, 0.3))
    for k in range(5): pieces.append(ball((-0.05 + 0.025 * k, -0.052 - 0.006 * math.sin(k * 1.6), 0.023), (0.009, 0.007, 0.006), 'BlossomYellow', 1, 0.3, seed=k))
    return [join('Corpo', pieces)]


def soup(dish, fill, chunks, seed=1, glow=False):
    def build():
        pieces = bowl(0.095, 0.062, dish, fill, 0.84, 'White')
        for k, (x, y, a, _) in enumerate(scatter(9, 0.062, seed)):
            made = chunks[k % len(chunks)]((x, y, 0.053), k + seed)
            pieces += made if isinstance(made, list) else [made]
        return [join('Corpo', pieces)]
    return build


def c_carrot(p, s): return lathe([(0, -0.003), (0.011, -0.003), (0.011, 0.004), (0, 0.005)], ['ClothOrange', 'JumpOrange'], 9, p, (s * 9 % 25, 0, 0))
def c_potato(p, s): return box((0.018, 0.016, 0.014), (p[0], p[1], p[2]), ['DuneLight', 'LureGlow'], (s * 13, s * 20, s * 31), 0.003, 1)
def c_leaf(p, s): return basil((p[0], p[1], p[2] - 0.002), s)
def c_cream(p, s): return ball((p[0], p[1], p[2] + 0.001), (0.014, 0.009, 0.0025), 'White', 1, 0.2, (0, 0, s * 40))
def c_beet(p, s): return box((0.016, 0.014, 0.012), p, ['Velvet', 'Blood', 'BossDark'], (s * 13, s * 20, s * 31), 0.003, 1)
def c_fish(p, s): return ball((p[0], p[1], p[2] + 0.003), (0.022, 0.014, 0.01), ['PlasterWhite', 'PlasterPeach', 'White'], 1, 0.25, (0, 0, s * 41), s)
def c_meat(p, s): return ball((p[0], p[1], p[2] + 0.003), (0.016, 0.013, 0.011), roast, 1, 0.35, (0, 0, s * 41), s)
def c_tomato(p, s): return tomato(p, s)
def c_ring(p, s): return ring(p, s)
def c_chili(p, s): return chili(p, s)
def c_glow(p, s): return [lathe([(0, 0), (0.006, 0), (0.005, 0.012), (0, 0.012)], 'DeepPale', 7, p), ball((p[0], p[1], p[2] + 0.014), (0.0135, 0.0135, 0.008), ['LumeCyan', 'LumeTeal', 'LumeCyan'], 1, 0, floor=-0.3)]
def c_claw(p, s): return [ball((p[0], p[1], p[2] + 0.006), (0.021, 0.012, 0.01), ['CrabRed', 'JumpOrange', 'CrabRed'], 1, 0.1, (0, -20, s * 47)), rod([(p[0] + 0.01 * math.cos(s), p[1] + 0.01 * math.sin(s), p[2] + 0.012), (p[0] + 0.024 * math.cos(s), p[1] + 0.024 * math.sin(s), p[2] + 0.02), (p[0] + 0.033 * math.cos(s + 0.5), p[1] + 0.033 * math.sin(s + 0.5), p[2] + 0.016)], [0.007, 0.006, 0.0015], ['CrabRed', 'PlasterCream'], 6)]
def c_rice(p, s): return [rod([(p[0] + math.cos(m * 2.1 + s) * 0.008, p[1] + math.sin(m * 2.1 + s) * 0.008, p[2] + 0.002), (p[0] + math.cos(m * 2.1 + s) * 0.008 + 0.006 * math.cos(m), p[1] + math.sin(m * 2.1 + s) * 0.008 + 0.006 * math.sin(m), p[2] + 0.003)], 0.0018, 'White', 4) for m in range(4)]


def pot(body, fill, chunks, r=0.15, h=0.085, handles='side', seed=3, count=8):
    def build():
        shell = [lathe([(0, 0), (r * 0.72, 0), (r * 0.94, h * 0.35), (r * 0.97, h * 0.85), (r * 1.03, h), (r * 0.95, h * 1.02), (r * 0.89, h * 0.85), (r * 0.86, h * 0.35), (r * 0.66, h * 0.1), (0, h * 0.09)], body, 26)]
        for side in (-1, 1): shell.append(rod([(side * r * 0.95, -0.03, h * 0.72), (side * r * 1.17, -0.024, h * 0.78), (side * r * 1.2, 0, h * 0.79), (side * r * 1.17, 0.024, h * 0.78), (side * r * 0.95, 0.03, h * 0.72)], 0.0085, body, 7))
        parts = [join('Base', shell)]
        for i in range(4):
            top = h * (0.86 - 0.18 * i)
            wide = r * (0.885 - 0.008 * i)
            pieces = [lathe([(0, top - h * 0.16), (wide * 0.97, top - h * 0.16), (wide, top), (wide * 0.5, top + 0.002), (0, top + 0.003)], fill, 22, rows=lambda k: tone(fill, 0 if k != 2 else 1))]
            for k, (x, y, a, _) in enumerate(scatter(count if i == 0 else 3, r * 0.68, seed + i * 7)):
                made = chunks[(k + i) % len(chunks)]((x, y, top + 0.002), k + seed + i)
                pieces += made if isinstance(made, list) else [made]
            parts.append(join('Porcao%d' % i, pieces))
        return parts
    return build


def pasta():
    pieces = bowl(0.1, 0.05, 'ClothWhite', cheese, 0.7, 'ClothRed')
    rng = random.Random(3)
    for k in range(11):
        r, z, a = 0.03 + 0.045 * rng.random(), 0.036 + 0.024 * rng.random(), rng.random() * tau
        pieces.append(rod([(math.cos(a + t * 0.62) * r * (1 - 0.05 * t), math.sin(a + t * 0.62) * r, z + 0.007 * math.sin(t * 1.3 + k) + 0.018 * (1 - r / 0.075)) for t in range(7)], 0.0046, ['LureGlow', 'DuneLight', 'BirchLeafGold'], 5))
    pieces.append(ball((0, 0, 0.066), (0.046, 0.044, 0.018), sauce, 2, 0.4, seed=2))
    for p in [(0.018, 0.012, 0.08), (-0.02, 0.006, 0.079), (0.002, -0.022, 0.078)]: pieces.append(ball(p, 0.0125, roast, 1, 0.25, seed=p[0]))
    for x, y, a, _ in scatter(9, 0.035, 9): pieces.append(box((0.008, 0.003, 0.003), (x, y, 0.084 - 9 * (x * x + y * y)), 'PlasterCream', (0, 0, a), 0))
    return [join('Corpo', pieces + [basil((0.004, 0.004, 0.09), 2), basil((-0.01, 0.002, 0.089), 5)])]


def risotto():
    pieces = plate(0.125, 'ClothBlack', 'Brass')
    pieces.append(ball((0, 0, 0.014), (0.08, 0.08, 0.026), ['PlasterCream', 'DuneLight', 'PlasterWhite'], 3, 0.14, floor=-0.3))
    for k, (x, y, a, _) in enumerate(scatter(12, 0.06, 4)): pieces += c_rice((x, y, 0.038 - 2.6 * (x * x + y * y)), k)
    for k, (x, y) in enumerate([(0, 0.004), (0.022, -0.01), (-0.022, -0.008), (0.004, 0.026)]): pieces.append(lathe([(0, 0), (0.016, 0), (0.0165, 0.002), (0, 0.003)], lambda c, n: 'DeadWood' if math.hypot(c.x, c.y) < 0.012 else 'RootDark', 11, (x, y, 0.041), (10 * (k % 3), 12, k * 40), shape=lambda p, a, i: p * (1 + 0.1 * math.sin(a * 3))))
    return [join('Corpo', pieces + [basil((0.0, -0.002, 0.045), 4)])]


def crab():
    made = pot(terracotta, ['ClothOrange', 'JumpOrange', 'ClothRed'], [c_claw, c_claw, c_chili, c_claw, c_leaf], seed=6, count=9)()
    return made


def stuffed_pumpkin():
    def ribs(p, a, k): return Vector((p.x * (1 + 0.055 * abs(math.sin(a * 5))), p.y * (1 + 0.055 * abs(math.sin(a * 5))), p.z))
    skin = ['ClothOrange', 'JumpOrange', 'AirlinerOrange']
    shell = lathe([(0, 0), (0.07, 0), (0.118, 0.03), (0.135, 0.07), (0.122, 0.11), (0.095, 0.126), (0.086, 0.122), (0.1, 0.1), (0.104, 0.06), (0.08, 0.022), (0, 0.018)], skin, 30, rows=lambda k: 'BirchLeafGold' if k >= 5 else skin, shape=ribs)
    lid = [lathe([(0, 0), (0.07, 0.0), (0.078, 0.01), (0.05, 0.024), (0, 0.028)], skin, 30, (0.15, -0.075, 0.012), (18, 20, 0), ribs), rod([(0.158, -0.068, 0.034), (0.165, -0.064, 0.05), (0.176, -0.066, 0.06)], [0.011, 0.008, 0.008], ['LeafDark', 'MossRock'], 6)]
    parts = [join('Base', [shell] + lid + [leaf((-0.13, -0.05, 0.003), 0.045, green, 2, (0, 0, 20)), leaf((-0.1, 0.1, 0.003), 0.04, green, 4)])]
    for i in range(4):
        top, wide = 0.113 - 0.021 * i, 0.086 + 0.004 * min(i, 2)
        pieces = [lathe([(0, top - 0.02), (wide * 0.96, top - 0.02), (wide, top), (0, top + 0.006)], roast if i % 2 else ['Clay', 'WoodDark', 'RoofTile', 'Cinder'], 20)]
        for k, (x, y, a, _) in enumerate(scatter(7 if i == 0 else 4, 0.06, 11 + i)): pieces.append([c_meat, c_chili, blob, c_meat][k % 4]((x, y, top + 0.005), k + i))
        if i == 0: pieces.append(ball((0.0, 0.0, top + 0.009), (0.05, 0.04, 0.007), cheese, 2, 0.4, seed=3))
        parts.append(join('Porcao%d' % i, pieces))
    return parts


def roast_dinner():
    tray = lathe([(0, 0), (0.15, 0), (0.172, 0.036), (0.178, 0.038), (0.17, 0.042), (0.163, 0.036), (0.145, 0.009), (0, 0.008)], ['MetalPlate', 'SteelGrayLight', 'MetalPlate'], 26, shape=lambda p, a, k: Vector((p.x * 1.18, p.y * 0.82, p.z)))
    juice = lathe([(0, 0.008), (0.14, 0.008), (0.143, 0.012), (0, 0.013)], ['WoodDark', 'ScorpionDark'], 24, shape=lambda p, a, k: Vector((p.x * 1.18, p.y * 0.82, p.z)))
    extras = [juice, tray]
    for k, a in enumerate([0.35, 1.0, 2.1, 2.75, 3.6, 4.3, 5.1, 5.75]): extras.append(ball((math.cos(a) * 0.145, math.sin(a) * 0.098, 0.027), (0.021, 0.018, 0.017), ['BirchLeafGold', 'PlasterOchre', 'ScorpionAmber'] if k % 3 else ['FleaLight', 'White', 'PlasterPink'], 1, 0.14, (0, 0, k * 30), k))
    for k, a in enumerate([0.7, 2.45, 3.95, 5.45]): extras.append(leaf((math.cos(a) * 0.15, math.sin(a) * 0.1, 0.036), 0.017, ['PineLight', 'PineMid'], k, (12, 0, k * 70), 0.3, 0.002, 9))
    parts = [join('Base', extras)]
    for i in range(6):
        x = -0.082 + i * 0.033
        size = 0.062 * math.sqrt(max(0.25, 1 - ((x) / 0.125) ** 2))
        def paint(c, n): return mottle(['PlasterPink', 'Clay', 'PlasterPink'], 50)(c, n) if abs(n.x) > 0.75 and math.hypot(c.y, c.z) < size * 0.78 else mottle(['WoodDark', 'ScorpionDark', 'WoodDark', 'RoofTileDark'], 45)(c, n)
        part = lathe([(0, -0.0145), (size * 0.8, -0.0145), (size * 0.97, -0.012), (size, 0), (size * 0.97, 0.012), (size * 0.8, 0.0145), (0, 0.0145)], paint if False else ['WoodDark', 'ScorpionDark', 'WoodDark', 'RoofTileDark'], 18, (x, 0, 0.012 + size * 0.86), (0, 90 + 7, 0), rows=lambda k: ['PlasterPink', 'Clay', 'PlasterPink'] if k in (0, 5) else ['WoodDark', 'ScorpionDark', 'RoofTileDark'], shape=lambda p, a, k: Vector((p.x * 0.86, p.y, p.z)))
        string = torus(size * 0.98, 0.0028, (x, 0, 0.012 + size * 0.86), 'PlasterCream', (0, 97, 0), 14, 3)
        parts.append(join('Porcao%d' % i, [part, string]))
    return parts


def skewer():
    pieces = [rod([(-0.19, 0, 0.026), (0.17, 0, 0.026)], 0.0032, ['LogEnd', 'PlankLight'], 6), rod([(0.17, 0, 0.026), (0.19, 0, 0.026)], [0.0032, 0.0005], 'LogEnd', 6)]
    for k, x in enumerate([-0.095, -0.058, -0.03, 0.0, 0.036, 0.064, 0.096, 0.13]):
        if k % 2 == 0: pieces.append(box((0.034, 0.045, 0.042), (x, 0, 0.026), ['WoodDark', 'Cinder', 'Clay', 'BarkDark', 'WoodDark'], (k * 25, 0, 4), 0.01, 2))
        elif k % 4 == 1: pieces.append(box((0.012, 0.046, 0.042), (x, 0, 0.026), ['LeafMid', 'GrassMid', 'GrassDark'], (k * 21, 0, 8), 0.005, 1))
        else: pieces += [lathe([(0, -0.006), (0.022, -0.006), (0.025, 0), (0.022, 0.006), (0, 0.006)], ['White', 'FleaLight', 'PlasterCream'], 12, (x, 0, 0.026), (0, 90, 0))]
    return [join('Corpo', pieces)]


def rolls():
    pieces = plate(0.118, 'ClothWhite', 'GrassDark') + [lathe([(0, 0.0065), (0.072, 0.0065), (0.075, 0.009), (0, 0.011)], sauce, 18)]
    for k, (y, z, a) in enumerate([(-0.036, 0.027, 4), (0.0, 0.027, -3), (0.037, 0.027, 5), (-0.017, 0.057, 2), (0.02, 0.057, -4)]):
        pieces.append(ball((0, y, z), (0.05, 0.0185, 0.0175), ['GrassLight', 'MeadowGrass', 'CropGreen', 'GrassLight'], 2, 0.16, (0, 0, a), k, freq=3))
    return [join('Corpo', pieces + [ball((0, 0, 0.076), (0.03, 0.022, 0.005), sauce, 2, 0.35)])]


def salad():
    pieces = bowl(0.11, 0.06, ['PlankLight', 'LogLight', 'WoodLight'], green, 0.7)
    for k, (x, y, a, _) in enumerate(scatter(11, 0.075, 2)): pieces.append(leaf((x, y, 0.047 + 0.016 * (k % 3)), 0.032, green if k % 3 else ['LeafMid', 'GrassMid'], k, (14 * math.sin(k), 16 * math.cos(k * 2), a), 0.22, 0.0025, 10))
    for k, (x, y, a, _) in enumerate(scatter(6, 0.062, 15)):
        made = [tomato, c_carrot, ring][k % 3]((x, y, 0.078), k + 1)
        pieces += made if isinstance(made, list) else [made]
    return [join('Corpo', pieces)]


def fruit_salad():
    pieces = [lathe([(0, 0), (0.042, 0), (0.044, 0.006), (0.012, 0.014), (0.012, 0.028), (0.05, 0.045), (0.07, 0.085), (0.066, 0.085), (0.056, 0.066), (0, 0.066)], 'Glass', 18, rows=lambda k: ['CrabRed', 'Gold', 'ClothOrange'] if k >= 8 else 'Glass')]
    kinds = [lambda p, k: box((0.019, 0.017, 0.016), p, ['LureGlow', 'PlasterCream'], (k * 20, k * 33, k * 40), 0.004, 1), lambda p, k: ball(p, (0.011, 0.011, 0.013), ['Red', 'Berry'], 1, 0, (k * 40, 0, 0)), lambda p, k: lathe([(0, 0), (0.013, 0), (0.013, 0.006), (0, 0.006)], ['LureGlow', 'DuneLight'], 10, p, (k * 25, 20, 0)), lambda p, k: ball(p, (0.016, 0.008, 0.01), ['ClothOrange', 'JumpOrange'], 1, 0, (0, 20, k * 50)), lambda p, k: ball(p, (0.013, 0.01, 0.01), ['Red', 'White'], 1, 0, (0, 0, k * 50))]
    for k, (x, y, a, _) in enumerate(scatter(17, 0.052, 6)): pieces.append(kinds[k % 5]((x, y, 0.079 + 0.02 * (1 - (x * x + y * y) / 0.0027)), k))
    return [join('Corpo', pieces + [basil((0, 0, 0.108), 3)])]


def jar(fill, lid, label='Paper'):
    def build():
        pieces = [lathe([(0, 0), (0.034, 0), (0.039, 0.006), (0.039, 0.064), (0.033, 0.074), (0, 0.075)], fill, 18), lathe([(0, 0), (0.0365, 0), (0.0365, 0.012), (0.034, 0.014), (0, 0.014)], lid, 18, (0, 0, 0.073))]
        pieces.append(lathe([(0.0375, 0.018), (0.0402, 0.018), (0.0402, 0.05), (0.0375, 0.05), (0.0375, 0.018)], label, 18))
        pieces.append(leaf((0, 0, 0.0875), 0.045, lid, 1, (0, 0, 0), 0.0, 0.002, 16))
        pieces.append(torus(0.037, 0.0028, (0, 0, 0.081), 'Rope', sides=16, tube=5))
        return [join('Corpo', pieces)]
    return build


def jam():
    made = jar(['Red', 'Berry', 'ClothRed'], ['ClothRed', 'White', 'ClothRed'])()
    return [join('Corpo', made + [ball((0, -0.041, 0.034), (0.009, 0.003, 0.011), 'Red', 1), leaf((0, -0.042, 0.045), 0.006, 'LeafMid', 1, (80, 0, 0), 0.1, 0.0015, 6)])]


def yogurt():
    pieces = [lathe([(0, 0), (0.03, 0), (0.042, 0.075), (0.039, 0.075), (0.036, 0.064), (0, 0.066)], 'Glass', 18, rows=lambda k: ['CharLace', 'White'] if k in (1, 5, 4) else 'Glass')]
    pieces += [ball((0, 0, 0.066), (0.032, 0.032, 0.011), ['BlossomPink', 'White', 'PlasterPink'], 2, 0.2), rod([(0.014, 0.01, 0.062), (0.034, 0.024, 0.11), (0.042, 0.03, 0.128)], [0.003, 0.003, 0.005], 'SteelGrayLight', 6)]
    for a in (0.4, 2.4, 4.3): pieces.append(ball((math.cos(a) * 0.016, math.sin(a) * 0.016, 0.08), (0.009, 0.009, 0.012), ['Red', 'Berry'], 1, 0, (30, 0, a * 50)))
    return [join('Corpo', pieces)]


def ice_cream():
    def waffle(c, n): return 'WoodLight' if (int((math.atan2(c.y, c.x) + 4) * 5 + c.z * 90) % 2) else 'PlasterOchre'
    pieces = [lathe([(0, 0), (0.006, 0.004), (0.032, 0.1), (0.036, 0.104), (0.036, 0.112), (0.03, 0.113), (0, 0.11)], waffle, 16)]
    pieces += [ball((0, 0, 0.127), 0.037, ['BlossomPink', 'PlasterPink', 'BlossomPink'], 2, 0.1), lathe([(0.02, 0), (0.038, 0.001), (0.041, 0.006), (0.036, 0.011), (0.02, 0.009), (0.02, 0)], ['BlossomPink', 'PlasterPink'], 16, (0, 0, 0.109), shape=lambda p, a, k: Vector((p.x, p.y, p.z - 0.007 * max(0, math.sin(a * 4)) * (k in (1, 2))))), ball((0.004, 0, 0.17), 0.031, ['White', 'PlasterCream', 'CharLace'], 2, 0.1, seed=4)]
    pieces += [ball((0.003, 0, 0.205), 0.011, ['Red', 'Berry'], 2), rod([(0.003, 0, 0.214), (0.008, 0.002, 0.226), (0.017, 0.004, 0.234)], 0.0013, 'LeafDark', 5), rod([(-0.02, 0.01, 0.17), (-0.045, 0.014, 0.225)], 0.006, ['PlasterOchre', 'WoodLight'], 7)]
    for k, (x, y, a, _) in enumerate(scatter(9, 0.024, 8)): pieces.append(rod([(x, y, 0.17 + math.sqrt(max(0, 0.0325 ** 2 - x * x - y * y))), (x + 0.004, y + 0.003, 0.17 + math.sqrt(max(0, 0.0325 ** 2 - x * x - y * y)) - 0.0005)], 0.0016, ['ClothBlue', 'Gold', 'LeafLight'][k % 3], 4))
    return [join('Corpo', pieces)]


def squares(body, top, count=5):
    def build():
        pieces = [leaf((0, 0, 0.004), 0.085, ['LeafMid', 'PalmLeaf', 'GrassMid'], 1, (0, 0, 0), 0.06, 0.003, 18)]
        for k, (x, y, z, a) in enumerate([(-0.033, 0.022, 0.02, 10), (0.03, 0.026, 0.02, -14), (-0.002, -0.03, 0.02, 30), (0.0, 0.006, 0.048, 52), (0.045, -0.022, 0.02, 4)][:count]):
            pieces.append(box((0.042, 0.036, 0.024), (x, y, z), body, (0, 0, a), 0.006, 2))
            for m in range(5): pieces.append(rod([(x + 0.012 * math.cos(m * 2.3), y + 0.01 * math.sin(m * 2.3), z + 0.0125), (x + 0.012 * math.cos(m * 2.3) + 0.008, y + 0.01 * math.sin(m * 2.3) + 0.004, z + 0.0155)], 0.0018, top, 4))
        return [join('Corpo', pieces)]
    return build


def dates():
    pieces = [box((0.16, 0.1, 0.012), (0, 0, 0.006), ['Brass', 'BrassDark', 'Brass'], bevel=0.005)]
    for k in range(6):
        x, y = -0.048 + 0.048 * (k % 3), -0.023 + 0.046 * (k // 3)
        pieces.append(ball((x, y, 0.024), (0.019, 0.013, 0.0125), ['ScorpionDark', 'WoodDark', 'Leather'], 2, 0.12, (0, 0, 12 * (k % 2) - 6), k, freq=4))
        pieces.append(ball((x, y, 0.034), (0.013, 0.006, 0.004), ['PlasterCream', 'LureGlow'], 1, 0.2))
        pieces.append(ball((x + 0.002, y, 0.038), (0.007, 0.0045, 0.003), ['LogLight', 'WoodLight'], 1))
    return [join('Corpo', pieces)]


def crystal():
    pieces = [box((0.13, 0.11, 0.006), (0, 0, 0.003), ['Paper', 'Canvas'], (0, 0, 8), 0.002)]
    for k, (x, y, h, tx, ty) in enumerate([(0, 0, 0.066, 0, 0), (0.022, 0.006, 0.048, 8, 24), (-0.022, 0.008, 0.052, -6, -24), (0.004, -0.024, 0.042, 28, 4), (-0.006, 0.026, 0.04, -28, 4), (0.034, -0.02, 0.026, 24, 36)]):
        pieces.append(lathe([(0, 0), (0.012, 0), (0.0145, h * 0.6), (0, h)], ['ScorpionAmber', 'LifeVest', 'Fire', 'Crystal'] if k % 2 else ['LifeVest', 'Gold', 'Crystal'], 6, (x, y, 0.004), (tx, ty, k * 30), angle=10))
    pieces.append(ball((0, 0, 0.008), (0.04, 0.036, 0.011), ['ScorpionAmber', 'Fire', 'LifeVest'], 2, 0.3))
    return [join('Corpo', pieces)]


def coffee():
    pieces = plate(0.062, 'ClothWhite', 'TimberRed') + [place(o, (0, 0, 0.008)) for o in mug(0.035, 0.058, 'ClothWhite', ['CharLeatherDark', 'RootDark'])]
    pieces += [torus(0.024, 0.0022, (0, 0, 0.0585), ['WoodLight', 'Leather'], sides=14, tube=5), box((0.012, 0.012, 0.011), (-0.045, -0.022, 0.018), 'White', (0, 0, 20), 0.002, 1), ball((-0.045, 0.02, 0.014), (0.006, 0.0045, 0.0035), 'RootDark', 1)]
    return [join('Corpo', pieces)]


def place(obj, pos):
    obj.data.transform(Matrix.Translation(pos))
    return obj


def latte():
    pieces = mug(0.042, 0.085, ['PlasterSky'], ['LogLight', 'PlasterPeach'])
    pieces += [lathe([(0, 0), (0.033, 0), (0.033, 0.003), (0, 0.005)], 'PlasterCream', 16, (0, 0, 0.073))]
    for k in range(3): pieces.append(ball((0, -0.012 + 0.011 * k, 0.078), (0.017 - 0.004 * k, 0.005, 0.0015), 'White', 1))
    return [join('Corpo', pieces)]


def cocoa():
    pieces = mug(0.044, 0.085, ['ClothRed'], choco)
    pieces.append(torus(0.0445, 0.003, (0, 0, 0.03), 'White', sides=18, tube=5))
    for k, (x, y) in enumerate([(-0.014, 0.01), (0.015, 0.008), (0, -0.016)]): pieces.append(lathe([(0, 0), (0.01, 0), (0.012, 0.006), (0.01, 0.013), (0, 0.014)], ['White', 'PlasterPink', 'White'][k], 10, (x, y, 0.071), (10 * k, 14 - 12 * k, 0)))
    pieces.append(rod([(0.022, 0.016, 0.06), (0.036, 0.026, 0.125)], 0.005, ['WoodDark', 'Leather'], 7))
    return [join('Corpo', pieces)]


def juice(fill, garnish, r=0.036, h=0.12):
    def build(): return [join('Corpo', glass(r, h, fill) + [straw((-0.008, 0.006, h * 0.6), h * 0.72)] + garnish(r, h))]
    return build


def slice_of(rim, flesh):
    def made(r, h): return [lathe([(0, -0.003), (0.024, -0.003), (0.028, -0.002), (0.028, 0.002), (0.024, 0.003), (0, 0.003)], flesh, 14, (r * 0.98, 0, h * 0.99), (90, 0, 20), rows=lambda k: rim if k in (1, 2, 3) else flesh)]
    return made


def g_melon(r, h): return [wedge([(0.004, 0.01), (0.03, 0.01), (0.036, 0.01), (0.042, 0.01)], 0.3, 1.9, lambda c, n: 'LeafDark' if math.hypot(c.x, c.y) > 0.039 else 'White' if math.hypot(c.x, c.y) > 0.033 else 'Berry', 6, (r * 0.75, 0, h * 0.94))]
def g_pine(r, h): return [wedge([(0.01, 0.009), (0.028, 0.009), (0.034, 0.009)], 0.2, 2.2, lambda c, n: 'WoodLight' if math.hypot(c.x, c.y) > 0.031 else 'BlossomYellow', 6, (r * 0.8, 0, h * 0.94))] + [rod([(r * 0.7, 0.01, h * 0.96), (r * 0.9 + 0.012 * k, 0.012, h * 1.2 + 0.006 * k)], [0.005, 0.0006], ['LeafMid', 'LeafDark'][k % 2], 5, 0.4) for k in range(3)]
def g_cactus(r, h): return [ball((r * 0.95, 0, h * 1.0), (0.016, 0.016, 0.021), ['CactusFlower', 'BlossomPinkDark'], 2, 0.1)] + [rod([(r * 0.95 + math.cos(k * 1.3) * 0.006, math.sin(k * 1.3) * 0.006, h + 0.018), (r * 0.95 + math.cos(k * 1.3) * 0.012, math.sin(k * 1.3) * 0.012, h + 0.03)], [0.0025, 0.0004], 'PricklyPear', 5) for k in range(5)]
def g_banana(r, h): return [lathe([(0, 0), (0.013, 0), (0.013, 0.007), (0, 0.007)], ['LureGlow', 'PlasterCream'], 11, (r * 0.95, 0, h * 0.98), (90, 0, 10)), ball((0.01, 0.014, h * 0.85), (0.01, 0.01, 0.013), ['Red', 'Berry'], 1)]
def g_lemon(r, h): return slice_of('GrassLight', ['MeadowGrass', 'FoamX'] if False else ['LightBladeGreen'] if False else ['MeadowGrass', 'LureGlow'])(r, h) + [box((0.015, 0.015, 0.014), (0.006 - 0.014 * k, 0.005 * k, h * 0.84), ['Ice', 'GlacierIce'], (20, 30 * k, 20), 0.003, 1) for k in range(2)] + [basil((-0.012, -0.014, h * 0.84), 2)]


def sack(fill, mark):
    def build():
        cloth = ['Canvas', 'CharCanvas', 'KhakiLight']
        pieces = [lathe([(0, 0), (0.05, 0), (0.062, 0.012), (0.064, 0.05), (0.052, 0.088), (0.056, 0.1), (0.049, 0.102), (0.045, 0.088), (0, 0.09)], cloth, 16, rows=lambda k: fill if k >= 7 else cloth, shape=lambda p, a, k: p * (1 + 0.05 * math.sin(a * 3 + k)))]
        pieces.append(ball((0, 0, 0.088), (0.046, 0.046, 0.024), fill, 2, 0.14))
        pieces += mark()
        return [join('Corpo', pieces)]
    return build


def m_wheat(): return [rod([(0, -0.0665, 0.022), (0, -0.0675, 0.062)], 0.0018, 'HayDark', 5)] + [ball((0.007 * s, -0.0675, 0.036 + 0.009 * k), (0.0035, 0.002, 0.0065), 'HayDark', 1, 0, (0, 30 * s, 0)) for k in range(4) for s in (-1, 1)]
def m_cube(): return [box((0.018, 0.018, 0.017), (0.058, -0.05, 0.0085), 'White', (0, 0, 20), 0.002, 1), box((0.018, 0.018, 0.017), (0.082, -0.036, 0.0085), 'CharLace', (0, 0, 50), 0.002, 1), box((0.018, 0.018, 0.017), (0.068, -0.044, 0.0255), 'White', (0, 0, 0), 0.002, 1)]


def oil():
    pieces = [lathe([(0, 0), (0.032, 0), (0.035, 0.006), (0.035, 0.09), (0.014, 0.125), (0.014, 0.15), (0, 0.15)], ['Gold', 'BirchLeafGold'], 16), lathe([(0, 0), (0.0155, 0), (0.0155, 0.02), (0, 0.021)], ['LogLight', 'PlankDark'], 10, (0, 0, 0.145)), lathe([(0.034, 0.025), (0.0362, 0.025), (0.0362, 0.072), (0.034, 0.072), (0.034, 0.025)], 'Paper', 16)]
    pieces += [ball((math.cos(a) * 0.011, -0.0375, 0.049 + math.sin(a) * 0.011), (0.005, 0.002, 0.0035), 'Gold', 1, 0, (0, -math.degrees(a), 0)) for a in [tau * k / 8 for k in range(8)]] + [ball((0, -0.037, 0.049), (0.0075, 0.003, 0.0075), 'Leather', 1)]
    return [join('Corpo', pieces)]


def dough(): return [join('Corpo', [box((0.19, 0.15, 0.012), (0, 0, 0.006), ['PlankLight', 'LogLight'], bevel=0.005), lathe([(0, 0.0115), (0.066, 0.0115), (0.06, 0.0135), (0, 0.014)], 'White', 16, shape=lambda p, a, k: p if p.length < 0.03 else Vector((p.x * (1 + 0.12 * math.sin(a * 5)), p.y * (1 + 0.1 * math.sin(a * 4)), p.z))), ball((0, 0, 0.036), (0.058, 0.053, 0.032), ['PlasterCream', 'PlasterWhite', 'DuneLight', 'PlasterCream'], 3, 0.16, floor=-0.7), rod([(-0.03, -0.02, 0.064), (0, -0.004, 0.071), (0.03, 0.016, 0.064)], [0.002, 0.005, 0.002], 'DuneLight', 6, 0.5)])]


def sauce_jar(): return [join('Corpo', jar(['Red', 'ClothRed', 'RoofRed'], ['GrassDark', 'White', 'GrassDark'])() + [ball((0, -0.041, 0.034), (0.012, 0.004, 0.011), 'Red', 2), leaf((0, -0.043, 0.045), 0.007, 'LeafMid', 1, (80, 0, 0), 0.1, 0.0015, 6)])]


def butter():
    pieces = [lathe([(0, 0), (0.075, 0), (0.085, 0.008), (0.08, 0.01), (0, 0.007)], ['PlasterSky'], 20, shape=lambda p, a, k: Vector((p.x * 1.1, p.y * 0.78, p.z))), box((0.1, 0.052, 0.04), (0.0, 0, 0.028), ['LureGlow', 'BlossomYellow', 'LureGlow'], bevel=0.005), box((0.012, 0.05, 0.039), (0.064, -0.004, 0.02), 'LureGlow', (0, 62, 8), 0.003, 1)]
    return [join('Corpo', pieces + [box((0.056, 0.055, 0.042), (-0.028, 0, 0.0285), ['Paper', 'White'], bevel=0.004)])]


def cheese_wheel():
    pieces = [box((0.2, 0.17, 0.012), (0, 0, 0.006), ['WoodLight', 'LogLight'], bevel=0.005)]
    def paint(c, n):
        d = math.hypot(c.x, c.y)
        return mottle(['ScorpionAmber', 'BirchLeafGold', 'ScorpionAmber'], 40)(c, n) if d > 0.072 or c.z > 0.046 else mottle(['LureGlow', 'BlossomYellow', 'LureGlow'], 50)(c, n)
    pieces.append(wedge([(0.003, 0.05), (0.03, 0.05), (0.066, 0.05), (0.074, 0.046), (0.077, 0.025)], 0.5, 5.3, paint, 18, (0, 0, 0.012)))
    for a, side in ((0.5, 1), (5.3, -1)):
        for d, z, r in [(0.028, 0.032, 0.006), (0.05, 0.024, 0.008), (0.046, 0.044, 0.005)]: pieces.append(ball((math.cos(a) * d, math.sin(a) * d, z + 0.006), r, 'BirchLeafGold', 1))
    pieces.append(wedge([(0.003, 0.05), (0.04, 0.05), (0.066, 0.05), (0.074, 0.046), (0.077, 0.025)], -0.28, 0.28, paint, 5, (0.016, -0.012, 0.012)))
    return [join('Corpo', pieces)]


def burnt():
    coal = ['Soot', 'ClothBlack', 'Soot', 'EyeBlack', 'BasaltDark']
    pieces = plate(0.11, 'ClothWhite', 'ClothGray') + [lathe([(0, 0.0065), (0.06, 0.0065), (0.065, 0.008), (0, 0.009)], ['ClothGray', 'Soot'], 14), ball((0, 0, 0.026), (0.062, 0.05, 0.032), coal, 3, 0.45, floor=-0.6, freq=3.5)]
    for k, (x, y, a, _) in enumerate(scatter(7, 0.07, 3)): pieces.append(ball((x, y, 0.014), 0.008, coal, 1, 0.5, seed=k))
    pieces += [ball((0.014, -0.045, 0.038), (0.004, 0.003, 0.004), 'Ember', 1), ball((-0.016, -0.044, 0.038), (0.004, 0.003, 0.004), 'Ember', 1), rod([(-0.02, -0.047, 0.022), (0, -0.05, 0.027), (0.02, -0.047, 0.022)], 0.002, 'Ember', 5)]
    return [join('Corpo', pieces)]


def slop():
    pieces = bowl(0.095, 0.058, ['ClothGray', 'MetalPlate'], ['OliveLight', 'RotPale', 'Mud'], 0.84)
    pieces += [fungus((0.03, 0.03, 0.05), 2)[1], fungus((-0.045, 0.01, 0.05), 5)[1], ball((0.0, -0.05, 0.053), 0.009, 'Berry', 1), ball((0.048, -0.012, 0.053), 0.009, 'Berry', 1), ball((-0.02, 0.05, 0.052), (0.012, 0.012, 0.006), 'RotPale', 1), ball((0.01, -0.01, 0.051), (0.014, 0.014, 0.008), 'OliveLight', 1)]
    pieces += [ball((-0.012, -0.012, 0.066), (0.017, 0.009, 0.026), ['MetalPlate', 'SlateRock', 'GlacierBlue'], 2, 0.05, (15, 20, 0)), leaf((-0.002, -0.016, 0.098), 0.017, ['SlateRock', 'MetalPlate'], 2, (70, 10, 20), 0.15, 0.003, 7)]
    return [join('Corpo', pieces)]


def pan(fill, chunks, seed):
    def build():
        r, h = 0.13, 0.11
        pieces = [lathe([(0, 0), (r * 0.95, 0), (r, 0.01), (r, h), (r * 1.04, h + 0.004), (r * 0.95, h + 0.006), (r * 0.93, h * 0.8), (r * 0.5, h * 0.82), (0, h * 0.82)], ['MetalPlate', 'SteelGrayLight', 'MetalPlate'], 24, rows=lambda k: tone(fill, 7 - k if k < 8 else 0) if k >= 6 else None)]
        for side in (-1, 1): pieces.append(rod([(side * r * 0.97, -0.03, h * 0.78), (side * r * 1.22, -0.026, h * 0.8), (side * r * 1.22, 0.026, h * 0.8), (side * r * 0.97, 0.03, h * 0.78)], 0.008, iron, 7))
        for k, (x, y, a, _) in enumerate(scatter(8, r * 0.72, seed)):
            made = chunks[k % len(chunks)]((x, y, h * 0.82), k)
            pieces += made if isinstance(made, list) else [made]
        return [join('Corpo', pieces)]
    return build


def bubble(p, s): return ball((p[0], p[1], p[2]), (0.012, 0.012, 0.006), ['White', 'CharLace'], 1)
def bubble_dark(p, s): return ball((p[0], p[1], p[2]), (0.011, 0.011, 0.006), ['Leather', 'WoodDark'], 1)


dishes = {
    'farinha': sack(['White', 'PlasterWhite'], m_wheat), 'acucar': sack(['White', 'Snow'], m_cube), 'oleo': oil, 'massa': dough, 'molho_tomate': sauce_jar, 'manteiga': butter, 'queijo': cheese_wheel,
    'pao_com_queijo': sandwich([l_cheese, l_cheese]), 'pao_com_carne': sandwich([l_slices, l_onion]), 'pao_na_chapa': grilled, 'pao_de_queijo': buns, 'torrada_geleia': toast(['Red', 'Berry', 'ClothRed']),
    'pao_com_mel': toast(['LifeVest', 'Gold', 'BirchLeafGold'], lambda: [ball((0.02 + 0.03 * k, -0.062 - 0.004 * k, 0.03 - 0.005 * k), (0.008, 0.006, 0.013), 'LifeVest', 1) for k in range(2)]),
    'sanduiche': sandwich([l_lettuce, l_tomato, l_cheese, l_slices, l_lettuce], (0.082, 0.055), 9), 'hamburguer': sandwich([l_lettuce, l_meat, l_cheese, l_onion, l_tomato], (0.062, 0.062), 14, False),
    'pizza_queijo': pizza([blob, basil, blob], 1), 'pizza_carne': pizza([salami, beef, salami], 2), 'pizza_peixe': pizza([fillet, ring, olive], 3), 'pizza_cogumelo': pizza([fungus, fungus, basil], 4), 'pizza_legumes': pizza([tomato, chili, ring], 5), 'pizza_casa': pizza([salami, egg, fungus, chili, olive], 6),
    'bolo_cenoura': cake(['ClothOrange', 'PlasterOchre', 'AirlinerOrange'], choco, carrot_top), 'bolo_chocolate': cake(['Leather', 'PlankDark', 'WoodDark'], choco, berry_top), 'torta_maca': pie(['CopperWorn', 'BrassDark', 'RoofTile']), 'torta_abobora': pie(['ClothOrange', 'AirlinerOrange'], False, cream), 'torta_mirtilo': pie(['FleaDark', 'ClothNavy', 'BossReserved06', 'ClothBlue']),
    'biscoito': cookies, 'brigadeiro': truffles, 'panqueca': pancakes, 'omelete': omelet, 'ovo_frito': fried_egg, 'batata_frita': fries, 'pure': mash, 'batata_assada': baked_potato, 'pipoca': popcorn, 'tapioca': tapioca,
    'sopa_legumes': soup('ClothBlue', ['BirchLeafGold', 'ScorpionAmber'], [c_carrot, c_potato, c_leaf]), 'sopa_abobora': soup('ClothGreen', ['ClothOrange', 'AirlinerOrange'], [c_cream, c_leaf, c_cream], 2), 'sopa_beterraba': soup('ClothWhite', ['Velvet', 'BossDark', 'Blood'], [c_beet, c_cream, c_leaf], 4), 'sopa_lume': soup(['SlateDark', 'BasaltDark'], ['LumeTeal', 'LumeBlue', 'LumeCyan'], [c_glow, c_glow, c_leaf], 5),
    'ensopado_peixe': pot(['ClothNavy', 'RoofBlue', 'ClothNavy'], ['BirchLeafGold', 'ScorpionAmber'], [c_fish, c_potato, c_tomato, c_leaf]), 'moqueca': pot(terracotta, ['ClothOrange', 'JumpOrange', 'AirlinerOrange'], [c_fish, c_chili, c_tomato, c_ring, c_leaf], seed=4, count=10), 'macarrao': pasta,
    'carreteiro': pot(iron, ['PlasterPeach', 'DuneLight', 'PlasterOchre'], [c_meat, c_rice, c_meat, c_leaf], seed=5, count=11), 'risoto_trufa': risotto, 'caranguejada': crab, 'moranga': stuffed_pumpkin, 'assado_domingo': roast_dinner, 'churrasco': skewer, 'charuto_repolho': rolls,
    'salada': salad, 'salada_frutas': fruit_salad, 'geleia': jam, 'iogurte': yogurt, 'sorvete': ice_cream, 'cocada': squares(['White', 'PlasterCream', 'CharLace'], 'White'), 'doce_tamara': dates, 'caramelo_cristal': crystal,
    'cafe_quente': coffee, 'cafe_com_leite': latte, 'chocolate_quente': cocoa, 'suco_laranja': juice(['ClothOrange', 'LifeVest'], slice_of('ClothOrange', ['LifeVest', 'Gold'])), 'suco_melancia': juice(['Berry', 'CrabRed'], g_melon), 'suco_abacaxi': juice(['BlossomYellow', 'Gold'], g_pine), 'suco_cacto': juice(['CactusFlower', 'BlossomPink'], g_cactus), 'vitamina': juice(['PlasterPink', 'PlasterCream', 'PlasterPink'], g_banana, 0.04, 0.13), 'limonada': juice(['LureGlow', 'DuneLight'], g_lemon),
    'gororoba': slop, 'prato_queimado': burnt,
    'panela_dourada': pan(['BirchLeafGold', 'ScorpionAmber'], [bubble, c_carrot, c_potato], 1), 'panela_creme': pan(['PlasterCream', 'CharLace'], [bubble], 2), 'panela_vermelha': pan(sauce, [c_tomato, bubble, ring], 3), 'panela_escura': pan(choco, [bubble_dark], 4), 'panela_lume': pan(['LumeTeal', 'LumeCyan'], [bubble, c_glow], 5), 'frigideira_ovo': fried_egg
}


def photo(path, size=300):
    names = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    preview(path, angles=(28,), pitch=34, size=size, objects=names)


if __name__ == '__main__':
    args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
    only = [a for a in args if not a.startswith('-')]
    for name, build in dishes.items():
        if only and name not in only: continue
        reset()
        parts = build()
        tris = sum(len(p.vertices) - 2 for o in parts for p in o.data.polygons)
        if tris > 1500: print('PESADO', name, tris)
        export('COZINHA/' + name, parts)
        if '-semfoto' not in args: photo(os.path.join(root, 'shots/pratos', name + '.png'))
