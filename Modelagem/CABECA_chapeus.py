import math, random
import MASCARA_manequim as M
import CABECA_kit as K
from CABECA_kit import Mold, shell, tube, ribbon, revolve, rbox, blob, plate, track, headspot, headframe, oval, spline, onhead, lerp, mix, norm, scaled, rise, bell, tau

pi = math.pi


def turn(theta): return (theta + pi) % tau - pi
def bent(theta): return abs(turn(theta))
def grain(a, b): return (math.sin(a * 12.9898 + b * 78.233) * 43758.5453) % 1.0


def slice_path(x, start, stop, count, lift=0.0):
    points, ups = [], []
    for i in range(count):
        angle = math.radians(lerp(start, stop, i / (count - 1)))
        way = (0.0, math.sin(angle), math.cos(angle))
        low, high = 0.0, 0.4
        for _ in range(28):
            mid = (low + high) / 2
            p = (x, 1.62 + way[1] * mid, way[2] * mid)
            inside = p[1] < 1.8505 and M.depth_of(p)[1] < 1
            low, high = (mid, high) if inside else (low, mid)
        p = (x, 1.62 + way[1] * low, way[2] * low)
        theta = M.locate(p)[0]
        up = norm(mix(M.normal(theta, min(p[1], 1.846)), (0, 1, 0), rise(1.838, 1.851, p[1])))
        points.append(M.plus(p, up, lift))
        ups.append(up)
    return points, ups


def hoop(mold, line, lift, radius, color, count=48, flat=1.0, sides=6):
    path = [onhead(lerp(-pi, pi, k / count), line(lerp(-pi, pi, k / count)), lift(lerp(-pi, pi, k / count)) if callable(lift) else lift) for k in range(count)]
    tube(mold, path, radius, color, sides, True, flat=flat)


def belt(mold, line, lift, width, thick, color, count=48, edge=None):
    knots = [(lerp(-pi, pi, k / count), line(lerp(-pi, pi, k / count))) for k in range(count)]
    path = [onhead(a, y, lift(a) if callable(lift) else lift) for a, y in knots]
    ribbon(mold, path, [K.skin_normal(a, y) for a, y in knots], width, thick, color, True, 0.004, edge=edge)


def bill(mold, line, half, reach, arch, drop, thick, color, under, lift=0.012, columns=18, rows=5, ahead=0.72, seam=None):
    top, low = [], []
    for c in range(columns + 1):
        u = lerp(-1, 1, c / columns)
        theta = half * u
        start = onhead(theta, line(theta) + 0.006, lift)
        flat = K.skin_normal(theta, line(theta))
        way = norm((flat[0] * (1 - ahead), 0, flat[2] * (1 - ahead) + ahead))
        far = reach * max(0.0, 1 - abs(u) ** 2.5) ** 0.62 + 0.004
        share = min(1.0, far / reach) ** 0.7
        a, b = [], []
        for r in range(rows + 1):
            w = r / rows
            p = M.plus(start, way, far * w)
            fall = (drop * w + arch * (p[0] / 0.2) ** 2 * rise(0, 1, w)) * share
            h = thick * (1 - 0.35 * w)
            a.append(mold.add((p[0], p[1] - fall, p[2])))
            b.append(mold.add((p[0], p[1] - fall - h, p[2])))
        edge = M.plus(start, way, far + thick * 0.4)
        fall = (drop + arch * (edge[0] / 0.2) ** 2) * share
        tip = mold.add((edge[0], edge[1] - fall - thick * 0.34, edge[2]))
        top.append(a + [tip])
        low.append(b + [tip])
    for c in range(columns):
        for r in range(rows + 1):
            mold.face([top[c][r], top[c + 1][r], top[c + 1][r + 1], top[c][r + 1]], color, (0, 1, 0.2))
            mold.face([low[c][r], low[c + 1][r], low[c + 1][r + 1], low[c][r + 1]], under, (0, -1, 0))
    for w in seam or []:
        path = []
        for c in range(1, columns):
            k = w * rows
            i = int(k)
            path.append(M.plus(mix(mold.points[top[c][i]], mold.points[top[c][i + 1]], k - i), (0, 1, 0), 0.0004))
        tube(mold, path, 0.0021, under, 4)
    return top


def badge(mold, spot, lift, size):
    plate(mold, spot, oval(0.034 * size, 0.034 * size, 2, 22), 0.0035, 'lace', lift, edge='hatTrim', rings=0)
    plate(mold, spot, [(0.0185 * size * math.cos(pi * k / 9), (0.0185 * math.sin(pi * k / 9) - 0.001) * size) for k in range(10)], 0.0055, 'mirror', lift, rings=0)
    for x, y in ((-0.012, -0.0095), (0.012, -0.0095), (0.0, -0.0185)): plate(mold, spot, [((x - 0.0125) * size, (y - 0.0025) * size), (x * size, (y - 0.0055) * size), ((x + 0.0125) * size, (y - 0.0025) * size), ((x + 0.0085) * size, (y + 0.0035) * size), (x * size, (y + 0.0008) * size), ((x - 0.0085) * size, (y + 0.0035) * size)], 0.0055, 'hat', lift, rings=0)


def cap():
    m = Mold()
    line = lambda t: K.around(t, 1.722, 1.708, 1.678, 1.65)

    def thick(t, v):
        seam = abs((math.degrees(t) + 360) % 60 - 30) < 1.5
        front = bell(turn(t), 0, 0.8)
        return 0.0215 + 0.012 * rise(0.08, 0.7, v) + 0.011 * front * bell(v, 0.42, 0.34) - (0.0042 if seam and 0.05 < v < 0.97 else 0.0)

    shell(m, line, thick, 'hat', columns=60, rows=10, rim='hatTrim')
    belt(m, lambda t: line(t) + 0.009, 0.0205, 0.017, 0.0042, 'hatTrim', 48)
    blob(m, (0, 1.888, -0.01), (0.017, 0.0085, 0.017), 'hatTrim', rings=5, sides=12)
    bill(m, line, 0.86, 0.15, 0.021, 0.024, 0.0125, 'hatTrim', 'hat', seam=(0.45, 0.75))
    badge(m, headspot(0.0, 1.776), 0.039, 1.15)
    for side in (-1, 1):
        for a in (1.05, 2.1): revolve(m, onhead(side * a, 1.795, 0.033), K.skin_normal(side * a, 1.795), [(0.0066, -0.004), (0.0066, 0.0018), (0.0036, 0.0026)], 8, 'hatTrim', cap='gearDarker')
    p, u = track([(pi - 0.42, 1.664), (pi, 1.662), (pi + 0.42, 1.664)], 7, 0.026)
    ribbon(m, p, u, 0.013, 0.004, 'gearDark')
    rbox(m, onhead(pi, 1.662, 0.031), headframe(pi, 1.662), (0.018, 0.018, 0.006), 'metalLight')
    return [m]


def pompom(m, center, radius, color, seed=3.0):
    if Mold.light: return blob(m, center, (radius, radius * 0.92, radius), color, rings=5, sides=8)
    blob(m, center, (radius, radius * 0.92, radius), color, rings=9, sides=16, bump=lambda phi, t: 1 + 0.13 * math.sin(phi * 9 + seed) * math.sin(t * 6 + phi * 3) + 0.05 * math.sin(t * 11 + phi * 5))


def beanie():
    m = Mold(crease=62)
    line = lambda t: K.around(t, 1.69, 1.676, 1.644, 1.606)
    ribs = 36
    columns = 24 if Mold.light else 72
    rows = 8 if Mold.light else 16

    def body(t, v): return 0.024 + 0.03 * rise(0.5, 1, v) + (0 if Mold.light else 0.0032) * math.cos(t * ribs) * (1 - rise(0.75, 1, v))

    def knit(t, v):
        cell = int(round((t + pi) / tau * columns - 0.5))
        row = int(v * rows)
        if Mold.light: return 'lace' if row == 3 + cell % 2 else 'mirror' if row in (1, 6) and cell % 3 == 0 else 'hat'
        if row == 5 + abs(cell % 8 - 4) // 2 or row == 6 + abs(cell % 8 - 4) // 2: return 'lace'
        if row in (3, 10) and cell % 4 == 0: return 'mirror'
        return 'hat'

    shell(m, lambda t: line(t) + 0.03, body, knit, columns=columns, rows=rows, rim='hat')
    shell(m, line, lambda t, v: 0.031 + (0 if Mold.light else 0.0045) * math.cos(t * ribs) + 0.008 * math.sin(pi * min(1, max(0, v))) ** 0.5, 'hatTrim', top=lambda t: line(t) + 0.062, columns=columns, rows=2 if Mold.light else 4, lining=None)
    pompom(m, (0, 1.947, -0.01), 0.058, 'white')
    return [m]


def leafy(count, reach, seed):
    rng = random.Random(seed)
    phase = [rng.uniform(0, tau) for _ in range(3)]
    return [(reach * math.cos(tau * k / count) * (1 + 0.22 * math.sin(2 * tau * k / count + phase[0]) + 0.16 * math.sin(3 * tau * k / count + phase[1])), reach * 0.72 * math.sin(tau * k / count) * (1 + 0.2 * math.sin(3 * tau * k / count + phase[2]))) for k in range(count)]


def chin(m, color, fronts, lift=0.0092, cup=True, wide=0.0155):
    for side in (-1, 1):
        for knots in fronts:
            p, u = track([(side * a, y) for a, y in knots], 9, lift)
            ribbon(m, p, u, wide, 0.004, color, sink=0.004)
    if not cup: return
    p, u = track([(-0.62, 1.418), (0, 1.412), (0.62, 1.418)], 9, lift)
    ribbon(m, p, u, lambda t: 0.016 + 0.016 * math.sin(pi * t), 0.0075, 'gearDarker', sink=0.004)


def helmet():
    m = Mold()
    line = lambda t: K.around(t, 1.706, 1.676, 1.606, 1.588)
    thick = lambda t, v: 0.039 + 0.016 * rise(0.2, 1, v) + 0.012 * (1 - rise(0, 0.12, v))
    shell(m, line, thick, 'hat', columns=48, rows=12, rim='hatTrim')
    hoop(m, lambda t: line(t) + 0.002, 0.0505, 0.0058, 'hatTrim')
    band = lambda t: line(t) + 0.046
    belt(m, band, 0.043, 0.024, 0.0055, 'strap', 48)
    for k in range(12):
        t = tau * (k + 0.5) / 12
        rbox(m, onhead(t, band(t), 0.049), headframe(t, band(t)), (0.0085, 0.029, 0.0055), 'strapWeb')
    rng = random.Random(8)
    for t, y, r, seed in ((0.15, 1.79, 0.045, 1), (-0.75, 1.782, 0.05, 2), (1.0, 1.786, 0.048, 3), (2.0, 1.76, 0.05, 4), (2.95, 1.77, 0.055, 5), (-2.2, 1.79, 0.052, 6), (-1.5, 1.735, 0.036, 7), (1.55, 1.727, 0.034, 8), (-2.75, 1.70, 0.036, 9), (0.5, 1.835, 0.04, 10), (-2.6, 1.84, 0.04, 11)):
        v = min(1.0, (y - line(t)) / (1.85 - line(t)))
        plate(m, headspot(t, y, rng.uniform(-0.6, 0.6)), leafy(14, r, seed), 0.0018, 'hatTrim', thick(t, 0.3 + 0.75 * v) + 0.0005, dome=0.0004)
    t = 0.62
    frame = headframe(t, band(t))
    rbox(m, onhead(t, band(t) + 0.012, 0.0565), frame, (0.052, 0.04, 0.016), 'lace', 0.2)
    rbox(m, onhead(t, band(t) + 0.022, 0.0572), frame, (0.0535, 0.012, 0.0165), 'tie', 0.2)
    p, u = track([(t - 0.16, band(t - 0.16)), (t, band(t)), (t + 0.16, band(t + 0.16))], 5, 0.0625)
    ribbon(m, p, u, 0.013, 0.0035, 'strap', sink=0.003)
    if not Mold.ground: chin(m, 'strap', [[(1.32, 1.615), (1.24, 1.53), (1.0, 1.45), (0.6, 1.418)], [(2.0, 1.6), (1.72, 1.5), (1.3, 1.452), (0.95, 1.443)]])
    return [m]


def brim(m, center, inner, outer, curve, thick, color, under, sides=40, rings=4, wobble=None, fall=None, inner_square=2.4):
    tops, lows = [], []
    for r in range(rings + 1):
        w = r / rings
        top, low = [], []
        for k in range(sides):
            a = tau * k / sides
            i = (inner[0] * M.power(math.sin(a), inner_square), inner[1] * M.power(math.cos(a), inner_square))
            o = (outer[0] * math.sin(a), outer[1] * math.cos(a))
            x, z = lerp(i[0], o[0], w), lerp(i[1], o[1], w)
            h = curve(a, w) + (wobble(a, w) if wobble else 0)
            t = thick * (1 - 0.3 * w)
            top.append(m.add((x + center[0], center[1] + h, z + center[2])))
            low.append(m.add((x + center[0], center[1] + h - t, z + center[2])))
        tops.append(top)
        lows.append(low)
    tone = lambda r, k: color(r, k) if callable(color) else color
    tone2 = lambda r, k: under(r, k) if callable(under) else under
    for r in range(rings):
        for k in range(sides):
            j = (k + 1) % sides
            m.face([tops[r][k], tops[r][j], tops[r + 1][j], tops[r + 1][k]], tone(r, k), (0, 1, 0))
            m.face([lows[r][k], lows[r][j], lows[r + 1][j], lows[r + 1][k]], tone2(r, k), (0, -1, 0))
    for k in range(sides):
        j = (k + 1) % sides
        ring = [tops[-1][k], tops[-1][j], lows[-1][j], lows[-1][k]]
        m.face(ring, tone(rings - 1, k), M.minus(m.middle(ring), center))
    return tops


def crown(m, rings, color, sides=40, change=None, start=None):
    loops = []
    for y, a, b, square, z in rings:
        loop = []
        for k in range(sides):
            t = tau * k / sides
            p = (a * M.power(math.sin(t), square), y, z + b * M.power(math.cos(t), square))
            loop.append(m.add(change(p) if change else p))
        loops.append(loop)
    for r, (a, b) in enumerate(zip(loops, loops[1:])):
        tone = color(r) if callable(color) else color
        m.bridge(a, b, tone, (0, 1.72, 0))
    tip = [m.points[i] for i in loops[-1]]
    apex = m.add(change((0, rings[-1][0], rings[-1][4])) if change else (0, rings[-1][0], rings[-1][4]))
    for k in range(sides): m.face([loops[-1][k], loops[-1][(k + 1) % sides], apex], color(len(loops) - 1) if callable(color) else color, (0, 1, 0))
    return loops


def cowboy():
    m = Mold(crease=48)

    def crease(p):
        x, y, z = p
        high = rise(1.83, 1.94, y)
        pinch = rise(0.02, 0.19, z) * high
        x *= 1 - 0.3 * pinch
        dent = bell(x, 0, 0.07 + 0.02 * (1 - pinch)) * (1 - 0.35 * rise(0.12, 0.2, abs(z)))
        y -= 0.058 * dent * rise(1.92, 1.95, p[1])
        y += 0.012 * rise(0.05, 0.19, z) * high * (1 - dent)
        return (x, y, z)

    rings = [(1.684, 0.269, 0.254, 2.5, -0.004), (1.74, 0.266, 0.251, 2.5, -0.004), (1.79, 0.259, 0.244, 2.5, -0.004), (1.84, 0.247, 0.234, 2.45, -0.006), (1.89, 0.231, 0.22, 2.4, -0.008), (1.925, 0.215, 0.205, 2.35, -0.008), (1.946, 0.196, 0.187, 2.3, -0.008), (1.953, 0.17, 0.162, 2.2, -0.008), (1.953, 0.13, 0.13, 2.1, -0.008), (1.953, 0.088, 0.095, 2.0, -0.008), (1.953, 0.045, 0.055, 2.0, -0.008)]
    crown(m, rings, 'hat', change=crease)
    curve = lambda a, w: 0.105 * abs(math.sin(a)) ** 2.6 * w ** 1.7 - 0.022 * math.cos(a) ** 2 * w - 0.006 * math.sin(pi * w)
    tops = brim(m, (0, 1.692, -0.004), (0.262, 0.248), (0.435, 0.43), curve, 0.013, 'hat', 'hatTrim', sides=44, rings=5)
    edge = [mix(m.points[i], (0, m.points[i][1] - 0.02, 0), 0.0) for i in tops[-1]]
    tube(m, [M.plus(p, (0, -0.0045, 0)) for p in edge], 0.0072, 'hatTrim', 6, True)
    path, ups = [], []
    for k in range(40):
        t = tau * k / 40
        p = (0.27 * M.power(math.sin(t), 2.5), 1.718, -0.004 + 0.255 * M.power(math.cos(t), 2.5))
        path.append(p)
        ups.append(norm((M.power(math.sin(t), 1.4), 0, M.power(math.cos(t), 1.4))))
    ribbon(m, path, ups, 0.036, 0.006, 'leatherDark', True, 0.006)
    for t in (-0.95, -0.55, 0.55, 0.95, 1.57, -1.57, 2.3, -2.3):
        up = norm((M.power(math.sin(t), 1.4), 0, M.power(math.cos(t), 1.4)))
        p = (0.27 * M.power(math.sin(t), 2.5), 1.718, -0.004 + 0.255 * M.power(math.cos(t), 2.5))
        revolve(m, M.plus(p, up, 0.0045), up, [(0.0115, 0), (0.0105, 0.0038), (0.0055, 0.0055)], 10, 'brass', cap='brass')
    out = (0, 0, 1)
    spot = K.flatspot((0, 1.718, 0.2565), ((1, 0, 0), (0, 1, 0), out))
    plate(m, spot, oval(0.031, 0.0215, 3.0, 20), 0.0055, 'brass')
    plate(m, spot, oval(0.0225, 0.0135, 3.0, 20), 0.0075, 'leather')
    plate(m, spot, K.star(0.0125, 0.45), 0.0105, 'gold')
    return [m]


def fur(m, bottom, top, thick, span, columns, rows, tone='fur', seed=0.0, ragged=0.009):
    def depth(t, v):
        c = round((t - span[0]) / (span[1] - span[0]) * columns)
        r = round(v * rows)
        tuft = 0.0085 if (c + r) % 2 == 0 else 0.0
        return thick * (0.55 + 0.45 * math.sin(pi * min(1, max(0, v * 0.86 + 0.07))) ** 0.6) + tuft + 0.006 * grain(c + seed, r)

    def low(t):
        c = round((t - span[0]) / (span[1] - span[0]) * columns)
        return bottom(t) - (ragged if c % 2 == 0 else 0) - 0.004 * grain(c, seed + 3)

    def high(t):
        c = round((t - span[0]) / (span[1] - span[0]) * columns)
        return top(t) + (ragged * 0.7 if c % 2 else 0)
    closed = span[1] - span[0] > tau - 0.01
    shell(m, low, depth, tone, top=high, columns=columns, rows=rows, span=None if closed else span, lining=None)


def ushanka():
    m = Mold(crease=50)
    line = lambda t: K.around(t, 1.69, 1.68, 1.64, 1.606)

    def crowning(t, v):
        seam = abs((math.degrees(t) + 360) % 90 - 45) < 2.5
        return 0.042 + 0.02 * rise(0.25, 1, v) - (0.004 if seam and v < 0.97 else 0)
    shell(m, line, crowning, 'hat', columns=48, rows=12, rim='furDark')
    blob(m, (0, 1.9145, -0.01), (0.02, 0.009, 0.02), 'hatTrim', rings=5, sides=12)
    fuzz = Mold('corpo', 24)
    fur(fuzz, lambda t: 1.694 - 0.012 * rise(0.6, 1.25, abs(t)), lambda t: 1.795 - 0.024 * rise(0.6, 1.3, abs(t)), 0.066, (-1.32, 1.32), 26, 6)
    fur(fuzz, lambda t: 1.604, lambda t: 1.672, 0.058, (pi - 1.25, pi + 1.25), 22, 4, seed=5)
    for side in (-1, 1):
        a, b = (1.06, 2.06) if side > 0 else (-2.06, -1.06)
        fur(fuzz, lambda t: 1.468 + 0.03 * ((abs(t) - 1.56) / 0.5) ** 2, lambda t: 1.712, 0.05, (a, b), 10, 9, seed=9 + side, ragged=0.012)
        spot = headspot(side * 1.56, 1.6)
        plate(m, spot, [(-0.078, -0.082), (-0.05, -0.1), (0.05, -0.1), (0.078, -0.082), (0.082, 0.05), (0.06, 0.082), (-0.06, 0.082), (-0.082, 0.05)], 0.012, 'hat', 0.052, rings=2, dome=0.004)
        if not Mold.ground:
            top = onhead(side * 1.56, 1.462, 0.034)
            tube(m, [top, M.plus(top, (side * 0.006, -0.03, 0.004)), M.plus(top, (side * 0.002, -0.066, 0.012)), M.plus(top, (side * 0.008, -0.09, 0.01))], [0.0052, 0.0048, 0.0048, 0.0075], 'leatherDark', 6)
    spot = headspot(0.0, 1.745, lift=0.085)
    plate(m, spot, oval(0.031, 0.031, 2, 18), 0.006, 'brass', 0.074)
    plate(m, spot, K.star(0.0265, 0.43), 0.0105, 'star', 0.074, dome=0.003, rings=0)
    return [m, fuzz]


def tactical():
    m = Mold(crease=36)
    line = lambda t: K.around(t, 1.708, 1.7, 1.69, 1.606)
    thick = lambda t, v: 0.037 + 0.0165 * rise(0.15, 1, v) + 0.004 * bell(turn(t), 0, 0.5) * bell(v, 0.3, 0.3)
    shell(m, line, thick, 'gearDark', columns=52, rows=13, rim='gearDarker')
    hoop(m, line, 0.0385, 0.0052, 'gearDarker', 52)
    for x in (-0.062, 0.062):
        p, u = slice_path(x, 42, 146, 15, 0.0535)
        ribbon(m, p, u, 0.012, 0.0035, 'gearDarker', sink=0.006)
    p, u = slice_path(0.0, 66, 138, 11, 0.0528)
    ribbon(m, p, u, 0.058, 0.0024, 'gearOliveDark', sink=0.006)
    for side in (-1, 1):
        rail = [(side * a, y) for a, y in ((0.74, 1.742), (1.0, 1.742), (1.4, 1.735), (1.8, 1.722), (2.12, 1.702))]
        p, u = track(rail, 15, 0.041)
        ribbon(m, p, u, 0.034, 0.0125, 'gearDarker', sink=0.008)
        for k in range(2, 14, 2):
            t = tuple(M.minus(p[min(14, k + 1)], p[k - 1]))
            rbox(m, M.plus(p[k], u[k], 0.0125), K.basis(u[k], norm(M.cross(u[k], t))), (0.0125, 0.0125, 0.004), 'strapWeb')
        plate(m, headspot(side * 1.02, 1.792, side * -0.1), oval(0.034, 0.0215, 5, 16), 0.0028, 'gearOlive', 0.0485, rings=0)
        plate(m, headspot(side * 2.35, 1.772), oval(0.036, 0.024, 5, 16), 0.0028, 'gearOlive', 0.05, rings=0)
    spot = headspot(0.0, 1.772)
    plate(m, spot, [(-0.036, 0.03), (-0.025, 0.036), (0.025, 0.036), (0.036, 0.03), (0.027, -0.036), (0.018, -0.042), (-0.018, -0.042), (-0.027, -0.036)], 0.0085, 'gearDarker', 0.049, rings=0)
    frame = headframe(0.0, 1.772)
    rbox(m, onhead(0, 1.774, 0.063), frame, (0.034, 0.036, 0.016), 'metalDark', 0.22)
    rbox(m, onhead(0, 1.774, 0.0715), frame, (0.02, 0.0215, 0.007), 'gearDarker', 0.3)
    for x in (-0.024, 0.024): revolve(m, M.plus(onhead(0, 1.797, 0.0585), (x, 0, 0)), frame[2], [(0.0038, -0.002), (0.0034, 0.0015)], 8, 'metalLight', cap='metalLight')
    if not Mold.ground:
        chin(m, 'strap', [[(1.12, 1.71), (1.06, 1.6), (0.92, 1.48), (0.58, 1.42)], [(2.2, 1.64), (2.0, 1.52), (1.5, 1.452), (0.9, 1.436)]])
    muffs = Mold('corpo', 36)
    for side in (-1, 1):
        t, y = side * 1.6, 1.565
        n = norm(M.plus(K.skin_normal(t, y), (0, -0.02, 0)))
        at = K.skin(t, y)
        stretch = (0.92, 1.18)
        revolve(muffs, at, n, [(0.049, -0.008), (0.056, 0.006), (0.0565, 0.022), (0.05, 0.03)], 20, 'gearDarker', stretch=stretch)
        revolve(muffs, at, n, [(0.044, 0.027), (0.0535, 0.031), (0.055, 0.046), (0.0495, 0.0595), (0.034, 0.0665)], 20, 'gearOlive', stretch=stretch, cap='gearOlive')
        plate(muffs, K.flatspot(M.plus(at, n, 0.0665), K.basis(n)), oval(0.021, 0.027, 2.6, 16), 0.0032, 'gearOliveDark', rings=0)
        revolve(muffs, M.plus(at, (0, -0.038, 0.012)), n, [(0.0085, 0.05), (0.0085, 0.069), (0.006, 0.071)], 10, 'metalDark', cap='metalDark')
        arm = [M.plus(at, n, 0.056), M.plus(M.plus(at, n, 0.066), (0, 0.055, 0)), M.plus(M.plus(at, n, 0.064), (0, 0.1, 0)), onhead(t, 1.735, 0.055)]
        tube(muffs, spline(arm, 8), 0.0062, 'metalDark', 6)
        rbox(muffs, onhead(t, 1.736, 0.056), headframe(t, 1.736), (0.03, 0.026, 0.012), 'gearDarker')
    mic = Mold('frente', 40)
    if not Mold.ground:
        n = K.skin_normal(-1.45, 1.52)
        path = [M.plus(K.skin(-1.5, 1.53), n, 0.045), onhead(-1.25, 1.5, 0.045), onhead(-0.95, 1.475, 0.034), onhead(-0.62, 1.467, 0.026), onhead(-0.4, 1.469, 0.024)]
        tube(mic, spline(path, 12), 0.0042, 'gearDarker', 6)
        blob(mic, onhead(-0.33, 1.47, 0.024), (0.0175, 0.0125, 0.0125), 'black', K.headframe(-0.33, 1.47), rings=6, sides=10)
        return [m, muffs, mic]
    return [m, muffs]


def burglar():
    m = Mold(crease=62)
    line = lambda t: K.around(t, 1.694, 1.684, 1.652, 1.618)
    ribs, columns = 30, 60
    shell(m, lambda t: line(t) + 0.026, lambda t, v: 0.0215 + 0.0175 * rise(0.45, 0.95, v) + 0.0032 * math.cos(t * ribs) * (1 - rise(0.8, 1, v)), 'gearDarker', columns=columns, rows=13)

    def cuff(t, v): return 0.0285 + 0.0042 * math.cos(t * ribs) + 0.0085 * math.sin(pi * min(1, max(0, v))) ** 0.5
    shell(m, line, cuff, lambda t, v: 'wine' if 0.34 < v < 0.7 else 'gearDark', top=lambda t: line(t) + 0.068, columns=columns, rows=6, lining=None)
    blob(m, (0, 1.893, -0.01), (0.014, 0.008, 0.014), 'gearDark', rings=5, sides=10)
    spot = headspot(0.72, line(0.72) + 0.034)
    plate(m, spot, oval(0.024, 0.0165, 6, 16), 0.004, 'leather', 0.0385, rings=0)
    plate(m, spot, oval(0.0062, 0.0062, 2, 10, 0, 0.0025), 0.0055, 'leatherDark', 0.0385, rings=0)
    plate(m, spot, [(-0.0032, 0.0), (0.0032, 0.0), (0.0052, -0.0105), (-0.0052, -0.0105)], 0.0055, 'leatherDark', 0.0385, rings=0)
    return [m]


def builder():
    m = Mold(crease=36)
    line = lambda t: K.around(t, 1.716, 1.7, 1.672, 1.64)
    thick = lambda t, v: 0.034 + 0.026 * rise(0.05, 0.9, v)
    shell(m, line, thick, 'hat', columns=48, rows=12, rim='hatTrim')
    top, low = [], []
    count = 48
    loops = []
    for reach, drop in ((0.03, 0.012), (0.05, 0.004), (0.068, -0.004), (0.07, -0.0095), (0.05, -0.009), (0.026, -0.002)):
        loop = []
        for k in range(count):
            t = lerp(-pi, pi, k / count)
            n = K.skin_normal(t, line(t))
            flat = norm((n[0], 0, n[2]))
            ahead = 1 + 0.95 * (1 - rise(0.2, 1.05, bent(t))) - 0.25 * rise(1.4, 2.4, bent(t))
            far = 0.03 + (reach - 0.03) * ahead if reach > 0.03 else reach
            loop.append(m.add(M.plus(M.plus(K.skin(t, line(t)), flat, far), (0, 1, 0), drop)))
        loops.append(loop)
    for a, b in zip(loops, loops[1:]):
        for k in range(count):
            j = (k + 1) % count
            ring = [a[k], a[j], b[j], b[k]]
            i = loops.index(a)
            m.face(ring, 'hatTrim' if i >= 3 else 'hat', (0, 1, 0) if i < 2 else M.minus(m.middle(ring), (0, m.middle(ring)[1] + 0.02, 0)) if i == 2 else (0, -1, 0))
    for x, wide in ((0.0, 0.05), (-0.082, 0.026), (0.082, 0.026)):
        a, b = (34, 148) if x == 0 else (42, 140)
        p, u = slice_path(x, a, b, 17, 0.0525)
        height = 0.0155 if x == 0 else 0.0105
        ribbon(m, p, u, lambda t, w=wide: w * (0.55 + 0.45 * math.sin(pi * t) ** 0.4), height, 'hat', sink=0.016)
    for side in (-1, 1): rbox(m, onhead(side * 1.5, 1.712, 0.047), headframe(side * 1.5, 1.712), (0.046, 0.02, 0.016), 'hatTrim')
    spot = headspot(0.0, 1.756)
    plate(m, spot, [(-0.034, 0.024), (0.034, 0.024), (0.034, -0.006), (0.02, -0.022), (0, -0.031), (-0.02, -0.022), (-0.034, -0.006)], 0.004, 'white', 0.0545, rings=0)
    plate(m, spot, [(-0.0045, 0.016), (0.0045, 0.016), (0.0035, -0.006), (-0.0035, -0.006)], 0.006, 'red', 0.0545, rings=0)
    plate(m, spot, oval(0.0044, 0.0044, 2, 8, 0, -0.0145), 0.006, 'red', 0.0545, rings=0)
    p, u = track([(-0.6, 1.738), (0.0, 1.742), (0.6, 1.738)], 5, 0)
    if not Mold.ground: chin(m, 'strap', [[(1.45, 1.67), (1.38, 1.56), (1.1, 1.45), (0.6, 1.416)]], cup=True, wide=0.0135)
    return [m]


def straw():
    m = Mold(crease=22)
    rings = [(1.686, 0.267, 0.252, 2.5, -0.004)]
    profile = [(1.70, 0.27), (1.724, 0.27), (1.748, 0.269), (1.77, 0.267), (1.792, 0.262), (1.814, 0.254), (1.836, 0.243), (1.857, 0.228), (1.876, 0.208), (1.892, 0.182), (1.904, 0.15), (1.912, 0.112), (1.917, 0.07), (1.919, 0.03)]
    for k, (y, a) in enumerate(profile):
        rings.append((y, a + 0.0045, (a + 0.0045) * 0.945, 2.45 - 0.03 * k, -0.005))
        if 2 < k < len(profile) - 1: rings.append((y + 0.0035, a - 0.002, (a - 0.002) * 0.945, 2.45 - 0.03 * k, -0.005))

    def tone(r):
        if r == 0: return 'strawDark'
        return 'straw' if (r // 2) % 2 else 'strawDark'
    crown(m, rings, tone, sides=44)
    path, ups = [], []
    for k in range(44):
        t = tau * k / 44
        path.append((0.272 * M.power(math.sin(t), 2.45), 1.7215, -0.004 + 0.257 * M.power(math.cos(t), 2.45)))
        ups.append(norm((M.power(math.sin(t), 1.4), 0, M.power(math.cos(t), 1.4))))
    ribbon(m, path, ups, 0.03, 0.0055, 'gearOlive', True, 0.008)
    ribbon(m, [M.plus(q, (0, 0.0, 0)) for q in path], ups, 0.0085, 0.0075, 'gearOliveDark', True, 0.008)
    curve = lambda a, w: -0.034 * w ** 1.4 + 0.012 * math.sin(3 * a + 0.8) * w ** 2 + 0.02 * abs(math.sin(a)) ** 3 * w
    tone2 = lambda r, k: 'straw' if (r + (k // 2) % 2) % 2 == 0 else 'strawDark'
    tops = brim(m, (0, 1.694, -0.004), (0.262, 0.248), (0.462, 0.455), curve, 0.011, tone2, 'strawDark', sides=48, rings=7, wobble=lambda a, w: 0.0022 if round(w * 7) % 2 else 0.0)
    rng = random.Random(5)
    for k in range(0, 48):
        a = tau * (k + rng.uniform(-0.3, 0.3)) / 48
        base = (0.456 * math.sin(a), 1.694 + curve(a, 1.0) - 0.004, -0.004 + 0.449 * math.cos(a))
        away = norm((math.sin(a + rng.uniform(-0.5, 0.5)), rng.uniform(-0.35, 0.15), math.cos(a + rng.uniform(-0.5, 0.5))))
        tube(m, [base, M.plus(base, away, rng.uniform(0.016, 0.034))], [0.0042, 0.0022], 'straw' if k % 3 else 'strawDark', 4)
    for angle, big in ((0.95, 1.0), (1.22, 0.72)):
        out = norm((M.power(math.sin(angle), 1.4), 0.12, M.power(math.cos(angle), 1.4)))
        spot = M.plus((0.272 * M.power(math.sin(angle), 2.45), 1.728, -0.004 + 0.257 * M.power(math.cos(angle), 2.45)), out, 0.008)
        frame = K.basis(out)
        for k in range(8):
            a = tau * k / 8
            way = M.plus(scaled(frame[0], math.cos(a)), frame[1], math.sin(a))
            blob(m, M.plus(M.plus(spot, way, 0.0175 * big), out, 0.002), (0.0068 * big, 0.0118 * big, 0.0036), 'lace', (M.cross(way, out), way, out), rings=4, sides=6)
        blob(m, M.plus(spot, out, 0.0045), (0.0098 * big, 0.0098 * big, 0.0062), 'schoolLight', frame, rings=5, sides=8)
        for s in (-1, 1): plate(m, K.flatspot(M.plus(spot, out, -0.002), frame), [(s * 0.012 * big, -0.012 * big), (s * 0.034 * big, -0.018 * big), (s * 0.044 * big, -0.033 * big), (s * 0.024 * big, -0.03 * big)], 0.003, 'gearOlive', rings=0)
    return [m]


def beret():
    m = Mold(crease=60)
    line = lambda t: K.around(t, 1.712, 1.694, 1.662, 1.628)
    belt(m, lambda t: line(t) + 0.012, 0.014, 0.027, 0.0055, 'leatherDark', 48)
    sides = 48
    rows = [(0.022, 0.0175, 0.0), (0.03, 0.03, 0.15), (0.043, 0.052, 0.42), (0.062, 0.071, 0.72), (0.086, 0.078, 0.92), (0.11, 0.066, 1.0)]
    loops = []
    for up, out, lean in rows:
        loop = []
        for k in range(sides):
            t = lerp(-pi, pi, k / sides)
            y = line(t) + up
            n = K.skin_normal(t, line(t) + min(up, 0.03))
            flat = norm((n[0], 0, n[2]))
            p = M.plus(K.skin(t, min(y, 1.74)), flat, out * (1 + 0.62 * lean * max(0, math.sin(t + 0.35)) - 0.3 * lean * max(0, -math.sin(t + 0.35))))
            y += 0.05 * lean * (1 - max(0, math.sin(t + 0.35)) * 1.75) + 0.0045 * math.sin(t * 9 + up * 40) * lean
            loop.append(m.add((p[0], y, p[2])))
        loops.append(loop)
    base = [m.points[i] for i in loops[-1]]
    middle = (0.03, 1.905, -0.02)
    for k, h in ((0.8, 0.55), (0.55, 0.85), (0.28, 0.97)):
        loop = []
        for i, p in enumerate(base):
            t = lerp(-pi, pi, i / sides)
            q = mix(middle, p, k)
            dent = 0.012 * bell(k, 0.55, 0.3) * math.sin(t * 2 + 0.6)
            loop.append(m.add((q[0], lerp(p[1], middle[1], h) + dent, q[2])))
        loops.append(loop)
    for a, b in zip(loops, loops[1:]): m.bridge(a, b, 'hat', (0.02, 1.74, 0))
    apex = m.add(middle)
    for k in range(sides): m.face([loops[-1][k], loops[-1][(k + 1) % sides], apex], 'hat', (0, 1, 0))
    tube(m, [(0.03, 1.9, -0.02), (0.031, 1.915, -0.02), (0.036, 1.928, -0.018)], [0.0065, 0.0052, 0.0045], 'hatTrim', 7)
    t = -0.62
    spot = headspot(t, line(t) + 0.05)
    plate(m, spot, [(-0.017, 0.019), (0, 0.0235), (0.017, 0.019), (0.0165, -0.003), (0.0, -0.022), (-0.0165, -0.003)], 0.006, 'brass', 0.054, rings=0, sink=0.012)
    plate(m, spot, K.star(0.0105, 0.45), 0.0085, 'lace', 0.054, rings=0)
    bow = onhead(pi, line(pi) + 0.012, 0.02)
    for s in (-1, 1):
        tail = [bow, M.plus(bow, (s * 0.014, -0.028, -0.008)), M.plus(bow, (s * 0.02, -0.058, -0.004))]
        ribbon(m, spline(tail, 5), [(0, 0, -1)] * 5, 0.0105, 0.003, 'leatherDark')
    return [m]


def headscarf():
    m = Mold(crease=46)
    line = lambda t: K.around(t, 1.688, 1.682, 1.652, 1.626)

    def thick(t, v):
        back = rise(1.2, 3.0, bent(t))
        fold = 0.0042 * back * math.sin(t * 26 + v * 5) * bell(v, 0.12, 0.3)
        return 0.0165 + 0.008 * rise(0.2, 1, v) + fold

    shell(m, line, thick, 'hat', columns=24 if Mold.light else 56, rows=6 if Mold.light else 12, rim='hatTrim')
    belt(m, lambda t: line(t) + 0.01, 0.0175, 0.021, 0.0042, 'hatTrim', 24 if Mold.light else 56)
    dots = [(t * tau / 9 + (0.35 if row % 2 else 0), y) for row, y in enumerate((1.752, 1.806)) for t in range(9 if row == 0 else 7)]
    for i, (t, y) in enumerate(dots):
        if bent(t) > 2.75 and y < 1.77: continue
        spot = headspot(t, y, 0.5 * math.sin(i * 2.4))
        depth = thick(t, 0.6) + (0.0006 if y < 1.77 else 0.0028)
        plate(m, spot, oval(0.0145, 0.0145, 2, 6) if Mold.light else oval(0.0115, 0.0115, 2, 12), 0.0014, 'lace', depth, rings=0, dome=0.0004)
        for k in range(0 if Mold.light else 4):
            a = pi / 4 + k * pi / 2
            plate(m, spot, oval(0.0042, 0.0042, 2, 8, 0.0215 * math.cos(a), 0.0215 * math.sin(a)), 0.0014, 'lace', depth, rings=0)
    knot = onhead(pi, 1.634, 0.03)
    blob(m, knot, (0.024, 0.019, 0.017), 'hatTrim', square=2.3, rings=7, sides=12)
    for s, far, low in ((-1, 0.046, 0.12), (1, 0.034, 0.146)):
        tail = [knot, M.plus(knot, (s * far * 0.6, -low * 0.35, -0.02)), M.plus(knot, (s * far, -low * 0.72, -0.016)), M.plus(knot, (s * far * 1.1, -low, -0.004))]
        ribbon(m, spline(tail, 9), [norm((s * 0.2, 0.1, -1))] * 9, lambda t: 0.018 + 0.03 * math.sin(pi * min(1, t * 0.95 + 0.05)) ** 0.8 * (1 - 0.45 * rise(0.7, 1, t)), 0.0055, 'hat', edge='hatTrim')
    return [m]


def rider():
    m = Mold(crease=40)
    def line(t): return lerp(1.708, 1.4, rise(0.96, 1.22, bent(t)))
    def thick(t, v):
        low = 1 - rise(0.0, 0.25, v)
        return 0.05 + 0.016 * rise(0.45, 1, v) - 0.006 * low * rise(1.2, 1.6, bent(t)) + 0.006 * bell(bent(t), pi, 0.9) * bell(v, 0.35, 0.25)

    shell(m, line, thick, 'hat', columns=64, rows=13, rim='gearDarker')
    for x, wide in ((-0.05, 0.03), (0.05, 0.03)):
        p, u = slice_path(x, 34, 178, 21, 0.0655)
        fixed = []
        for q, n in zip(p, u):
            theta = math.atan2(q[0], q[2] - M.head_at(min(q[1], 1.845))[4])
            bottom = line(theta)
            v = max(0.0, min(1.0, (q[1] - bottom) / (1.85 - bottom)))
            fixed.append(M.plus(M.plus(q, n, -0.0655), n, thick(theta, 0.12 + 0.88 * v) - 0.002))
        ribbon(m, fixed, u, wide, 0.0034, 'white', sink=0.012)
    for side in (-1, 1):
        spot = headspot(side * 2.0, 1.575)
        flip = lambda pts: [(side * a, b) for a, b in pts]
        plate(m, spot, flip([(-0.12, 0.03), (0.075, 0.05), (0.1, 0.034), (-0.1, 0.008)]), 0.003, 'white', 0.0605, rings=0)
        plate(m, spot, flip([(-0.085, -0.002), (0.1, 0.022), (0.115, 0.008), (-0.065, -0.02)]), 0.003, 'gearDark', 0.0605, rings=0)
        revolve(m, onhead(side * 1.34, 1.655, 0.047), K.skin_normal(side * 1.34, 1.655), [(0.03, 0), (0.03, 0.014), (0.025, 0.0185), (0.013, 0.0185), (0.011, 0.0155)], 18, 'gearDark', cap='metalLight')
    visor = Mold('corpo', 30)
    shell(visor, lambda t: 1.722 + 0.004 * math.cos(t), lambda t, v: 0.0745 + 0.008 * math.sin(pi * v), 'visor', top=lambda t: 1.81 - 0.05 * rise(0.5, 1.25, abs(t)), columns=26, rows=5, span=(-1.22, 1.22), rim='gearDarker', under=0.066, lining=None)
    path = [onhead(lerp(-1.24, 1.24, k / 24), 1.7225 + 0.012 * rise(0.8, 1.24, abs(lerp(-1.24, 1.24, k / 24))), 0.0765) for k in range(25)]
    for a, wide in ((0.36, 0.034), (0.56, 0.012)): plate(visor, headspot(a, 1.76), [(-wide / 2 - 0.012, -0.03), (wide / 2 - 0.012, -0.03), (wide / 2 + 0.012, 0.022), (-wide / 2 + 0.012, 0.022)], 0.0018, 'visorShine', 0.0825, rings=0)
    tube(visor, path, 0.0052, 'gearDarker', 6)
    lip = [onhead(lerp(-1.02, 1.02, k / 24), 1.705, 0.049) for k in range(25)]
    tube(m, lip, 0.0072, 'gearDarker', 6)
    chinbar = Mold('frente', 40)
    low = lambda t: 1.392 + 0.008 * rise(0.6, 1.1, abs(t))
    high = lambda t: 1.496 + 0.028 * rise(0.35, 1.1, abs(t))
    depth = lambda t, v: 0.05 + 0.02 * bell(t, 0, 0.55) * (0.65 + 0.35 * v)
    shell(chinbar, low, depth, 'hat', top=high, columns=30, rows=6, span=(-1.2, 1.2), rim='gearDarker', under=0.012, lining='gearDarker')
    tube(chinbar, [onhead(lerp(-1.08, 1.08, k / 24), high(lerp(-1.08, 1.08, k / 24)), depth(lerp(-1.08, 1.08, k / 24), 1) - 0.004) for k in range(25)], 0.0068, 'gearDarker', 6)
    plate(chinbar, headspot(0.0, 1.444), oval(0.05, 0.0225, 4, 20), 0.0035, 'gearDarker', 0.067, rings=0)
    for k in range(-1, 2): rbox(chinbar, onhead(0, 1.444 + k * 0.0125, 0.0715), headframe(0, 1.444), (0.076 - 0.012 * abs(k), 0.0052, 0.006), 'metalLight')
    for side in (-1, 1): plate(chinbar, headspot(side * 0.72, 1.448), oval(0.025, 0.0095, 5, 14), 0.0032, 'white', 0.0585, rings=0)
    return [m, visor, chinbar]


