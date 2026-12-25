from TRAJE_kit import *

torso_rows = [0.745, 0.8, 0.86, 0.925, 0.98, 1.04, 1.1, 1.16, 1.215, 1.282, 1.338, 1.362]
arm_rows = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 11.7]
leg_rows = [0.7, 0.62, 0.53, 0.47, 0.43, 0.39, 0.305, 0.205, 0.13]
front_view = np.eye(3)
back_view = ry(180)


def stack(t, rings, slot, sides=24, skin=None, ribs=None, closed=False):
    ids = []
    for i, (y, w, d, z, q, *more) in enumerate(rings):
        ring = []
        for k in range(sides):
            a = math.tau * k / sides
            grow = 0 if not ribs or k % 2 or not closed and i in (0, len(rings) - 1) else ribs
            p = np.array(((w + grow) * float(power(math.sin(a), q)), y + (more[0](k * 360 / sides) if more else 0), z + (d + grow) * float(power(math.cos(a), q))))
            ring.append(t.add(p, skin(p, i) if skin else torso_skin(p)))
        ids.append(ring)
    pairs = list(zip(range(len(ids)), range(1, len(ids)))) + ([(len(ids) - 1, 0)] if closed else [])
    start = len(t.faces)
    for i, j in pairs:
        for k in range(sides):
            m = (k + 1) % sides
            s = call(slot, i, k)
            t.faces.append((ids[i][k], ids[i][m], ids[j][m], s))
            t.faces.append((ids[i][k], ids[j][m], ids[j][k], s))
    probe = sum(np.cross(t.points[b] - t.points[a], t.points[c] - t.points[a]) @ ((t.points[a] + t.points[b]) / 2 * (1, 0, 1)) for a, b, c, _ in t.faces[start:start + 2 * sides])
    if probe < 0: t.faces[start:] = [(a, c, b, s) for a, b, c, s in t.faces[start:]]
    return ids


def collar(t, slot, height=0.028, grow=0.016, flare=0.01, base=1.345, ribs=None, inner=None, sides=24, dip=0.0):
    follow = (0.02, 0.08, 0.16, 0.24, 0.26, 0.2)
    rings = []
    for y, g in ((base, grow - 0.004), (base + 0.008, grow + 0.004), (base + height * 0.6, grow + flare * 0.5), (base + height, grow + flare), (base + height, grow + flare - 0.012), (base + 0.012, grow - 0.018)):
        w, d, q, z = section(min(max(y, 1.355), 1.366))
        rings.append((y, w + g, d + g, z, q, (lambda a: -dip * max(0, math.cos(math.radians(a))) ** 4)))
    return stack(t, rings, lambda i, k: (inner or slot) if i > 3 else call(slot, i, k), sides, lambda p, i: blend('Torso', 'Head', follow[i]), ribs)


def torus(t, y, w, d, z, tube, slot, sides=24, around=6, skin=None, lumps=None, q=2.2, tilt=None, squash=1.0):
    rings = []
    for i in range(around):
        a = math.tau * i / around
        rings.append((y + math.sin(a) * tube * squash, w + math.cos(a) * tube, d + math.cos(a) * tube, z, q) + ((tilt,) if tilt else ()))
    return stack(t, rings, slot, sides, skin or (lambda p, i: blend('Torso', 'Head', 0.14)), lumps, True)


def hoop(t, surf, v, lift, half, slot, sides=16, **more): return t.band(surf, v - half, v + half, lift, slot, sides, **more)


def cuff(t, side, slot, r0=10.9, r1=12.0, lift=0.016, sides=16, ribs=None, **more): return t.band(t.bare(t.arms[side]), r1, r0, lift, slot, sides, ribs=ribs, **more)


def button(t, surf, u, v, r, slot, height=0.007, n=8, dome=0.003): return t.stamp(surf, u, v, circle(n, r), height, slot, dome=dome, bevel=0.18, rigid=True)


def foot_skin(side, z=0.0, y=0.05): return blend('Foot' + tag(side), 'Toes' + tag(side), smooth(0.112, 0.162, z))


def boot(t, side, slot, sole, top=0.22, grow=0.0, sole_height=0.03, front=0.214, width=0.082, back=-0.094, cuff_slot=None, toe=0.0, shaft=0.012, sides=20):
    g = grow
    s = sole_height
    levels = [(0.0, back - g - 0.002, front + g + 0.002, width + g, 2.5), (s * 0.35, back - g - 0.007, front + g + 0.008, width + g + 0.006, 2.5), (s, back - g - 0.005, front + g + 0.006, width + g + 0.005, 2.5), (s + 0.002, back - g + 0.004, front + g - 0.004, width + g - 0.004, 2.5),
              (s + 0.028 + toe, back - g + 0.004, front + g - 0.008, width + g - 0.004, 2.45), (s + 0.05 + toe * 1.4, back - g + 0.006, front + g - 0.045, width + g - 0.012, 2.3, 0.05), (s + 0.066 + toe, back - g + 0.008, 0.125 + g, width + g - 0.014, 2.2, 0.03)]
    y = 0.128
    while y < top - 0.02:
        c, _, w, d, _ = leg_station(side, y)
        levels.append((y, c[2] - d - shaft - g, c[2] + d + shaft + g + max(0, 0.02 - (y - 0.128) * 0.4), w + shaft + g, 2.2))
        y += 0.07
    c, _, w, d, _ = leg_station(side, top)
    levels.append((top, c[2] - d - shaft - g - 0.002, c[2] + d + shaft + g + 0.002, w + shaft + g + 0.002, 2.2))
    levels.append((top + 0.001, c[2] - d + 0.004, c[2] + d - 0.004, w - 0.004, 2.2))
    return t.shoe(side, levels, lambda y, a: call(sole, a) if y < s + 0.0005 else (cuff_slot or call(slot, y, a)) if y > top - 0.0005 else call(slot, y, a), sides, call(sole, 0))


def skirt_field(top, bottom, y0, y1, q=2.4, power_=1.0, z=(0.0, 0.0), wave=0.0, waves=8, skin=drape):
    def point(u, y):
        s = min(1.15, max(-0.1, (y0 - y) / (y0 - y1)))
        k = max(0.0, s) ** power_
        w, d = mix(top[0], bottom[0], k), mix(top[1], bottom[1], k)
        r = 1 + wave * k * math.cos(math.radians(u * waves))
        a = math.radians(u)
        return np.array((w * r * float(power(math.sin(a), q)), y, mix(z[0], z[1], k) + d * r * float(power(math.cos(a), q))))
    return field(point, skin)


def hang(t, surf, y0, y1, slot, nu=36, nv=6, back=None, thick=0.008, lift=0.0, u0=0.0, u1=360.0, heights=None, edge=None):
    closed = u1 - u0 >= 359.9
    grid, skins = [], []
    for i in range(nu if closed else nu + 1):
        u = u0 + (u1 - u0) * i / nu
        ys = heights(u) if heights else [mix(y0, y1, j / nv) for j in range(nv + 1)]
        spots = [surf(u, y, call(lift, u, y)) for y in ys]
        grid.append([p for p, _, _ in spots])
        skins.append([w for _, _, w in spots])
    grid = grid if not closed else grid
    return t.sheet(grid[::-1], skins[::-1], (lambda a, b: call(slot, u0 + (u1 - u0) * (1 - a), b)) if callable(slot) else slot, thick, back, edge, closed)


def ring_on(surf, u, v, r, lift, n=10):
    p, normal, w = surf(u, v, lift)
    front, across = ring_frame(normal, (0, 1, 0))
    return [p + front * math.cos(math.tau * i / n) * r + across * math.sin(math.tau * i / n) * r for i in range(n)], normal, w


def frame_at(surf, u, v, lift=0.0):
    p, n, w = surf(u, v, lift)
    return p, look(n, (0, 1, 0) if abs(n[1]) < 0.9 else (0, 0, 1)), w


def plate(t, surf, left, right, v0, v1, slot, lift=0.012, nu=6, nv=3, puff=0.01, edge=None, sink=-0.004): return t.panel(surf, left, right, v0, v1, nu, nv, lift, slot, sink, puff)


def flower_on(t, surf, u, v, r, petal, center, spin=0.0, lift=0.004, wall=True):
    t.stamp(surf, u, v, flower(5, r, 0.42), lift, petal, spin, dome=-0.001, wall=wall)
    t.stamp(surf, u, v, circle(6, r * 0.3), lift + 0.004, center, spin, dome=0.002, sink=lift - 0.002, wall=wall)


def mantle(t, surf, us, inner, outer, marks, lift, slot, sink=-0.004):
    grid = [[surf(u, mix(inner(u), outer(u), m), call(lift, u, m)) for m in marks] for u in us]
    ids = [[t.add(p, w) for p, _, w in row] for row in grid]
    n = len(us)
    for i in range(n):
        j = (i + 1) % n
        for k in range(len(marks) - 1): t.quad(ids[i][k], ids[j][k], ids[j][k + 1], ids[i][k + 1], call(slot, us[i], (marks[k] + marks[k + 1]) / 2), grid[i][k][1] + grid[j][k + 1][1])
    for k, other in ((0, 1), (len(marks) - 1, len(marks) - 2)):
        low = [t.add(surf(u, mix(inner(u), outer(u), marks[k]), sink)[0], grid[i][k][2]) for i, u in enumerate(us)]
        for i in range(n):
            j = (i + 1) % n
            t.quad(ids[i][k], ids[j][k], low[j], low[i], call(slot, us[i], marks[k]), grid[i][k][0] - grid[i][other][0] + grid[i][k][1] * 0.002)
    return ids


def table(*pairs):
    xs, ys = [p[0] for p in pairs], [p[1] for p in pairs]
    return lambda u: float(np.interp(abs((u + 180) % 360 - 180), xs, ys))


def folds(count, y0, y1, top, bottom, nv, share=0.84, q=2.4, twist=0.0, skin=drape, depth=(0.0, 0.034)):
    grid = []
    for i in range(count):
        for part, high in ((0.0, 0), (share, 1)):
            u = 360 * (i + part) / count
            col = []
            for k in nv:
                y = mix(y0, y1, k)
                r = mix(depth[0], depth[1], k) * high
                a = math.radians(u + twist * k)
                col.append(np.array(((mix(top[0], bottom[0], k) + r) * float(power(math.sin(a), q)), y, mix(0.006, 0.0, k) + (mix(top[1], bottom[1], k) + r) * float(power(math.cos(a), q)))))
            grid.append(col)
    return grid[::-1]


def sock(t, side, slot, high=0.17):
    t.shoe(side, [(0.03, -0.07, 0.12, 0.06, 2.2), (0.075, -0.076, 0.105, 0.066, 2.2), (0.1, -0.078, 0.086, 0.069, 2.2), (0.13, -0.074, 0.075, 0.071, 2.2), (high, -0.08, 0.078, 0.0775, 2.2)], slot, 14)


def low_shoe(t, side, slot, sole, inside, s=0.02, sides=20):
    levels = [(0.0, -0.09, 0.214, 0.08, 2.5), (s * 0.4, -0.094, 0.219, 0.085, 2.5), (s, -0.093, 0.217, 0.084, 2.5), (s + 0.002, -0.086, 0.21, 0.0775, 2.5), (s + 0.026, -0.086, 0.203, 0.077, 2.4), (s + 0.044, -0.087, 0.17, 0.075, 2.3, 0.04), (s + 0.058, -0.088, 0.128, 0.0735, 2.2, 0.02), (s + 0.068, -0.0885, 0.108, 0.0735, 2.2), (s + 0.069, -0.078, 0.098, 0.066, 2.2)]
    return t.shoe(side, levels, lambda y, a: sole if y < s + 0.0005 else inside if y > s + 0.0675 else slot, sides, sole)


def cross_collar(t, first, second, half=0.018, lift=0.013, inner=None, low=1.06, end=20):
    for way, slot, high in ((-1, first, lift), (1, second, lift + 0.005)):
        fade = lambda k, h=high: h if k < 0.86 else -0.012
        if inner: t.strap(t.T, [(way * 180, 1.362), (way * 128, 1.362), (way * 84, 1.362), (way * 40, 1.36), (way * 15, 1.325), (way * 2, 1.24), (-way * 8, 1.17)], half * 0.8, lambda k, h=high: h - 0.003 if k < 0.92 else -0.012, inner, 16)
        t.strap(t.T, [(way * 180, 1.349), (way * 128, 1.35), (way * 86, 1.35), (way * 50, 1.347), (way * 24, 1.305), (way * 9, 1.22), (-way * 6, 1.125), (-way * end, low)], half, fade, slot, 20)


def tail(t, path, ups, widths, slot, w, thick=0.008, back=None, steps=7):
    path = np.array(path, float)
    marks, at = np.arange(len(path)), np.linspace(0, len(path) - 1, steps + 1)
    line = spline(marks, path, at)
    return t.ribbon(list(line), ups, [float(np.interp(k, marks, widths)) for k in at], slot, w, thick, back)


thin = ((0, -0.004), (0.18, 1.0), (0.82, 1.0), (1, -0.004))
tall_band = ((0, -0.004), (0.05, 0.96), (0.3, 1.04), (0.7, 1.04), (0.95, 0.96), (1, -0.004))
wedge = ((0, -0.004), (0.5, 1.0), (1, -0.004))


def buckle(t, surf, u, v, w, h, slot, lift, inner=None, spin=0.0):
    t.stamp(surf, u, v, box(w, h, 6, 12), lift, slot, spin, bevel=0.12, sink=lift - 0.014)
    t.stamp(surf, u, v, box(w * 0.58, h * 0.5, 6, 8), lift + 0.002, inner or 'black', spin, sink=lift - 0.002)
