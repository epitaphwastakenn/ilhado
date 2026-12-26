from TRAJE_pecas import *

slot_names.update({'shirt': 16, 'shirtTrim': 17, 'shirtDark': 18, 'pants': 19, 'pantsTrim': 20, 'pantsDark': 21, 'jacket': 55, 'jacketTrim': 56, 'jacketDark': 57})
main, trim, dark = 'jacket', 'jacketTrim', 'jacketDark'
full_arm = [0, 1, 2.4, 4.6, 6.7, 7.5, 8.3, 9.8, 12.25]
near = lambda u: abs((u + 180) % 360 - 180)


def lerps(xs, ys): return lambda v: float(np.interp(v, xs, ys))


def tinted(color):
    c, light = np.array(color, float), float(np.dot(color, (0.299, 0.587, 0.114))) / 255
    pale, deep = light > 0.78, light < 0.24
    slot_colors[55] = tuple(c)
    slot_colors[56] = tuple(mix(c, np.array((158, 171, 199.0)), 0.32) if pale else c + (255 - c) * (0.2 if deep else 0.26))
    slot_colors[57] = tuple(mix(c * 0.72, np.array((128, 138, 168.0)), 0.3) if pale else c * (0.52 if deep else 0.66))


class Corte(Traje):
    def __init__(t, lift, gap=None, flare=(0.1, 0.12), skin=torso_skin, thick=0.006, inside=None, crease=48.0):
        super().__init__()
        t.crease, t.gap, t.flare, t.skin, t.thick = crease, gap, flare, skin, thick
        t.lift_t = lambda u, y: call(lift, u, y)
        t.inside = inside or (lambda u, y: t.lift_t(u, y) - thick)
        t.arms = {side: t.sleeve_field(side) for side in (-1, 1)}

    def trunk(t, u, y):
        if y >= 0.86: return seat(torso_point(u, min(y, 1.392)))
        k, (w, d, q, o) = 0.86 - y, section(0.86)
        a = math.radians(u)
        return seat(np.array(((w + k * t.flare[0]) * power(math.sin(a), q), y, o + (d + k * t.flare[1]) * power(math.cos(a), q))))

    def trunk_normal(t, u, y):
        across, up = t.trunk(u + 0.4, y) - t.trunk(u - 0.4, y), t.trunk(u, y + 0.004) - t.trunk(u, y - 0.004)
        n, out = unit(np.cross(unit(up), unit(across))), t.trunk(u, y) * (1, 0, 1)
        return -n if n @ out < 0 else n

    def T(t, u, y, extra=0.0):
        p = t.trunk(u, y)
        n = t.trunk_normal(u, min(y, 1.362))
        return p + n * (t.lift_t(u % 360, y) + extra), n, t.skin(p)

    def station(t, side, r):
        c, axis, w, d, skin = arm_station(side, r)
        if r > 12: c, skin = c + axis * (r - 12) * 0.056, blend(skin, 'Hand' + tag(side), (r - 12) * 0.25)
        return c, axis, w, d, skin

    def sleeve_field(t, side):
        def at(u, r, extra=0.0):
            c, axis, w, d, skin = t.station(side, r)
            front, across = ring_frame(axis)
            a = -side * u
            n = unit(front * math.cos(math.radians(a)) / d + across * math.sin(math.radians(a)) / w)
            return c + ring_offset(front, across, w, d, a) + n * (t.lift_a(u % 360, r) + extra), n, skin
        return at

    def bare(t, surf):
        at = super().bare(surf)
        at.base = surf
        return at

    def shift(t, surf, u, v):
        base = getattr(surf, 'base', surf)
        if any(base is arm for arm in t.arms.values()): return super().shift(surf, u, v)
        origin, n, _ = surf(u, v)

        def go(move, extra=0.0):
            a, y = u, v
            for _ in range(6):
                p, m, _ = surf(a, y)
                gone = p - origin
                error = move - (gone - n * (gone @ n))
                if error @ error < 1e-9: break
                want = p + error
                foot = want - m * float((p - t.trunk(a, y)) @ m)
                y = float(foot[1])
                w, d, q, o = section(max(y, 0.86))
                low = max(0.0, 0.86 - y)
                w, d = w + low * t.flare[0], d + low * t.flare[1]
                x, z = foot[0] / w, (foot[2] - o) / d
                a = math.degrees(math.atan2(math.copysign(abs(x) ** (q / 2), x), math.copysign(abs(z) ** (q / 2), z)))
            return surf(a, y, extra)
        return go

    def spot(t, p):
        a, y = math.degrees(math.atan2(p[0], p[2])), min(1.36, float(p[1]))
        for _ in range(5):
            q, m, _ = t.T(a, y)
            foot = p - m * float((p - t.trunk(a, y)) @ m)
            y = min(1.375, float(foot[1]))
            w, d, q_, o = section(max(y, 0.86))
            low = max(0.0, 0.86 - y)
            x, z = foot[0] / (w + low * t.flare[0]), (foot[2] - o) / (d + low * t.flare[1])
            a = math.degrees(math.atan2(math.copysign(abs(x) ** (q_ / 2), x), math.copysign(abs(z) ** (q_ / 2), z)))
        return a, y

    def relax(t, grid, rows, heights, first=1, last=None, times=3):
        last = last or len(grid) - 1
        for _ in range(times):
            grid[first:last, rows] = grid[first:last, rows] * 0.5 + (grid[first - 1:last - 1, rows] + grid[first + 1:last + 1, rows]) * 0.25
            for i in range(first, last):
                for j, h in zip(rows, heights):
                    q, m, _ = t.T(*t.spot(grid[i, j]))
                    up = float((grid[i, j] - q) @ m)
                    if up < h: grid[i, j] += m * (h - up)
        return grid

    def ux(t, x, y):
        w, _, q, _ = section(max(y, 0.86))
        w += max(0, 0.86 - y) * t.flare[0]
        return math.copysign(math.degrees(math.asin(min(1, abs(x) / w) ** (q / 2))), x)

    def edge(t, y): return t.ux(t.gap(y), y) if t.gap else 0.0

    def shell(t, rows, slot=main, lining='outfitInkSoft', arm=full_arm, arm_lift=0.018, arm_slot=None, front=3, rise=None, line_to=0.98, hem_slot=None, edge_slot=None, wide=44, cuff_slot=None, arm_inside=0.009):
        t.lift_a = lambda a, r: call(arm_lift, a, r)
        t.rows = rows = sorted(set(rows) | {1.215, 1.282, 1.338, 1.36})
        rise = rise or (lambda u, y: 0.0)
        cols = 2 * front + 19
        start = len(t.faces)
        grid, turns, spots, info = [], [], {}, {}
        for y in rows:
            e = t.edge(y)
            half = [e + (45 - e) * i / front for i in range(front)] + [45.0 + 15 * i for i in range(10)]
            us = half + [360 - u for u in half[-2::-1]]
            turns.append(us)
            row = []
            for j, u in enumerate(us):
                if t.gap is None and j == cols - 1:
                    row.append(row[0])
                    continue
                v = y + rise(u, y)
                p = t.trunk(u, v)
                k = t.add(p, t.skin(p))
                spots[k] = (u, v, t.trunk_normal(u, min(v, 1.362)))
                row.append(k)
            grid.append(row)
        pit, top = rows.index(1.215), rows.index(1.338)
        hole = lambda i, j: pit <= i < top and (front <= j < front + 6 or front + 12 <= j < front + 18)
        base = lambda i, j: call(slot, (turns[i][j] + turns[i][j + 1]) / 2, (rows[i] + rows[i + 1]) / 2, i, j)
        for i in range(len(rows) - 1):
            for j in range(cols - 1):
                if hole(i, j): continue
                a, b, c, d = grid[i][j], grid[i][j + 1], grid[i + 1][j + 1], grid[i + 1][j]
                t.quad(a, b, c, d, base(i, j), spots[a][2] + spots[c][2])
        loops, arms, ends = set(), {}, {}
        for side in (-1, 1):
            s = front if side > 0 else front + 12
            loop = [None] * 16
            for i in range(7): loop[i], loop[8 + i] = grid[pit][s + i], grid[top][s + 6 - i]
            loop[7], loop[15] = grid[pit + 1][s + 6], grid[pit + 1][s]
            c = np.mean([t.points[k] for k in loop], 0)
            for k, index in enumerate(loop):
                p, a = t.points[index], math.radians(337.5 - 22.5 * k)
                t.points[index] = mix(p, np.array((p[0], c[1] + math.sin(a) * 0.0675, c[2] + side * math.cos(a) * 0.1)), 0.3)
                t.skins[index] = shared('Torso', 'Shoulder' + tag(side), 'Arm' + tag(side), 0.12)
            loops |= set(loop)
            previous, before = loop, -0.5
            for r in arm:
                c, axis, w, d, skin = t.station(side, r)
                front_, across = ring_frame(axis)
                ring = []
                for k in range(16):
                    angle = math.degrees(math.atan2(-side * math.sin(math.radians(k * 22.5)), math.cos(math.radians(k * 22.5)))) % 360
                    spot = c + ring_offset(front_, across, w, d, k * 22.5)
                    n = t.arms[side](angle, r)[1]
                    index = t.add(spot, skin)
                    info[index] = (side, angle, r, n)
                    ring.append(index)
                ring = t.align(previous, ring)
                named = {k: ('a', side) + v[1:3] for k, v in info.items() if k in ring}
                t.bridge(previous, ring, lambda i, ring=ring, r=r, before=before, named=named: call(arm_slot or slot, t.middle(named, ring, i), (r + before) / 2, side, 0))
                previous, before = ring, r
            arms[side] = (previous, before)
        normals = {k: np.zeros(3) for k in loops}
        for a, b, c, _ in t.faces[start:]:
            n = np.cross(t.points[b] - t.points[a], t.points[c] - t.points[a])
            for k in (a, b, c):
                if k in normals: normals[k] = normals[k] + n
        rest = {k: t.points[k].copy() for k in spots}
        for k, (u, v, n) in spots.items(): t.points[k] = t.points[k] + (unit(normals[k]) if k in loops else n) * t.lift_t(u, v)
        for k, (side, a, r, n) in info.items(): t.points[k] = t.points[k] + n * t.lift_a(a, r)
        inner = {}

        def deep(k):
            if k not in inner:
                u, v, n = spots[k]
                inner[k] = t.add(rest[k] + (unit(normals[k]) if k in loops else n) * t.inside(u, v), t.skins[k])
            return inner[k]

        for i in range(len(rows) - 1):
            for j in range(cols - 1):
                if hole(i, j): continue
                u = near(spots[grid[i][j]][0])
                if not (rows[i + 1] <= line_to or t.gap and u < wide): continue
                a, b, c, d = [deep(k) for k in (grid[i][j], grid[i][j + 1], grid[i + 1][j + 1], grid[i + 1][j])]
                t.quad(a, b, c, d, call(lining, u, rows[i]), -spots[grid[i][j]][2] - spots[grid[i + 1][j + 1]][2])
        for j in range(cols - 1): t.quad(grid[0][j], grid[0][j + 1], deep(grid[0][j + 1]), deep(grid[0][j]), hem_slot or base(0, j), (0, -1, 0))
        if t.gap:
            for j, other in ((0, 1), (cols - 1, cols - 2)):
                for i in range(len(rows) - 1): t.quad(grid[i][j], grid[i + 1][j], deep(grid[i + 1][j]), deep(grid[i][j]), edge_slot or base(i, min(j, cols - 2)), t.points[grid[i][j]] - t.points[grid[i][other]])
        for j in range(cols - 1):
            a, b = grid[-1][j], grid[-1][j + 1]
            t.quad(a, b, *[t.add(rest[k] - spots[k][2] * 0.002 + (0, 0.002, 0), t.skins[k]) for k in (b, a)], base(len(rows) - 2, j), (0, 1, 0))
        for side in (-1, 1):
            ring, r = arms[side]
            c, axis = t.station(side, r)[:2]
            tone_ = cuff_slot or call(arm_slot or slot, 90, r, side, 0)
            low = [t.add(t.arms[side](info[k][1], r)[0] + info[k][3] * (arm_inside - t.lift_a(info[k][1], r)), t.skins[k]) for k in ring]
            high = [t.add(t.arms[side](info[k][1], max(0, r - 1.5))[0] + info[k][3] * (arm_inside - 0.002 - t.lift_a(info[k][1], max(0, r - 1.5))), t.station(side, max(0, r - 1.5))[4]) for k in ring]
            for i in range(16):
                m = (i + 1) % 16
                t.quad(ring[i], ring[m], low[m], low[i], tone_, axis)
                t.quad(low[i], low[m], high[m], high[i], call(lining, 90, 1.0), c - t.points[low[i]])
        t.arm_ids = set(info)
        return t

    def flap(t, way, rows, nu, lift, slot, sink=-0.006, surf=None, side_slot=None):
        surf = surf or t.T
        grid = []
        for j, (y, x0, x1) in enumerate(rows):
            row = []
            for i in range(nu + 1):
                s = i / nu
                u = way * t.ux(mix(x0, x1, s), y)
                p, n, w = surf(u, y, call(lift, s, y))
                row.append((t.add(p, w), n, u, y, w))
            grid.append(row)
        nv = len(rows) - 1
        for j in range(nv):
            for i in range(nu): t.quad(grid[j][i][0], grid[j][i + 1][0], grid[j + 1][i + 1][0], grid[j + 1][i][0], call(slot, (i + 0.5) / nu, (rows[j][0] + rows[j + 1][0]) / 2), grid[j][i][1] + grid[j + 1][i + 1][1])
        rim = [grid[0][i] for i in range(nu)] + [grid[j][nu] for j in range(nv)] + [grid[nv][nu - i] for i in range(nu)] + [grid[nv - j][0] for j in range(nv)]
        t.skirt_down(surf, rim, sink, side_slot or call(slot, 0.5, rows[nv // 2][0]))
        return grid

    def ring_sheet(t, columns, slot, skin, ends=True, closed=False, end_slot=None):
        ids = [[t.add(p, skin(p, k)) for k, p in enumerate(col)] for col in columns]
        n, m = len(ids), len(ids[0])
        start = len(t.faces)
        for i in range(n if closed else n - 1):
            j = (i + 1) % n
            for k in range(m):
                l = (k + 1) % m
                q = [ids[i][k], ids[i][l], ids[j][l], ids[j][k]]
                s = call(slot, i, k)
                if s is None: continue
                p = t.points
                if np.sum((p[q[0]] - p[q[2]]) ** 2) <= np.sum((p[q[1]] - p[q[3]]) ** 2): t.faces += [(q[0], q[1], q[2], s), (q[0], q[2], q[3], s)]
                else: t.faces += [(q[0], q[1], q[3], s), (q[1], q[2], q[3], s)]
        if ends and not closed:
            for i, order in ((0, 1), (n - 1, -1)):
                c = t.add(np.mean([t.points[k] for k in ids[i]], 0), t.skins[ids[i][0]])
                s = end_slot or call(slot, 0 if i == 0 else n - 2, 0) or main
                for k in range(m): t.faces.append((ids[i][k], c, ids[i][(k + 1) % m], s) if order > 0 else (ids[i][k], ids[i][(k + 1) % m], c, s))
        mid = [np.mean(col, 0) for col in columns]
        probe = 0.0
        for a, b, c, _ in t.faces[start:]:
            center = (t.points[a] + t.points[b] + t.points[c]) / 3
            near_mid = min(mid, key=lambda q: float(np.sum((q - center) ** 2)))
            probe += np.cross(t.points[b] - t.points[a], t.points[c] - t.points[a]) @ (center - near_mid)
        if probe < 0: t.faces[start:] = [(a, c, b, s) for a, b, c, s in t.faces[start:]]
        return ids


neck_skin = lambda amount: lambda p, k: blend(torso_skin((p[0], min(p[1], 1.35), p[2])), 'Head', amount * float(smooth(1.33, 1.385, p[1])))


def ring_at(u, w, d, y, z=-0.008, q=2.3):
    a = math.radians(u)
    return np.array((w * float(power(math.sin(a), q)), y, z + d * float(power(math.cos(a), q))))


def around_neck(u0, n):
    half = [u0 + (180 - u0) * (i / n) ** 0.9 for i in range(n + 1)]
    return half + [360 - u for u in half[-2::-1]]


def fold_collar(t, u0, low, crest=1.392, slot=main, under=None, n=9, lift=0.008, stand=0.0, lump=0.0, dip=0.018, thick=0.007, roll=0.012):
    cols = []
    marks = [c[0] for c in low]
    for i, u in enumerate(around_neck(u0, n)):
        s, way = near(u), 1 if u <= 180 else -1
        k = (s - u0) / (180 - u0)
        out, y = way * float(np.interp(k, marks, [c[1] for c in low])), float(np.interp(k, marks, [c[2] for c in low]))
        high = crest - dip * max(0, math.cos(math.radians(s))) ** 2
        middle = way * mix(s, abs(out), 0.5)
        cols.append([ring_at(u, 0.163 + stand, 0.117 + stand, 1.35), ring_at(u, 0.17 + stand, 0.124 + stand, high - 0.002), ring_at(u, 0.184 + stand, 0.139 + stand, high), t.T(middle, min(1.352, mix(high, y, 0.42)), lift + roll)[0], t.T(out, y + 0.012, lift + 0.004)[0], t.T(out, y, lift)[0], t.T(out, y + 0.002, min(lift - thick, -0.001))[0], t.T(middle, 1.342, 0.0)[0]])
    grid = np.array(cols)
    t.relax(grid, [3, 4, 5], (lift + roll, lift + 0.005, lift + 0.001))
    for i in range(1, len(grid) - 1): grid[i, 6] = grid[i, 5] - t.T(*t.spot(grid[i, 5]))[1] * thick + (0, 0.002, 0)
    if lump:
        for i in range(1, len(grid) - 1):
            for j in range(2, 6): grid[i, j] += unit(grid[i, j] - np.mean(grid[i], 0)) * lump * (1 if (i + j) % 2 else -0.6)
    return t.ring_sheet([list(col) for col in grid], lambda i, k: None if k == 7 else (under or slot) if k == 0 or k == 6 else slot, neck_skin(0.1), end_slot=slot)


def tube_collar(t, u0, rings, slot, n=11, sides=8, lump=0.0, skin=0.1):
    for r, (w, d, y, tube_, drop) in enumerate(rings):
        cols = []
        for i, u in enumerate(around_neck(u0, n)):
            c, out = ring_at(u, w, d, y - drop * max(0, math.cos(math.radians(u))) ** 2), unit(ring_at(u, w, d, 0) - ring_at(u, w * 0.9, d * 0.9, 0))
            g = tube_ * (0.72 if i in (0, 2 * n) else 1) + lump * (1 if i % 2 else -1)
            cols.append([c + out * math.cos(math.tau * k / sides) * g + (0, math.sin(math.tau * k / sides) * g, 0) for k in range(sides)])
        t.ring_sheet(cols, call(slot, r) if callable(slot) else slot, neck_skin(skin))


def hood_down(t, u0, slot=main, inner=dark, low=1.19, thick=0.04, n=10, front=1.33):
    fall = lerps([u0, 90, 125, 155, 180], [front, 1.343, 1.285, mix(1.27, low, 0.7), low])
    deep = lerps([u0, 90, 130, 180], [0.012, 0.018, thick * 0.85, thick])
    cols = []
    for u in around_neck(u0, n):
        s = near(u)
        y, g = fall(s), deep(s)
        top = 1.394 - 0.018 * max(0, math.cos(math.radians(s))) ** 2
        at = lambda m, h: t.T(u, min(1.352, mix(1.39, y, m)), h)[0]
        cols.append([ring_at(u, 0.166, 0.12, 1.352), ring_at(u, 0.174, 0.128, top), ring_at(u, 0.186 + g * 0.6, 0.142 + g * 0.6, top + 0.002), at(0.36, g), at(0.7, g * 1.08), at(0.93, g * 0.7), at(1.0, 0.0), t.T(u, 1.342, -0.002)[0]])
    return t.ring_sheet(cols, lambda i, k: None if k == 7 else inner if k < 2 else slot, neck_skin(0.08))


def shawl(t, width, slot, y0, n=11, lift=0.012, ribs=0.0, back=1.3, around=6, under=None):
    cols = []
    ys = list(np.linspace(y0, 1.325, n))
    right = []
    for y in ys:
        a, b = t.gap(y) - 0.005, t.gap(y) + call(width, y)
        spot = lambda x, h, y=y: t.T(t.ux(x, y), y, h)[0]
        right.append([spot(a + 0.002, -0.006), spot(a, lift * 0.6), spot(mix(a, b, 0.3), lift * 1.25), spot(mix(a, b, 0.75), lift * 1.1), spot(b, lift * 0.5), spot(b, -0.003)])
    u0 = t.edge(1.33) + 6
    for i in range(1, around + 1):
        u = u0 + (180 - u0) * (i / around) ** 0.9
        low = lerps([u0, 90, 180], [1.31, 1.342, back])(u)
        high = 1.392 - 0.016 * max(0, math.cos(math.radians(u))) ** 2
        right.append([ring_at(u, 0.164, 0.118, 1.35), ring_at(u, 0.172, 0.126, high), ring_at(u, 0.19, 0.146, high), t.T(u, min(1.352, mix(high, low, 0.45)), lift + 0.01)[0], t.T(u, low, lift * 0.6)[0], t.T(u, low, -0.003)[0]])
    left = [[p * (-1, 1, 1) for p in col] for col in right[-2::-1]]
    cols = right + left
    if ribs:
        for i, col in enumerate(cols):
            c = np.mean(col, 0)
            if i % 2: cols[i] = [col[0]] + [p + unit(p - c) * ribs for p in col[1:5]] + [col[5]]
    grid = np.array(cols)
    t.relax(grid, [3, 4], (lift + 0.014, lift * 0.6 + 0.002), n, len(grid) - n)
    for i in range(n, len(grid) - n): grid[i, 5] = grid[i, 4] - t.T(*t.spot(grid[i, 4]))[1] * (lift * 0.6 + 0.002)
    cols = [list(col) for col in grid]
    return t.ring_sheet(cols, lambda i, k: None if k == 5 else slot, lambda p, k: blend(t.skin(p), 'Head', 0.1 * float(smooth(1.34, 1.385, p[1]))))


def stand_collar(t, u0, height, grow, slot, n=10, base=1.342, flare=0.012, thick=0.012, ribs=0.0, under=None, dip=0.0, skin=0.12, puff=0.0):
    cols = []
    for i, u in enumerate(around_neck(u0, n)):
        high = base + height - dip * max(0, math.cos(math.radians(u))) ** 2
        r = grow + (ribs if i % 2 else 0)
        at = lambda y, g: ring_at(u, 0.176 + g, 0.128 + g, y)
        cols.append([at(base, r - thick), at(high - 0.004, r + flare - thick), at(high, r + flare - thick * 0.5), at(high - 0.003, r + flare), at(mix(base, high, 0.55), r + flare * 0.6 + puff), at(base, r + 0.006)])
    return t.ring_sheet(cols, lambda i, k: None if k == 5 else (under or slot) if k == 0 else call(slot, i, k), neck_skin(skin))


def hem_band(t, y0, y1, lift, slot, u0=None, n=44, ribs=0.0025, lining=None, inner=0.012, rows=()):
    u0 = t.edge((y0 + y1) / 2) if u0 is None else u0
    field_ = t.bare(t.T)
    cols = []
    closed = t.gap is None
    for i in range(n if closed else n + 1):
        x = i / n
        u = 360 * x if closed else u0 + (360 - 2 * u0) * x
        g = lift + (ribs if i % 2 else -ribs)
        cols.append([field_(u, y1, lift - 0.012)[0], field_(u, y1 - 0.004, g)[0]] + [field_(u, mix(y1 - 0.004, y0 + 0.005, f), g)[0] for f in rows] + [field_(u, y0 + 0.005, g)[0], field_(u, y0, g - 0.006)[0], field_(u, y0 + 0.002, inner)[0], field_(u, y1, inner)[0]])
    last = 5 + len(rows)
    return t.ring_sheet(cols, lambda i, k: None if k == last else (lining or call(slot, i, 0)) if k == last - 1 else call(slot, i, k), lambda p, k: t.skin(p), True, closed)


def cuff_band(t, side, r0, r1, lift, slot, n=20, ribs=0.002, inner=0.009, lining=None, rows=()):
    surf = t.bare(t.arms[side])
    cols = []
    rs = [r0, r0 + 0.1] + [mix(r0 + 0.1, r1 - 0.1, f) for f in rows] + [r1 - 0.1, r1, r1 - 0.05, r1 - 1.0]
    last = len(rs) - 1
    for i in range(n):
        u = 360 * i / n
        g = lift + (ribs if i % 2 else -ribs)
        cols.append([surf(u, r, lift - 0.01 if k == 0 else inner - 0.002 if k == last else inner if k == last - 1 else g - 0.004 if k == last - 2 else g)[0] for k, r in enumerate(rs)])
    return t.ring_sheet(cols, lambda i, k: None if k == last else (lining or call(slot, i, 0)) if k == last - 1 else call(slot, i, k), lambda p, k: t.station(side, rs[k])[4], False, True)


def ears(points):
    area = sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(points, points[1:] + points[:1]))
    ids = list(range(len(points)))
    if area < 0: ids.reverse()
    out = []
    cross = lambda a, b, c: (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0])
    guard = 0
    while len(ids) > 3 and guard < 500:
        guard += 1
        best = None
        for i in range(len(ids)):
            a, b, c = ids[i - 1], ids[i], ids[(i + 1) % len(ids)]
            pa, pb, pc = points[a], points[b], points[c]
            size = cross(pa, pb, pc)
            if size <= 1e-12: continue
            if any(cross(pa, pb, points[k]) >= 0 and cross(pb, pc, points[k]) >= 0 and cross(pc, pa, points[k]) >= 0 for k in ids if k not in (a, b, c)): continue
            longest = max(math.dist(pa, pb), math.dist(pb, pc), math.dist(pc, pa))
            score = size / longest ** 2
            if best is None or score > best[0]: best = (score, i, (a, b, c))
        if best is None: break
        out.append(best[2])
        ids.pop(best[1])
    out.append(tuple(ids[:3]))
    return out


def emblem(t, surf, u, v, shapes, scale=1.0, spin=0.0, limit=0.06, base=0.0, flip=1):
    p, n, w = surf(u, v)
    go = t.shift(surf, u, v)
    up = unit(np.array((0, 1.0, 0)) - n * n[1])
    across = np.cross(up, n)
    c, s = math.cos(math.radians(spin)), math.sin(math.radians(spin))

    def put(q, h):
        x, y = q[0] * scale * flip, q[1] * scale
        x, y = x * c + y * s, y * c - x * s
        spot, _, k = go(across * x + up * y, h + base)
        return t.add(spot, k)

    for points, slot, height, *more in shapes:
        points = [tuple(map(float, q)) for q in points]
        low = more[0] if more else -0.003
        tris = [[points[k] for k in tri] for tri in ears(points)]
        for _ in range(3):
            split = []
            for a, b, d in tris:
                far = [math.dist(a, b) * scale > limit, math.dist(b, d) * scale > limit, math.dist(d, a) * scale > limit]
                if not any(far):
                    split.append([a, b, d])
                    continue
                mid = lambda q, r: ((q[0] + r[0]) / 2, (q[1] + r[1]) / 2)
                if all(far): split += [[a, mid(a, b), mid(d, a)], [mid(a, b), b, mid(b, d)], [mid(d, a), mid(b, d), d], [mid(a, b), mid(b, d), mid(d, a)]]
                else:
                    while not (far[0] and not far[2]): a, b, d, far = b, d, a, far[1:] + far[:1]
                    if far[1]: split += [[a, mid(a, b), d], [mid(a, b), b, mid(b, d)], [mid(a, b), mid(b, d), d]]
                    else: split += [[a, mid(a, b), d], [mid(a, b), b, d]]
            tris = split
        cache = {}

        def top(q):
            key = (round(q[0], 5), round(q[1], 5))
            if key not in cache: cache[key] = put(q, height)
            return cache[key]

        for tri in tris: t.tri(*[top(q) for q in tri], slot, n)
        if low is None: continue
        rim = []
        for a, b in zip(points, points[1:] + points[:1]):
            parts = 1
            while math.dist(a, b) * scale / parts > limit: parts *= 2
            rim += [(a[0] + (b[0] - a[0]) * k / parts, a[1] + (b[1] - a[1]) * k / parts) for k in range(parts)]
        area = sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(points, points[1:] + points[:1])) * flip
        feet = [put(q, low) for q in rim]
        for i in range(len(rim)):
            j = (i + 1) % len(rim)
            a, b = t.points[top(rim[i])], t.points[top(rim[j])]
            t.quad(top(rim[i]), top(rim[j]), feet[j], feet[i], slot, np.cross(b - a, n) * (1 if area > 0 else -1))


def seam(t, surf, path, slot=dark, half=0.0026, lift=0.0032, steps=8): t.strap(surf, path, half, max(lift, 0.0032), slot, steps, sink=-0.003, round_=0.7)


def front_line(t, way, y0, y1, inset, n=6): return [(way * t.ux(t.gap(y) + call(inset, y), y), y) for y in np.linspace(y0, y1, n)]


def pocket(t, surf, u, v, w, h, slot=main, flap=None, button=None, height=0.007, spin=0.0, point=0.0, flap_h=0.4, lip=None):
    t.stamp(surf, u, v, box(w, h, 7, 12), height, slot, spin, bevel=0.06)
    if lip: t.stamp(surf, u, v + h * 0.86, box(w * 1.02, h * 0.16, 7, 8), height + 0.002, lip, spin, bevel=0.05)
    if flap:
        f = h * flap_h
        shape = [(-w * 1.07, h * 0.1), (w * 1.07, h * 0.1), (w * 1.07, -f), (point * w, -f - point * h * 0.5), (-point * w, -f - point * h * 0.5), (-w * 1.07, -f)] if 0 < point < 1 else [(-w * 1.07, h * 0.1), (w * 1.07, h * 0.1), (w * 1.07, -f * 0.75), (0, -f - h * 0.22), (-w * 1.07, -f * 0.75)] if point else [(-w * 1.07, h * 0.1), (w * 1.07, h * 0.1), (w * 1.07, -f), (-w * 1.07, -f)]
        emblem(t, surf, u, v + h * 0.95, [(shape, flap, height + 0.006)], spin=spin, limit=0.06)
        if button: t.stamp(surf, u, v + h * 0.95 - f * (0.95 if point else 0.55), circle(8, 0.0072), height + 0.01, button, dome=0.002, bevel=0.15, sink=height, rigid=True)


def zipper(t, way, y0, y1, slot=('metalLight', 'metalDark'), inset=0.004, steps=14, half=0.0042, lift=0.0045): t.strap(t.T, front_line(t, way, y0, y1, inset), half, lift, lambda i, k: slot[int(i * steps) % 2] if k == 1 else slot[1], steps, sink=-0.004)


def puller(t, surf, u, v, slot='metalLight', long=0.03, lift=0.008):
    p, m, w = frame_at(surf, u, v, lift)
    t.tube([p, p + m @ np.array((0, -long * 0.5, 0.002)), p + m @ np.array((0, -long, 0.0))], [0.003, 0.0042, 0.0055], slot, w, 4, m[:, 2], 0.6)


def fur_ring(t, path, radius, slots, skins, sides=7, lump=0.2, dice=None):
    n, rings, start = len(path), [], len(t.faces)
    for i, p in enumerate(path):
        axis = unit(path[min(n - 1, i + 1)] - path[max(0, i - 1)])
        front, across = ring_frame(axis, (0, 1, 0))
        r = radius * (0.75 if i in (0, n - 1) else 1)
        turns = [math.tau * (k + 0.5 * (i % 2) + dice.uniform(-0.12, 0.12)) / sides for k in range(sides)]
        rings.append([t.add(p + (front * math.cos(a) + across * math.sin(a)) * r * dice.uniform(1 - lump, 1 + lump) + axis * dice.uniform(-0.15, 0.15) * radius, skins[i]) for a in turns])
    for i, (a, b) in enumerate(zip(rings, rings[1:])):
        for k in range(sides):
            m = (k + 1) % sides
            tone_ = dice.choice(slots)
            if i % 2: t.faces += [(a[k], a[m], b[m], tone_), (a[k], b[m], b[k], tone_)]
            else: t.faces += [(a[k], a[m], b[k], tone_), (a[m], b[m], b[k], tone_)]
    for ring, p, way in ((rings[0], path[0] * 2 - path[1], 1), (rings[-1], path[-1] * 2 - path[-2], -1)):
        c = t.add(mix(np.mean([t.points[k] for k in ring], 0), p, 0.5), t.skins[ring[0]])
        for k in range(sides): t.faces.append((ring[k], c, ring[(k + 1) % sides], slots[0]) if way > 0 else (ring[k], ring[(k + 1) % sides], c, slots[0]))
    t.outward(start)


def fray(t, spots, long, slots, dice, sway=0.35):
    for k, ((p, n, d, w), (q, _, _, v)) in enumerate(zip(spots, spots[1:])):
        c = (p + q) / 2 + d * long * dice.uniform(0.55, 1.15) + (q - p) * dice.uniform(-sway, sway) + n * dice.uniform(-0.001, 0.004)
        a, b, tip = t.add(p, w), t.add(q, v), t.add(c, w)
        s = slots[k % len(slots)]
        t.tri(a, b, tip, s, n)
        a, b, tip = t.add(p, w), t.add(q, v), t.add(c, w)
        t.tri(a, b, tip, s, -n)


def tucked(y, at, deep=0.018, over=0.03): return deep * (1 - float(smooth(at, at + over, y)))
