import math, random
from mathutils import Vector
from mathutils.geometry import delaunay_2d_cdt
import MASCARA_manequim as M
import CABECA_kit as K
from CABECA_kit import Mold, shell, tube, ribbon, revolve, rbox, blob, plate, track, headspot, headframe, oval, spline, onhead, lerp, mix, norm, scaled, rise, bell, tau

pi = math.pi


def front_plane(side, x=0.087, y=1.587, lift=0.026, flat=0.55):
    a = math.atan2(side * x, 0.22)
    n = K.skin_normal(a, y)
    n = norm((n[0] * flat, n[1] * 0.4 - 0.03, n[2]))
    p = onhead(a, y, lift)
    return p, K.basis(n)


def loop3(center, frame, outline, lift=0.0): return [M.plus(M.plus(M.plus(center, frame[0], x), frame[1], y), frame[2], lift) for x, y in outline]


def temples(m, hinges, color, radius=0.0042, tip='gearDarker', y=1.612):
    for side, hinge in zip((-1, 1), hinges):
        way = [hinge, onhead(side * 0.98, y + 0.002, 0.012), onhead(side * 1.3, y + 0.004, 0.0085), onhead(side * 1.6, y + 0.006, 0.0085), onhead(side * 1.78, y - 0.016, 0.0085), onhead(side * 1.86, y - 0.05, 0.0085)]
        path = spline(way, 13)
        tube(m, path[:9], radius, color, 6, flat=1.25)
        tube(m, path[8:], [radius * 1.25] * 5, tip, 6)


def teardrop(side, w=0.0555, h=0.0455, count=24):
    out = []
    for k in range(count):
        a = tau * k / count
        x, y = math.cos(a), math.sin(a)
        droop = 0.5 * max(0, -y) * (0.5 - 0.5 * x)
        out.append((side * (x * w * (1 + 0.05 * max(0, y)) + droop * 0.03), (y * h if y > 0 else y * h * 1.12) + (0.0035 if y > 0.6 else 0)))
    return out


def sunglasses():
    m = Mold(crease=40)
    hinges = []
    for side in (-1, 1):
        p, frame = front_plane(side, 0.083, 1.588, 0.027)
        shape = teardrop(side)
        plate(m, K.flatspot(p, frame), shape, 0.0042, 'lens', -0.002, bevel=0.3, dome=0.0045, rings=2, sink=0.002)
        tube(m, loop3(p, frame, shape, 0.0008), 0.0036, 'gold', 6, True)
        plate(m, K.flatspot(p, frame), [(side * 0.0 - 0.018, -0.012), (side * 0.0 - 0.008, -0.012), (0.012, 0.022), (0.002, 0.022)], 0.0012, 'visorShine', 0.0047, rings=0, sink=0.002)
        hinges.append(M.plus(M.plus(p, frame[0], side * 0.0565), frame[1], 0.018))
    temples(m, hinges, 'gold', 0.0036)
    for y, up, bow in ((1.608, 0.031, 0.004), (1.592, 0.033, 0.0095)): tube(m, spline([onhead(-0.17, y, up - 0.001), onhead(0, y + bow, up + 0.0035), onhead(0.17, y, up - 0.001)], 7), 0.0031, 'gold', 6)
    return [m]


def aviator():
    m = Mold(crease=38)
    p, u = track([(0.62, 1.592, 0.0055), (1.0, 1.612, 0.002), (1.45, 1.648), (2.1, 1.642), (pi, 1.628), (-2.1 + tau, 1.642), (-1.45 + tau, 1.648), (-1.0 + tau, 1.612, 0.002), (-0.62 + tau, 1.592, 0.0055)], 41, 0.0042)
    ribbon(m, p, u, 0.034, 0.0065, 'leather', sink=0.007, edge='leatherDark')
    for a in (2.45, 2.7):
        rbox(m, onhead(a, 1.636, 0.0095), headframe(a, 1.636), (0.006, 0.042, 0.007), 'brass')
    for h in (-0.018, 0.018): rbox(m, onhead(2.575, 1.636 + h, 0.0095), headframe(2.575, 1.636), (0.05, 0.006, 0.007), 'brass')
    for side in (-1, 1):
        p, frame = front_plane(side, 0.084, 1.59, 0.0, 0.8)
        stretch = (1.08, 0.94)
        revolve(m, p, frame[2], [(0.061, -0.012), (0.062, 0.006), (0.057, 0.0145), (0.05, 0.017)], 22, 'leather', stretch=stretch)
        revolve(m, p, frame[2], [(0.047, 0.012), (0.0505, 0.017), (0.0505, 0.03), (0.047, 0.034), (0.0405, 0.034), (0.039, 0.0295)], 22, 'brass', stretch=stretch)
        plate(m, K.flatspot(p, frame), oval(0.0425, 0.037, 2, 22), 0.002, 'visor', 0.0285, dome=0.0055, rings=2, sink=0.002)
        for x, w in ((-0.012, 0.0115), (0.006, 0.0045)): plate(m, K.flatspot(p, frame), [(x - w / 2 - 0.009, -0.017), (x + w / 2 - 0.009, -0.017), (x + w / 2 + 0.009, 0.02), (x - w / 2 + 0.009, 0.02)], 0.0014, 'visorShine', 0.0345, rings=0, sink=0.003)
        for k in range(6):
            a = tau * (k + 0.5) / 6
            q = M.plus(M.plus(M.plus(p, frame[0], 0.0565 * stretch[0] * math.cos(a)), frame[1], 0.0565 * stretch[1] * math.sin(a)), frame[2], 0.0135)
            blob(m, q, (0.0038, 0.0038, 0.0032), 'brass', frame, rings=4, sides=6)
        rbox(m, onhead(side * 0.665, 1.594, 0.0145), headframe(side * 0.665, 1.594), (0.018, 0.04, 0.011), 'brass')
    bridge = [onhead(-0.17, 1.6, 0.0245), onhead(0, 1.606, 0.0315), onhead(0.17, 1.6, 0.0245)]
    tube(m, spline(bridge, 7), 0.0078, 'leatherDark', 8)
    return [m]


def visor(m, shape, lens, rim, shine, low=1.527, high=1.66, wide=0.66, depth=0.034, stretch=None):
    count = 44
    ring = []
    for k in range(count):
        a = tau * k / count
        x, y = M.power(math.cos(a), 3.6), M.power(math.sin(a), 3.0)
        notch = 0.024 * bell(x, 0, 0.17) if y < 0 else 0.0
        ring.append((x * wide * (1 - 0.07 * max(0, -y)), lerp(low, high, (y + 1) / 2) + notch))
    layers = [(1.03, -0.004), (1.045, depth * 0.45), (1.035, depth * 0.88), (0.985, depth), (0.915, depth * 0.985), (0.895, depth * 0.87)]
    middle = (0.0, (low + high) / 2 + 0.004)
    put = lambda k, h: [m.add(onhead(middle[0] + (a - middle[0]) * k, middle[1] + (y - middle[1]) * k, h)) for a, y in ring]
    loops = [put(k, h) for k, h in layers]
    for i, (a, b) in enumerate(zip(loops, loops[1:])):
        for k in range(count):
            j = (k + 1) % count
            quad = [a[k], a[j], b[j], b[k]]
            core = onhead(ring[k][0] * 0.96, middle[1] + (ring[k][1] - middle[1]) * 0.96, depth * 0.4)
            m.face(quad, rim, M.minus(m.middle(quad), core))
    points, edges, faces = [], [], []

    def polygon(outline):
        start = len(points)
        points.extend(Vector(p) for p in outline)
        faces.append(list(range(start, start + len(outline))))

    inner = [(middle[0] + (a - middle[0]) * 0.895, middle[1] + (y - middle[1]) * 0.895) for a, y in ring]
    polygon([(a, (y - 1.6) * 4) for a, y in inner])
    bands = [[(x - w / 2 - 0.05, (low + 0.022 - 1.6) * 4), (x + w / 2 - 0.05, (low + 0.022 - 1.6) * 4), (x + w / 2 + 0.05, (high - 0.02 - 1.6) * 4), (x - w / 2 + 0.05, (high - 0.02 - 1.6) * 4)] for x, w in shine]
    for band in bands: polygon(band)
    hit = lambda poly, x, y: sum((ay > y) != (by > y) and x < (bx - ax) * (y - ay) / (by - ay) + ax for (ax, ay), (bx, by) in zip(poly, poly[1:] + poly[:1])) % 2 == 1
    outline = [(a, (y - 1.6) * 4) for a, y in inner]
    for i in range(-9, 10):
        for k in (-1, 0, 1):
            q = (i * wide / 10.5, ((middle[1] - 1.6) * 4) + k * 0.13)
            if hit(outline, *q) and all(abs(q[0] - p[0]) + abs(q[1] - p[1]) > 0.035 for p in outline): points.append(Vector(q))
    verts, _, triangles, *_ = delaunay_2d_cdt(points, edges, faces, 0, 1e-6)
    index = []
    for v in verts:
        y = v.y / 4 + 1.6
        edge = min(1.0, max(0.0, 1 - max(abs(v.x / (wide * 0.895)) ** 4, abs((y - middle[1]) / ((high - low) * 0.4475)) ** 4)))
        index.append(m.add(onhead(v.x, y, depth * 0.87 + 0.0055 * edge ** 0.6)))
    for t in triangles:
        x, y = sum(verts[i].x for i in t) / 3, sum(verts[i].y for i in t) / 3
        if not hit(outline, x, y): continue
        m.face([index[i] for i in t], shape if any(hit(b, x, y) for b in bands) else lens, K.skin_normal(x, 1.6))


def strapping(m, color, width, start=0.62, y=1.6, edge=None, lift=0.0042):
    p, u = track([(start, y, 0.0065), (1.0, y + 0.018, 0.0035), (1.45, 1.65), (2.1, 1.644), (pi, 1.63), (tau - 2.1, 1.644), (tau - 1.45, 1.65), (tau - 1.0, y + 0.018, 0.0035), (tau - start, y, 0.0065)], 41, lift)
    ribbon(m, p, u, width, 0.006, color, sink=0.007, edge=edge)


def ballistic():
    m = Mold(crease=34)
    strapping(m, 'gearOlive', 0.04, edge='gearOliveDark')
    visor(m, 'visorShine', 'lens', 'gearDarker', ((-0.3, 0.13), (-0.12, 0.04), (0.36, 0.04)), wide=0.72)
    for side in (-1, 1):
        rbox(m, onhead(side * 0.775, 1.598, 0.017), headframe(side * 0.775, 1.598), (0.026, 0.05, 0.02), 'gearDark')
        rbox(m, onhead(side * 1.0, 1.619, 0.0165), headframe(side * 1.0, 1.619), (0.012, 0.048, 0.008), 'gearDarker')
        for k in range(3): rbox(m, onhead(side * (0.16 + 0.15 * k), 1.6635 - 0.0005 * k, 0.017), K.basis(K.skin_normal(side * (0.16 + 0.15 * k), 1.66)), (0.02, 0.007, 0.017), 'gearDark')
    return [m]


def rounds():
    m = Mold(crease=50)
    hinges = []
    for side in (-1, 1):
        p, frame = front_plane(side, 0.086, 1.584, 0.027)
        shape = oval(0.0455, 0.0445, 2, 24)
        tube(m, loop3(p, frame, shape), 0.0052, 'glasses', 7, True)
        tube(m, loop3(p, frame, oval(0.0405, 0.0395, 2, 24), 0.0012), 0.0022, 'gold', 5, True)
        hinges.append(M.plus(M.plus(p, frame[0], side * 0.0495), frame[1], 0.012))
        blob(m, M.plus(M.plus(p, frame[0], side * 0.0485), frame[1], 0.012), (0.0062, 0.0062, 0.005), 'gold', frame, rings=5, sides=8)
    tube(m, spline([onhead(-0.19, 1.592, 0.029), onhead(0, 1.606, 0.034), onhead(0.19, 1.592, 0.029)], 9), 0.0046, 'glasses', 7)
    temples(m, hinges, 'glasses', 0.0042, 'glasses')
    return [m]


def cloth(angle, y, base=1.445, flare=0.25):
    if y >= base: return K.skin(angle, y)
    p, n = K.skin(angle, base), K.skin_normal(angle, base)
    flat = norm((n[0], 0, n[2]))
    return M.plus((p[0], y, p[2]), flat, (base - y) * flare)


def cloth_normal(angle, y, base=1.445):
    n = K.skin_normal(angle, max(y, base))
    return norm((n[0], n[1] if y >= base else 0.15, n[2]))


def bandana():
    m = Mold(crease=50)
    low = lambda t: lerp(1.318, 1.442, rise(0.0, 1.2, abs(t)) ** 0.8)
    high = lambda t: K.around(t, 1.557, 1.546, 1.524, 1.524)

    def depth(t, v):
        nose = 0.019 * bell(t, 0, 0.2) * rise(0.55, 0.96, v)
        fold = 0.005 * math.sin(abs(t) * 9 + v * 6.5) * rise(0.18, 0.6, abs(t)) * math.sin(pi * v)
        return 0.0125 + nose + fold
    span = (-1.72, 1.72)
    shell(m, low, depth, 'mask', top=high, columns=20 if Mold.light else 40, rows=5 if Mold.light else 9, span=span, rim='maskTrim', surface=cloth, normal=cloth_normal, lining='maskTrim')
    for line, inset in ((low, 0.011), (high, -0.008)):
        path, ups = [], []
        last = 16 if Mold.light else 34
        for k in range(last + 1):
            t = lerp(-1.66, 1.66, k / last)
            y = line(t) + inset
            v = (y - low(t)) / (high(t) - low(t))
            path.append(M.plus(cloth(t, y), cloth_normal(t, y), depth(t, v) + 0.0004))
            ups.append(cloth_normal(t, y))
        ribbon(m, path, ups, 0.0062, 0.0016, 'lace', sink=0.003)
    rng = random.Random(3)
    for row, (y, count, reach) in enumerate(((1.51, 7, 1.3), (1.466, 6, 1.1), (1.418, 5, 0.72), (1.373, 2, 0.24))):
        for k in range(count):
            t = lerp(-reach, reach, k / (count - 1))
            if y < low(t) + 0.03: continue
            v = (y - low(t)) / (high(t) - low(t))
            spot = headspot(t, y, rng.uniform(-0.4, 0.4), cloth, cloth_normal, 0.013)
            plate(m, spot, oval(0.0115, 0.0115, 2, 6) if Mold.light else oval(0.0088, 0.0088, 2, 10), 0.0015, 'lace', depth(t, v) + 0.0008, rings=0)
            for q in range(0 if Mold.light else 4): plate(m, spot, oval(0.0033, 0.0033, 2, 6, 0.0165 * math.cos(q * pi / 2), 0.0165 * math.sin(q * pi / 2)), 0.0015, 'lace', depth(t, v) + 0.0008, rings=0)
    p, u = track([(1.64, 1.5), (2.2, 1.516), (pi, 1.528), (tau - 2.2, 1.516), (tau - 1.64, 1.5)], 19, 0.0045)
    ribbon(m, p, u, lambda t: 0.036 + 0.022 * abs(2 * t - 1) ** 3, 0.0062, 'mask', sink=0.006, edge='maskTrim')
    knot = onhead(pi, 1.528, 0.016)
    blob(m, knot, (0.024, 0.021, 0.0165), 'maskTrim', square=2.3, rings=6, sides=10)
    for s in (-1, 1):
        tail = [knot, M.plus(knot, (s * 0.026, -0.038, -0.013)), M.plus(knot, (s * 0.04, -0.078, -0.006)), M.plus(knot, (s * 0.044, -0.108, 0.002))]
        ribbon(m, spline(tail, 7), [norm((s * 0.25, 0.1, -1))] * 7, lambda t: 0.015 + 0.022 * math.sin(pi * min(1, t + 0.08)) ** 0.8, 0.005, 'mask', edge='maskTrim')
    return [m]


def swell(t, y): return 0.0115 * bell(abs(t), 1.55, 0.2) * bell(y, 1.562, 0.055)


def balaclava():
    m = Mold(crease=60)
    wide = 0.735

    def upper(a): return 1.609 + 0.0615 * max(0.0, 1 - (abs(a) / wide) ** 2.9) ** (1 / 2.6)
    def lower(a): return 1.609 - (0.0615 - 0.013 * bell(a, 0, 0.22)) * max(0.0, 1 - (abs(a) / wide) ** 2.9) ** (1 / 2.6)
    turned = lambda t: math.remainder(t, tau)
    m.weld = True

    def depth(a, y):
        nose = 0.0215 * bell(a, 0, 0.17) * bell(y, 1.545, 0.03) + 0.004 * bell(a, 0, 0.3) * bell(y, 1.482, 0.022)
        return 0.007 + swell(a, y) + nose

    crown = lambda t: upper(turned(t))
    chin = lambda t: lower(turned(t))
    near = lambda t: abs(turned(t)) < wide
    shell(m, crown, lambda t, v: depth(turned(t), lerp(crown(t), 1.85, rise(0, 1, v) if v > 0 else 0)), 'mask', columns=84, rows=11, rim='maskTrim', only=near)
    shell(m, lambda t: 1.372, lambda t, v: depth(turned(t), lerp(1.372, chin(t), v)), 'mask', top=chin, columns=84, rows=8, rim='maskTrim', only=near)
    hem, ups = [], []
    for k in range(44):
        a = tau * k / 44
        t = wide * M.power(math.cos(a), 2.9)
        y = upper(t) if math.sin(a) >= 0 else lower(t)
        bump = 0.0195 * bell(t, 0, 0.17) if math.sin(a) < 0 else 0
        hem.append(onhead(t, y, 0.0062 + bump))
        ups.append(K.skin_normal(t, y))
    ribbon(m, hem, ups, 0.0165, 0.0075, 'maskTrim', True, 0.006)
    path = [onhead(lerp(-pi, pi, k / 40), 1.38, 0.0075) for k in range(40)]
    tube(m, path, 0.0075, 'maskTrim', 6, True)
    return [m]


def domino():
    m = Mold(crease=36)
    wide = 0.92
    outline = []
    for k in range(52):
        a = tau * k / 52
        x, y = math.cos(a), math.sin(a)
        t = wide * M.power(x, 2.3)
        h = abs(t) / wide
        if y >= 0: outline.append((t, 1.6 + lerp(0.052, 0.0575, bell(h, 0.5, 0.3)) * M.power(y, 2.8) * (1 - 0.35 * h ** 3) - 0.008 * bell(t, 0, 0.12) + 0.012 * h ** 3))
        else: outline.append((t, 1.6 + 0.0655 * M.power(y, 2.8) * (1 - 0.45 * h ** 3) + 0.024 * bell(t, 0, 0.14) + 0.012 * h ** 3))
    holes = [[(side * 0.392 + 0.262 * M.power(math.cos(tau * k / 26), 2.4), 1.5865 + 0.0435 * M.power(math.sin(tau * k / 26), 2.4)) for k in range(26)] for side in (-1, 1)]
    flat = lambda ring: [Vector((t, (y - 1.6) * 4)) for t, y in ring]
    points = flat(outline)
    faces = [list(range(52))]
    for hole in holes:
        faces.append(list(range(len(points), len(points) + 26)))
        points += flat(hole)
    hit = lambda poly, x, y: sum((ay > y) != (by > y) and x < (bx - ax) * (y - ay) / (by - ay) + ax for (ax, ay), (bx, by) in zip(poly, poly[1:] + poly[:1])) % 2 == 1
    verts, _, triangles, *_ = delaunay_2d_cdt(points, [], faces, 0, 1e-6)
    lift = lambda t, y: 0.0082 + 0.012 * bell(t, 0, 0.13) * bell(y, 1.565, 0.03)
    index = [m.add(onhead(v.x, v.y / 4 + 1.6, lift(v.x, v.y / 4 + 1.6))) for v in verts]
    rings = [[tuple(p) for p in flat(r)] for r in (outline, holes[0], holes[1])]
    for t in triangles:
        x, y = sum(verts[i].x for i in t) / 3, sum(verts[i].y for i in t) / 3
        if hit(rings[0], x, y) and not hit(rings[1], x, y) and not hit(rings[2], x, y): m.face([index[i] for i in t], 'mask', K.skin_normal(x, 1.6))
    for ring, color, radius in ((outline, 'wine', 0.0046), (holes[0], 'maskTrim', 0.0036), (holes[1], 'maskTrim', 0.0036)):
        path = [onhead(t, y, lift(t, y) - 0.001) for t, y in ring]
        tube(m, path, radius, color, 6, True)
        back = [m.add(onhead(t, y, -0.003)) for t, y in ring]
        front = [m.add(onhead(t, y, lift(t, y))) for t, y in ring]
        mt, my = sum(p[0] for p in ring) / len(ring), sum(p[1] for p in ring) / len(ring)
        sign = 1 if ring is outline else -1
        for k in range(len(ring)):
            j = (k + 1) % len(ring)
            quad = [back[k], back[j], front[j], front[k]]
            m.face(quad, 'maskTrim', scaled(M.minus(m.middle(quad), onhead(mt, my, 0)), sign))
    p, u = track([(0.86, 1.607), (1.25, 1.636), (1.6, 1.645), (2.2, 1.626), (pi, 1.606), (tau - 2.2, 1.626), (tau - 1.6, 1.645), (tau - 1.25, 1.636), (tau - 0.86, 1.607)], 29, 0.004)
    ribbon(m, p, u, 0.022, 0.005, 'mask', sink=0.006)
    knot = onhead(pi, 1.606, 0.007)
    blob(m, knot, (0.018, 0.0155, 0.0125), 'maskTrim', rings=6, sides=10)
    for s in (-1, 1):
        tail = [knot, M.plus(knot, (s * 0.022, -0.03, -0.01)), M.plus(knot, (s * 0.03, -0.066, -0.002))]
        ribbon(m, spline(tail, 5), [norm((s * 0.2, 0.1, -1))] * 5, lambda t: 0.012 + 0.012 * t, 0.004, 'mask')
    return [m]


def welder():
    m = Mold(crease=34)
    edge = 1.36
    low = lambda t: 1.352 + 0.105 * rise(0.35, edge, abs(t)) ** 1.1
    def depth(t, v): return 0.068 - 0.03 * rise(0.75, edge, abs(t)) + 0.01 * math.sin(pi * v) + 0.012 * bell(t, 0, 0.35) * (1 - rise(0.0, 0.6, v))
    wall = lambda a, y: K.skin(a, max(1.45, min(1.67, y)))[:1] + (y,) + K.skin(a, max(1.45, min(1.67, y)))[2:]
    def way(a, y):
        n = K.skin_normal(a, 1.58)
        return norm((n[0], 0.0, n[2]))
    top = lambda t: 1.694 - 0.012 * rise(0.6, edge, abs(t))
    shell(m, low, depth, 'mask', top=top, columns=36, rows=10, span=(-edge, edge), rim='maskTrim', under=0.022, surface=wall, normal=way, lining='gearDarker')
    spot = headspot(0.0, 1.606, 0, wall, way, 0.075)
    base = 0.0755
    plate(m, spot, oval(0.112, 0.0495, 7, 28), 0.0125, 'maskTrim', base, rings=0, bevel=0.3)
    plate(m, spot, oval(0.09, 0.0325, 9, 28), 0.0095, 'lens', base + 0.0055, rings=1)
    for x, w in ((-0.034, 0.018), (-0.012, 0.006)): plate(m, spot, [(x - w / 2 - 0.008, -0.023), (x + w / 2 - 0.008, -0.023), (x + w / 2 + 0.008, 0.023), (x - w / 2 + 0.008, 0.023)], 0.0014, 'visorShine', base + 0.0145, rings=0)
    for x in (-0.101, 0.101):
        for y in (-0.039, 0.039):
            q, n = spot(x, y)
            revolve(m, M.plus(q, n, base + 0.0115), n, [(0.0052, -0.002), (0.0052, 0.002), (0.0032, 0.003)], 8, 'metalLight', cap='metalLight')
    for side in (-1, 1):
        for tone, tall, h in (('mirror', 1.0, 0.0026), ('mirrorLight', 0.6, 0.0046)):
            for k, (a, reach) in enumerate(((0.34, 0.07), (0.62, 0.098), (0.92, 0.076), (1.16, 0.05))):
                bottom = low(a) + 0.013
                flame = headspot(side * a, bottom, 0, wall, way, 0.06)
                v = (bottom + reach * 0.4 - low(a)) / (top(a) - low(a))
                r = reach * tall
                wide = 0.029 * tall
                shape = [(-wide, 0.0), (wide, 0.0), (wide * 0.92, r * 0.3), (wide * 0.35 + side * 0.008, r * 0.68), (side * 0.02 * tall, r), (-wide * 0.45 + side * 0.004, r * 0.62), (-wide * 0.95, r * 0.28)]
                plate(m, flame, shape, h, tone, depth(a, v) - 0.0005, rings=0, sink=0.007)
        revolve(m, onhead(side * 1.42, 1.622, 0.012), K.skin_normal(side * 1.42, 1.6), [(0.03, 0), (0.03, 0.022), (0.0255, 0.0265)], 14, 'gearDark', cap='gearDark')
        rbox(m, onhead(side * 1.42, 1.622, 0.041), headframe(side * 1.42, 1.622), (0.034, 0.0095, 0.009), 'metalLight')
    band, ups = track([(1.42, 1.622), (1.9, 1.63), (pi, 1.62), (tau - 1.9, 1.63), (tau - 1.42, 1.622)], 19, 0.0055)
    ribbon(m, band, ups, 0.03, 0.0065, 'gearDarker', sink=0.007)
    over = Mold('topo', 34)
    crest = lambda t: 1.812 - 0.108 * rise(0.35, edge, abs(t)) ** 1.2
    def lean(t, v): return depth(t, 1.0) - 0.0135 * v
    shell(over, top, lean, 'mask', top=crest, columns=36, rows=5, span=(-edge, edge), rim='maskTrim', under=0.022, surface=wall, normal=way, lining='gearDarker')
    return [m, over]
