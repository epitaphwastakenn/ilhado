import sys
from TRAJE_foto import *
from TRAJE_pecas import *
from TRAJE_manga import sleeve, view_elbow, view_wrist

tint_names = {'top': ('shirt', 'shirtTrim', 'shirtDark'), 'jacket': ('jacket', 'jacketTrim', 'jacketDark'), 'pants': ('pants', 'pantsTrim', 'pantsDark'), 'shoes': ('shoes', 'shoesTrim', 'shoesDark')}
slot_names.update({'shirt': 16, 'shirtTrim': 17, 'shirtDark': 18, 'pants': 19, 'pantsTrim': 20, 'pantsDark': 21, 'jacket': 55, 'jacketTrim': 56, 'jacketDark': 57, 'shoes': 58, 'shoesTrim': 59, 'shoesDark': 60})
arm_full = [0, 1, 2, 3, 4.5, 6, 7, 8, 9.5, 11, 11.7]
arm_tight = [0, 1, 2, 3, 4.5, 6, 7, 8, 9, 10, 11, 11.7]
leg_full = [0.7, 0.62, 0.53, 0.47, 0.43, 0.39, 0.31, 0.22, 0.14]
tight = 0.005
slab = ((0.0, 0.55), (0.06, 1.0), (0.94, 1.0), (1.0, 0.55))
around = lambda a: abs((a + 180) % 360 - 180)


def curve(*marks): return lambda v: float(np.interp(v, [m[0] for m in marks], [m[1] for m in marks]))


def curve_a(*marks):
    at = curve(*marks)
    return lambda a, y: at(y)


def cling(p, spread=0.075, loose=0.0):
    x, y, z = p
    right = float(smooth(-spread, spread, x))
    if y > 0.93: return torso_skin(p)

    def side_of(s):
        if y > 0.745: return torso_skin((s * max(abs(x), 0.09), y, z))
        return blend(leg_station(s, max(y, 0.13))[4], 'Hips', loose * float(smooth(0.35, 0.7, y)))
    return side_of(-1) * (1 - right) + side_of(1) * right


def trunk(t, rows, lift, slot, arm=None, arm_lift=0.012, arm_slot=None, opening=None, lining=None, wall=0.002, line_shoulder=5.0, top_ring=True):
    rows = sorted(set(rows) | {1.215, 1.282, 1.338})
    t.lift_t, t.lift_a = (lambda a, y: call(lift, a, y)), (lambda a, r: call(arm_lift, a, r))
    first, start, info, grid = len(t.points), len(t.faces), {}, []
    count = 25 if opening else 24
    for y in rows:
        half, ring = opening(y) if opening else 0.0, []
        for j in range(count):
            a = j * 15.0
            if opening and a < 45: a = mix(half, 45, a / 45)
            elif opening and a > 315: a = 360 - mix(half, 45, (360 - a) / 45)
            p = seat(torso_point(a, y))
            k = t.add(p, torso_skin(p) if y <= 1.355 else blend('Torso', 'Head', 0.15))
            info[k] = ('t', 0, a, y)
            ring.append(k)
        grid.append(ring)
    armpit, shoulder_top = rows.index(1.215), rows.index(1.338)
    for i in range(len(rows) - 1):
        for j in range(24):
            if arm is not None and armpit <= i < shoulder_top and (3 <= j < 9 or 15 <= j < 21): continue
            n = (j + 1) % count
            mid = (t.points[grid[i][j]] + t.points[grid[i + 1][n]]) / 2
            t.quad(grid[i][j], grid[i][n], grid[i + 1][n], grid[i + 1][j], call(slot, info[grid[i][j]][2] + 7.5, (rows[i] + rows[i + 1]) / 2), mid - (0, mid[1], 0))
    if arm is not None:
        for side in (-1, 1):
            s = 3 if side > 0 else 15
            loop = [None] * 16
            for i in range(7): loop[i], loop[8 + i] = grid[armpit][s + i], grid[shoulder_top][s + 6 - i]
            loop[7], loop[15] = grid[armpit + 1][s + 6], grid[armpit + 1][s]
            c = np.mean([t.points[k] for k in loop], 0)
            for k, index in enumerate(loop):
                p, a = t.points[index], math.radians(337.5 - 22.5 * k)
                t.points[index] = mix(p, np.array((p[0], c[1] + math.sin(a) * 0.0675, c[2] + side * math.cos(a) * 0.1)), 0.85)
                t.skins[index] = shared('Torso', 'Shoulder' + tag(side), 'Arm' + tag(side), 0.12)
            previous, before = loop, -0.5
            for r in arm:
                c, axis, w, d, skin = arm_station(side, r)
                front, across = ring_frame(axis)
                ring = []
                for k in range(16):
                    index = t.add(c + ring_offset(front, across, w, d, k * 22.5), skin)
                    info[index] = ('a', side, math.degrees(math.atan2(-side * math.sin(math.radians(k * 22.5)), math.cos(math.radians(k * 22.5)))) % 360, r)
                    ring.append(index)
                ring = t.align(previous, ring)
                begin = len(t.faces)
                t.bridge(previous, ring, lambda i, ring=ring, r=r, before=before: call(arm_slot or slot, t.middle(info, ring, i), (r + before) / 2), None)
                if before >= 0 and r <= line_shoulder: t.faces += [(a, d, b, s_) for a, b, d, s_ in t.faces[begin:]]
                previous, before = ring, r
    normals = np.zeros((len(t.points), 3))
    for a, b, c, _ in t.faces[start:]:
        n = np.cross(t.points[b] - t.points[a], t.points[c] - t.points[a])
        for k in (a, b, c): normals[k] += n
    for a in info:
        if normals[a] @ normals[a] < 1e-14: normals[a] = np.array((0, 0, 1.0))
    lined = {}
    if arm is not None:
        for side in (-1, 1):
            for k, value in info.items():
                if value[0] == 'a' and value[1] == side and value[3] <= line_shoulder: lined[k] = t.bare(t.arms[side])(value[2], value[3])[1]
    normals = unit(normals)
    for k in range(first, len(t.points)):
        region, side, a, v = info[k]
        t.points[k] = t.points[k] + lined.get(k, normals[k]) * (t.lift_t(a, v) if region == 't' else t.lift_a(a, v))
    t.info = info
    if opening:
        for j, other in ((0, 1), (24, 23)):
            inner = [t.add(t.bare(t.T)(info[ring[j]][2], rows[i], wall)[0], t.skins[ring[j]]) for i, ring in enumerate(grid)]
            for i in range(len(rows) - 1): t.quad(grid[i][j], grid[i + 1][j], inner[i + 1], inner[i], lining, t.points[grid[i][j]] - t.points[grid[i][other]])
    if top_ring:
        inner = [t.add(mix(t.points[k], np.array((0, t.points[k][1] - 0.012, -0.008)), 0.3), t.skins[k]) for k in grid[-1]]
        for j in range(24):
            n = (j + 1) % count
            t.quad(grid[-1][j], grid[-1][n], inner[n], inner[j], lining or call(slot, 0, 1.36), (0, 1.0, 0))
    return grid


def rim(t, surf, end, begin, lift, slot, inside, sides=24, bump=0.003, ribs=None, tuck=-0.004, first=0.0, arc=360.0, profile=((0.0, 0.9), (0.15, 1.0), (0.85, 1.0), (1.0, 1.0))):
    raised = lambda u: ribs if ribs and round((u - first) * sides / arc) % 2 == 0 else 0.0
    height = lambda u, k: max(0.0005, call(lift, u, mix(call(end, u), call(begin, u), k)) + (bump if k < 0.97 else -0.0025) + raised(u))
    tone_at = lambda u, k: inside if k <= 1e-6 else call(slot, u, k)
    return t.band(t.bare(surf), end, begin, height, tone_at, sides, profile=((0.0, tuck),) + tuple(profile), start=first, arc=arc)


def trousers(t, lift, slot, leg=None, leg_lift=0.01, leg_slot=None, waist=0.98, snug=False, rows=None):
    body = (lambda a, y: mix(call(lift, a, y), min(tight, call(lift, a, y)), float(smooth(0.85, 0.895, y)))) if snug else lift
    t.suit(rows or [0.745, 0.79, 0.84, 0.9, 0.945, waist], body, slot, neck=waist, leg=leg or leg_full, leg_lift=leg_lift, leg_slot=leg_slot, ankles=False)
    return t


def waistband(t, slot, inside, snug, low=0.944, high=0.982, bump=0.0035, sides=24, ribs=None): return rim(t, t.T, high, low, t.lift_t, slot, inside, sides, 0.0015 if snug else bump, ribs)


def drawstring(t, slot, snug, u=0, y=0.956, long=0.06):
    if snug: return
    c, m, w = frame_at(t.T, u, y, 0.007)
    for x in (-1, 1):
        t.tube([c + (x * 0.004, 0, 0), c + (x * 0.02, 0.008, 0.004), c + (x * 0.03, -0.004, 0.003), c + (x * 0.012, -0.004, 0.004)], 0.0032, slot, w, 4)
        t.tube([c, c + (x * 0.012, -long * 0.5, 0.003), c + (x * 0.015, -long, -0.002)], [0.0032, 0.0032, 0.0048], slot, w, 4)


def aside(surf, u, v, x):
    start, low, high = surf(u, v)[0][0], u - 80, u + 80
    for _ in range(24):
        mid = (low + high) / 2
        if surf(mid, v)[0][0] - start < x: low = mid
        else: high = mid
    return (low + high) / 2


def blossom(t, surf, u, v, r, petal, center, spin=0.0, lift=0.004):
    outline = []
    for i in range(5):
        for turn, reach in ((-0.5, 0.45), (-0.28, 0.95), (0.28, 0.95)): outline.append((r * reach * math.sin(math.tau * (i + turn) / 5), r * reach * math.cos(math.tau * (i + turn) / 5)))
    t.stamp(surf, u, v, outline, lift, petal, spin, dome=-0.001, wall=False)
    t.stamp(surf, u, v, circle(5, r * 0.3), lift + 0.003, center, spin, dome=0.002, wall=False)


def capped(plain, cap, high=0.078, wide=58): return lambda y, a: cap if y < high and around(a) < wide else plain


def loafer(t, side, slot, sole, inside, s=0.02, sides=20):
    levels = [(0.0, -0.09, 0.214, 0.08, 2.5), (s * 0.4, -0.094, 0.219, 0.085, 2.5), (s, -0.093, 0.217, 0.084, 2.5), (s + 0.002, -0.086, 0.21, 0.0775, 2.5), (s + 0.026, -0.086, 0.203, 0.077, 2.4), (s + 0.044, -0.087, 0.17, 0.075, 2.3, 0.04), (s + 0.058, -0.088, 0.128, 0.0735, 2.2, 0.02), (s + 0.068, -0.0885, 0.108, 0.0735, 2.2), (s + 0.069, -0.078, 0.098, 0.066, 2.2)]
    return t.shoe(side, levels, lambda y, a: sole if y < s + 0.0005 else inside if y > s + 0.0675 else call(slot, y, a), sides, sole)


def flat_bow(t, u, v, size, slot, knot, lift=0.003, height=0.005, surf=None):
    surf = surf or t.T
    for way in (-1, 1): t.stamp(surf, aside(surf, u, v, way * size * 0.62), v, [(x * size, y * size) for x, y in ((-0.5, 0.2), (0.1, 0.48), (0.5, 0.52), (0.56, 0), (0.5, -0.52), (0.1, -0.48), (-0.5, -0.2))] if way > 0 else [(-x * size, y * size) for x, y in ((-0.5, -0.2), (0.1, -0.48), (0.5, -0.52), (0.56, 0), (0.5, 0.52), (0.1, 0.48), (-0.5, 0.2))], height, slot, base=lift, dome=0.002, bevel=0.1)
    t.stamp(surf, u, v, box(size * 0.2, size * 0.26, 4, 8), height + 0.002, knot, base=lift, dome=0.002, bevel=0.14)


def clasp(t, surf, u, v, w, h, slot, lift):
    t.stamp(surf, u, v, box(w, h, 6, 8), lift, slot, bevel=0.12, sink=lift - 0.01)
    t.stamp(surf, u, v, box(w * 0.58, h * 0.5, 6, 4), lift + 0.0015, 'black', wall=False)


def leaf_flat(t, c, normal, along, length, width, slot, w, raise_, fold, droop, back):
    normal, along = unit(normal), np.asarray(along, float)
    along = unit(along - normal * (along @ normal) + normal * raise_)
    across = unit(np.cross(normal, along))
    up = np.cross(along, across)
    if up @ normal < 0: up = -up
    spots = (c, c + along * length * 0.42 + across * width + up * width * fold, c + along * length * 0.42 - across * width + up * width * fold, c + along * length * 0.45 - up * width * 0.1, c + along * length - up * droop * length)
    a, l, r, m, e = [t.add(p, w) for p in spots]
    for tri in ((a, l, m), (l, e, m), (e, r, m), (r, a, m)): t.tri(*tri, slot, normal + along * 0.01)
    if back:
        t.tri(a, l, e, back, -up)
        t.tri(a, e, r, back, -up)


def leaf_wrapped(t, surf, u, v, along, length, width, slot):
    go, (_, n, w) = t.shift(surf, u, v), surf(u, v)
    along = unit(along - n * (along @ n))
    across = unit(np.cross(n, along))
    spots = ((0, 0, 0.001), (0.42, 1, 0.0055), (0.42, -1, 0.0055), (0.45, 0, 0.0035), (1, 0, 0.0045))
    a, l, r, m, e = [t.add(*go(along * length * k + across * width * s, h)[::2]) for k, s, h in spots]
    for tri in ((a, l, m), (l, e, m), (e, r, m), (r, a, m)): t.tri(*tri, slot, n)


def shades_of(color):
    color, light = np.array(color, float), float(np.dot(color, (0.299, 0.587, 0.114))) / 255
    if light > 0.78: return color, mix(color, np.array((0.62, 0.67, 0.78)) * 255, 0.32), mix(color * 0.72, np.array((0.5, 0.54, 0.66)) * 255, 0.3)
    return color, mix(color, np.full(3, 255.0), 0.2 if light < 0.24 else 0.26), color * (0.52 if light < 0.24 else 0.66)


def hue(name): return tone(name) if name in slot_names else skin_tone if name == 'skin' else (206, 170, 110)


def painted(mesh, kind, color):
    shades = {name: tuple(c) for name, c in zip(tint_names[kind], shades_of(color))}
    return dict(p=mesh['p'], n=mesh['n'], w=mesh['w'], t=mesh['t'], c=np.array([shades.get(s) or hue(s) for s in mesh['s']], float), tag=kind)
