import random
import CORPO_kit as K
from TRAJE_pecas import *
import TRAJE_foto as foto

slot_names.update({name: value for name, value in K.slots.items() if 100 <= value < 128})
slot_names.update(skin=0, skinShade=1, shirt=16, shirtTrim=17, shirtDark=18, pants=19, pantsTrim=20, pantsDark=21, jacket=55, jacketTrim=56, jacketDark=57, shoes=58, shoesTrim=59, shoesDark=60)
clothText = open(os.path.join(root, 'Assets/Ilhado/Scripts/Player/CharacterLookClothes.cs'), encoding='utf8').read()
for index, color in enumerate(re.findall(r'Color32\((\d+), (\d+), (\d+)', clothText)): slot_colors[100 + index] = tuple(map(int, color))


def dye(slot, color):
    first = slot_names[slot]
    slot_colors[first] = tuple(color)
    slot_colors[first + 1] = tuple(int(c + (255 - c) * 0.24) for c in color)
    slot_colors[first + 2] = tuple(int(c * 0.62) for c in color)


def ramp(*pairs):
    pairs = sorted(pairs)
    xs, ys = [p[0] for p in pairs], [p[1] for p in pairs]
    return lambda v: float(np.interp(v, xs, ys))


def turnOf(u, center): return abs((u - center + 180) % 360 - 180)


def crumple(*marks):
    def at(u, y):
        out = 0.0
        for y0, u0, tall, amount in marks:
            near = 0.35 + 0.65 * math.cos(math.radians(turnOf(u, u0)) / 2) ** 2
            out += amount * near * (math.exp(-((y - y0) / tall) ** 2) - 0.75 * math.exp(-((y - y0 - tall * 1.7) / tall) ** 2))
        return out
    return at


class Calca(Traje):
    def __init__(self, snug=False):
        super().__init__()
        self.snug = snug
        self.flanks = {side: self.F(side) for side in (-1, 1)}

    def F(self, side):
        def point(u, y):
            shift = u * 0.002
            high = max(0.745, y)
            theta = math.degrees(K.theta_of(high, K.arc_of(high, math.pi / 2) + shift))
            upper = self.T(side * theta, high)
            if y >= 0.745: return upper[0], upper[2]
            r = float(np.mean(leg_station(side, y)[2:4]))
            lower = self.legs[side](90 + math.degrees(shift / (r + 0.012)), y)
            t = float(smooth(0.665, 0.745, y))
            return mix(lower[0], upper[0], t), lower[2] * (1 - t) + upper[2] * t

        def at(u, y, extra=0.0):
            p, w = point(u, y)
            n = unit(np.cross(point(u, y + 0.005)[0] - point(u, y - 0.005)[0], point(u + 1.5, y)[0] - point(u - 1.5, y)[0]))
            if n[0] * side < 0: n = -n
            return p + n * extra, n, w
        return at

    def lower(self, liftT, liftL, leg, slot='pants', legSlot=None, waist=0.98, levels=(0.745, 0.8, 0.86, 0.92, 0.95), half=None, turns=None, crotch=3, hem=0.8, hemSlot='pantsDark', shin=False, tuck=0.945, tight=0.0045):
        self.lift_t = (lambda u, y: mix(liftT(u, y), tight, float(smooth(0.86, 0.9, y)))) if self.snug else (lambda u, y: mix(liftT(u, y), 0.0065, float(smooth(tuck - 0.02, tuck, y)))) if tuck else liftT
        self.lift_l = liftL
        half = half or [15.0 * i for i in range(13)]
        us = half + [360 - u for u in half[-2:0:-1]]
        rows = list(levels) + [waist]
        count, middle = len(us), len(half) - 1
        first, start = len(self.points), len(self.faces)
        info, grid = {}, []
        for y in rows:
            ring = []
            for u in us:
                p = seat(torso_point(u, y))
                k = self.add(p, torso_skin(p))
                info[k] = (True, u, y)
                ring.append(k)
            grid.append(ring)
        for i in range(len(rows) - 1):
            for j in range(count):
                m = (j + 1) % count
                mid = (self.points[grid[i][j]] + self.points[grid[i + 1][m]]) / 2
                column_ = j if j < middle else 2 * middle - 1 - j
                self.quad(grid[i][j], grid[i][m], grid[i + 1][m], grid[i + 1][j], call(slot, 'quadril', column_, i, (us[j] + (us[m] or 360)) / 2, (rows[i] + rows[i + 1]) / 2), mid - (0, mid[1], 0))
        strip = []
        for i in range(crotch):
            t = (i + 1) / (crotch + 1)
            z = mix(0.142, -0.142, t)
            k = self.add((0, 0.745 - 0.036 * math.sin(math.pi * t) ** 0.6, z * 0.98), blend(blend('Hips', 'ThighL', 0.25), 'ThighR', 0.2))
            info[k] = (True, 0.0, 0.745)
            strip.append(k)
        ends = {'waist': grid[-1]}
        for side in (-1, 1):
            loop = [grid[0][i if side > 0 else -i % count] for i in range(middle + 1)] + strip[::-1]
            n = len(loop)
            fixed = []
            for k in loop:
                p = self.points[k]
                a = math.degrees(math.atan2(p[0] * side - 0.122, p[2]))
                while fixed and a < fixed[-1] - 0.5: a += 360
                fixed.append(a)
            if turns: aims = [fixed[0] + 360 * t for t in np.cumsum([0] + list(turns))[:-1] / sum(turns)]
            else: aims = [fixed[0] + 360 * i / n for i in range(n)]
            previous, before = loop, 0.745
            for r, y in enumerate(leg):
                c, axis, w, d, skin = leg_station(side, y)
                if shin and y < 0.2: skin = blend('Shin' + tag(side), 'Foot' + tag(side), 0.12 * float(smooth(0.2, 0.12, y)))
                front, across = ring_frame(axis)
                t = float(smooth(0.0, 0.14, 0.72 - y))
                ring = []
                for a, b in zip(fixed, aims):
                    u = mix(a, b, t)
                    p = c + ring_offset(front, across, w, d, -side * u)
                    if y >= 0.6: p = seat(p)
                    k = self.add(p, skin)
                    info[k] = (False, u % 360, y)
                    ring.append(k)
                center = np.array((c[0], (y + before) / 2, c[2]))
                for i in range(n):
                    j = (i + 1) % n
                    mid = (self.points[previous[i]] + self.points[previous[j]] + self.points[ring[i]] + self.points[ring[j]]) / 4
                    u = (mix(fixed[i], aims[i], t) + mix(fixed[j] if j else fixed[0] + 360, aims[j] if j else aims[0] + 360, t)) / 2
                    s = call(legSlot or slot, side, i, r, u % 360, (y + before) / 2)
                    if s: self.quad(previous[i], previous[j], ring[j], ring[i], s, mid - center)
                previous, before = ring, y
            ends[side] = previous
        normals = np.zeros((len(self.points), 3))
        for a, b, c, _ in self.faces[start:]:
            n = np.cross(self.points[b] - self.points[a], self.points[c] - self.points[a])
            for k in (a, b, c): normals[k] += n
        normals = unit(normals)
        for k in range(first, len(self.points)):
            region, u, y = info[k]
            amount = self.lift_t(u, y) if region else self.lift_l(u, y)
            if region and y < 0.75: amount = min(amount, 0.017)
            self.points[k] = self.points[k] + normals[k] * amount
        for side in (-1, 1):
            if hem: self.rim(ends[side], leg_station(side, leg[-1])[0], hem, hemSlot, -1)
        self.rim(ends['waist'], (0, waist, section(waist)[3]), 0.8, call(slot, 'quadril', 0, len(rows) - 2, 0, waist), 1)
        self.ends = ends
        return ends

    def rim(self, ring, center, keep, slot, way, deep=0.004):
        inner = [self.add(mix(np.array((center[0], self.points[k][1] - way * deep, center[2])), self.points[k], keep), self.skins[k]) for k in ring]
        for i in range(len(ring)):
            j = (i + 1) % len(ring)
            self.quad(ring[i], ring[j], inner[j], inner[i], slot, (0, way, 0))

    def waistband(self, y0=0.944, y1=0.984, lift=0.0135, slot='pantsTrim', sides=28, ribs=None, profile=None):
        if self.snug: return
        self.band(self.bare(self.T), y0, y1, lift, slot, sides, profile or ((0, -0.002), (0.08, 0.94), (0.9, 0.96), (1, 0.12)), ribs)

    def seam(self, surf, path, slot, half=0.002, lift=0.0024, steps=8, closed=False): return self.strap(surf, path, half, lift, slot, steps, -0.003, closed, 0.7)

    def fly(self, slot='pantsDark', low=0.79, high=0.94, curved=True):
        if self.snug: high = 0.88
        self.seam(self.T, [(0, y) for y in np.linspace(0.755, high, 5)], 'pantsDark', 0.0018, 0.0022, 5)
        if curved: self.seam(self.T, [(1.0, low), (5.5, low + 0.022), (7.2, low + 0.055), (7.2, high)], slot, 0.0018, 0.0024, 7)

    def frontPockets(self, slot, wide=1.0, inner=None):
        if self.snug: return
        for way in (-1, 1): self.seam(self.T, [(way * 26, 0.94), (way * 30, 0.905), (way * 44, 0.876), (way * 66 * wide, 0.868)], slot, 0.0024, 0.003, 7)

    def backPocket(self, u, y=0.848, w=0.04, h=0.038, slot='pants', line=None, lift=0.0045, shape=None):
        shape = shape or [(-w, h), (w, h), (w * 0.96, -h * 0.62), (0, -h * 1.05), (-w * 0.96, -h * 0.62)]
        self.pool(self.T, u, y, shape, lift, slot, round_=0.1, step=0.02)
        if line:
            for dy in (0.018,): self.seam(self.T, [self.reach(self.T, u, y, x, dy - 0.012 * abs(math.sin(x / w * math.pi))) for x in np.linspace(-w * 0.86, w * 0.86, 7)], line, 0.0016, lift + 0.002, 8)

    def reach(self, surf, u, v, x, y):
        p, n, _ = surf(u, v)
        up = unit(np.array((0, 1.0, 0)) - n * n[1])
        across = np.cross(up, n)
        a, b = surf(u + 1, v)[0], surf(u - 1, v)[0]
        perUnit = (a - b) @ across / 2
        return (u + x / perUnit, v + y)

    def pool(self, surf, u, v, outline, height, slot, sideSlot=None, spin=0.0, bevel=0.06, round_=0.0, dome=0.0, sink=-0.003, base=0.0, step=0.022):
        pts = [np.array(p, float) for p in outline]
        if round_:
            soft = []
            for i, p in enumerate(pts):
                a, b = pts[i - 1], pts[(i + 1) % len(pts)]
                soft += [mix(p, a, round_), mix(p, b, round_)]
            pts = soft
        c, s = math.cos(math.radians(spin)), math.sin(math.radians(spin))
        size = max(math.hypot(*p) for p in pts)
        levels = max(1, int(math.ceil(size / step)) - 1)
        rings = []
        n = surf(u, v)[1]
        go = self.shift(surf, u, v)
        up = unit(np.array((0, 1.0, 0)) - n * n[1])
        across = np.cross(up, n)

        def put(p, h):
            x, y = p[0] * c + p[1] * s, p[1] * c - p[0] * s
            q, _, w = go(across * x + up * y, h)
            return self.add(q, w)

        low = [put(p, sink) for p in pts]
        for i in range(levels):
            k = 1 - i / levels * 0.999 if i else 1 - bevel
            if levels > 1 and i: k = (1 - bevel) * (1 - i / levels)
            rings.append([put(p * k, base + height + dome * (1 - k * k)) for p in pts])
        center = put(np.zeros(2), base + height + dome)
        self.fan(rings[-1], center, slot, n)
        for a, b in zip(rings, rings[1:]):
            for i in range(len(pts)): self.quad(a[i], a[(i + 1) % len(pts)], b[(i + 1) % len(pts)], b[i], slot, n)
        mid = np.mean([self.points[k] for k in rings[0]], 0)
        for i in range(len(pts)):
            j = (i + 1) % len(pts)
            self.quad(rings[0][i], rings[0][j], low[j], low[i], sideSlot or slot, (self.points[low[i]] + self.points[low[j]]) / 2 - mid + n * 0.002)
        return rings[0]

    def bag(self, surf, u, v, w, h, depth, slot, flap=None, stud=None, spin=0.0, flapTall=0.38, strapSlot=None):
        self.pool(surf, u, v, [(-w, h), (w, h), (w, -h), (-w, -h)], depth, slot, 'pantsDark' if slot != 'pantsDark' else None, spin, 0.1, 0.16, 0.002, step=0.045)
        if not flap: return
        fw, top, low = w * 1.08, h * 1.1, h * (1.1 - flapTall * 2)
        place = lambda x, y: self.reach(surf, u, v, x, y)
        at = place(0, (top + low) / 2)
        self.pool(surf, *at, [(-fw, (top - low) / 2), (fw, (top - low) / 2), (fw, -(top - low) * 0.3), (0, -(top - low) * 0.62), (-fw, -(top - low) * 0.3)], 0.0045, flap, None, spin, 0.05, 0.0, 0, 0.0, depth + 0.0008, step=0.045)
        if stud: self.stamp(surf, *place(0, low - (top - low) * 0.02), circle(7, 0.0062), 0.004, stud, dome=0.0022, bevel=0.2, sink=depth * 0.6, base=depth + 0.004, rigid=True)

    def chain(self, line, size, slot, skins, sides=3):
        line = [np.asarray(p, float) for p in line]
        for i in range(len(line) - 1):
            a, b = line[i], line[i + 1]
            along = unit(b - a)
            side_ = unit(np.cross(along, (0, 1, 0) if abs(along[1]) < 0.8 else (0, 0, 1)))
            face = side_ if i % 2 else np.cross(along, side_)
            long = np.linalg.norm(b - a) * 0.72
            c = (a + b) / 2
            path = [c + along * long * math.cos(q) + face * size * math.sin(q) for q in np.linspace(0, math.tau, 6)[:-1]]
            self.tube(path, size * 0.36, slot, skins(c), sides, np.cross(along, face), 1.0, False, True)

    def fringe(self, side, y, count, drop, slot, lift=None, seed=3, surf=None, sink=0.012):
        dice = random.Random(seed + side)
        surf = surf or self.legs[side]
        for i in range(count):
            u = 360 * i / count
            a = surf(u - 180 / count * 1.15, y + sink, 0.0016 if lift is None else lift)
            b = surf(u + 180 / count * 1.15, y + sink, 0.0016 if lift is None else lift)
            c = surf(u + dice.uniform(-5, 5), y - drop * dice.uniform(0.6, 1.25), (0.001 if lift is None else lift) + dice.uniform(-0.002, 0.002))
            ids = [self.add(q[0], q[2]) for q in (a, b, c)]
            self.tri(*ids, slot, a[1])
            back = [self.add(q[0], q[2]) for q in (a, b, c)]
            self.tri(*back, slot, -a[1])

    def cord(self, points, radius, slot, sides=3): self.tube([p for p, _, _ in points], radius, slot, [w for _, _, w in points], sides, points[0][1], 0.8)

    def studs(self, us, y, slot, lift=0.016, r=0.0068, surf=None):
        for u in us: self.stamp(surf or self.bare(self.T), u, y, box(r, r, 6, 4), 0.004, slot, dome=0.004, bevel=0.1, sink=-0.002, base=lift, rigid=True, wall=False)


def shoeSurf(side, levels, stiff=False):
    ys = [l[0] for l in levels]
    table_ = [[l[k] if k < 5 else (l[5] if len(l) > 5 else (l[1] + l[2]) / 2) for l in levels] for k in range(1, 6)]

    def point(u, y):
        back, front, half, q, c = (float(np.interp(y, ys, row)) for row in table_)
        a = math.radians(u)
        s, co = float(power(math.sin(a), q)), float(power(math.cos(a), q))
        z = c + (front - c if co > 0 else c - back) * co
        x = half * s * (1 - 0.1 * max(0, co)) if y < 0.1 else half * s
        return np.array((side * (0.135 + x), y, z))

    def at(u, y, extra=0.0):
        p = point(u, y)
        n = unit(np.cross(point(u, y + 0.002) - point(u, y - 0.002), point(u + 1.5, y) - point(u - 1.5, y)))
        if n @ (p - np.array((side * 0.135, y - 0.02, table_[4][0]))) < 0: n = -n
        p = p + n * extra
        return p, n, shoeSkin(side, p, stiff)
    return at


def shoeSkin(side, p, stiff=False):
    foot, toes, shin = 'Foot' + tag(side), 'Toes' + tag(side), 'Shin' + tag(side)
    y, z = p[1], p[2]
    if y > 0.2: return leg_station(side, y)[4]
    up = float(smooth(0.065, 0.155, y))
    if stiff: return blend(foot, shin, float(smooth(0.1, 0.2, y)))
    return blend(blend(foot, toes, float(smooth(0.112, 0.162, z)) * (1 - float(smooth(0.07, 0.1, y)))), shin, up)


class Calcado(Calca):
    def hull(self, side, levels, slot, sides=20, sole=None, stiff=False, cap=True):
        rings = []
        surf = shoeSurf(side, levels, stiff)
        middle = np.array((side * 0.135, 0, 0))
        for y, back, front, half, q, *more in levels:
            c = more[0] if more else (back + front) / 2
            ring = []
            for k in range(sides):
                a = math.tau * k / sides
                s, co = float(power(math.sin(a), q)), float(power(math.cos(a), q))
                p = np.array((side * (0.135 + half * s * (1 - 0.1 * max(0, co) if y < 0.1 else 1)), y, c + (front - c if co > 0 else c - back) * co))
                ring.append(self.add(p, shoeSkin(side, p, stiff)))
            rings.append(ring)
        for i, (a, b) in enumerate(zip(rings, rings[1:])):
            y = (levels[i][0] + levels[i + 1][0]) / 2
            for k in range(sides):
                m = (k + 1) % sides
                mid = (self.points[a[k]] + self.points[a[m]] + self.points[b[k]] + self.points[b[m]]) / 4
                out = mid - np.array((side * 0.135, mid[1], (levels[i][1] + levels[i][2]) / 2))
                if abs(levels[i][0] - levels[i + 1][0]) < 0.0035: out = np.array((0, 1.0 if levels[i][3] > levels[i + 1][3] else -1.0, 0))
                self.quad(a[k], a[m], b[m], b[k], call(slot, y, 360 * (k + 0.5) / sides), out)
        if cap:
            mid = self.add((side * 0.135, levels[0][0], (levels[0][1] + levels[0][2]) / 2), 'Foot' + tag(side))
            self.fan(rings[0], mid, sole or call(slot, levels[0][0], 0), (0, -1, 0))
        return surf

    def lace(self, surf, y, slot, wide=30, r=0.0048, tilt=0.004, lift=0.004, back=False):
        for way in (-1, 1):
            path = [surf(u, y + way * tilt * u / wide, lift) for u in np.linspace(-wide, wide, 4)]
            self.tube([p for p, _, _ in path], [r * k for k in (0.75, 1.05, 1.05, 0.75)], slot, [w for _, _, w in path], 4, path[1][1], 0.75, False)
            if back: break


def readClothes():
    data = open(os.path.join(root, 'Assets/Ilhado/Modelos/CORPO/roupas.bytes'), 'rb').read()
    total = struct.unpack_from('<i', data, 0)[0]
    out = {}
    for i in range(total):
        group, variant, vertices, indices, offset = struct.unpack_from('<BBiii', data, 4 + i * 14)
        rows = np.frombuffer(data, kind_of, vertices, offset)
        tris = np.frombuffer(data, '<u2', indices, offset + vertices * 21).reshape(-1, 3).astype(int)
        weights = np.zeros((vertices, bone_count))
        for k in range(4): np.add.at(weights, (np.arange(vertices), rows['b'][:, k]), rows['w'][:, k] / 255.0)
        weights /= np.maximum(1e-6, weights.sum(1, keepdims=True))
        out[K.groups[group], variant] = dict(p=rows['p'] / 12000.0, n=unit(rows['n'].astype(float)), uv=rows['uv'] / 65535.0 * (1024, 768), w=weights, t=tris)
    return out
