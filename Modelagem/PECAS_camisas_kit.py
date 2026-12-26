import CORPO_corte as C
import CORPO_camisas
import CORPO_kit
from CORPO_camisas import Top, rib_cuff, fold_cuff, hood, kangaroo
from TRAJE_foto import *
from scipy.spatial import cKDTree
from TRAJE_pecas import *
from TRAJE_manga import view_spot, view_elbow, view_wrist, shrink

CORPO_kit.Cloth.slot = lambda self, name: name
tau = math.tau
full, elbow, arm_steps = C.arm_total, C.arm_steps[8], C.arm_steps
cloth_text = open(os.path.join(root, 'Assets/Ilhado/Scripts/Player/CharacterLookClothes.cs'), encoding='utf8').read()
slot_names.update({n: int(v) for n, v in re.findall(r'public const int (\w+) = (\d+);', cloth_text)})
slot_names.update(skin=0, shirt=16, shirtTrim=17, shirtDark=18)
slot_colors.update({100 + i: tuple(map(int, c)) for i, c in enumerate(re.findall(r'Color32\((\d+), (\d+), (\d+)', cloth_text))})


def plain(slot): return slot.split('@')[0]


def weights(skin):
    w = np.zeros(bone_count)
    for b, k in skin.items(): w[b] += k
    return w / w.sum()


def flipped(w):
    out = w.copy()
    for a, b in C.swap.items(): out[b] = w[a]
    return out


def curve(points, per=3, closed=True):
    p = np.array(points, float)
    n = len(p)
    out = []
    for i in range(n if closed else n - 1):
        a, b, c, d = (p[(i + k) % n] for k in (-1, 0, 1, 2)) if closed else (p[max(0, min(n - 1, i + k))] for k in (-1, 0, 1, 2))
        for j in range(per):
            f = j / per
            out.append(0.5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f ** 3))
    if not closed: out.append(p[-1])
    return [tuple(q) for q in out]


def mirrored(points): return [tuple(p) for p in points] + [(-x, y) for x, y in reversed(points) if abs(x) > 1e-6]


def moved(outline, x=0.0, y=0.0, size=1.0, spin=0.0, tall=None):
    c, s = math.cos(math.radians(spin)), math.sin(math.radians(spin))
    tall = size if tall is None else tall
    return [(x + (a * size) * c + (b * tall) * s, y + (b * tall) * c - (a * size) * s) for a, b in outline]


def area_of(outline): return 0.5 * sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(outline, outline[1:] + outline[:1]))


def grown(outline, amount):
    p = np.array(outline, float)
    if area_of(outline) < 0: p = p[::-1]
    before, after = np.roll(p, 1, 0), np.roll(p, -1, 0)
    a, b = unit(p - before), unit(after - p)
    na, nb = np.stack((a[:, 1], -a[:, 0]), 1), np.stack((b[:, 1], -b[:, 0]), 1)
    n = na + nb
    n = n / np.maximum(0.7, (n * n).sum(1, keepdims=True)) * 2
    return [tuple(q) for q in p + n * amount]


def stroke(points, width, per=0):
    if per: points = curve(points, per, False)
    p = np.array(points, float)
    d = unit(np.gradient(p, axis=0))
    n = np.stack((-d[:, 1], d[:, 0]), 1)
    w = np.array(width if hasattr(width, '__len__') else [width] * 2, float)
    half = np.interp(np.linspace(0, 1, len(p)), np.linspace(0, 1, len(w)), w)[:, None] / 2
    return [tuple(q) for q in p + n * half] + [tuple(q) for q in (p - n * half)[::-1]]


def ears(outline):
    p = [np.array(q, float) for q in outline]
    ids = list(range(len(p)))
    if area_of(outline) < 0: ids.reverse()
    cross = lambda a, b, c: (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0])
    tris = []
    while len(ids) > 3:
        best = None
        for i in range(len(ids)):
            a, b, c = ids[i - 1], ids[i], ids[(i + 1) % len(ids)]
            turn = cross(p[a], p[b], p[c])
            if turn <= 1e-12: continue
            if any(cross(p[a], p[b], p[q]) >= -1e-12 and cross(p[b], p[c], p[q]) >= -1e-12 and cross(p[c], p[a], p[q]) >= -1e-12 for q in ids if q not in (a, b, c)): continue
            long_ = np.sum((p[a] - p[c]) ** 2)
            if best is None or long_ < best[0]: best = (long_, i, (a, b, c))
        if best is None: break
        tris.append(best[2])
        ids.pop(best[1])
    if len(ids) == 3: tris.append(tuple(ids))
    return tris


class Shirt(Traje):
    def __init__(self, snug=False):
        super().__init__()
        self.snug, self.crease = snug, 50.0
        self.marks, self.tube_ = [], None

    def fit(self, loose):
        if not self.snug: return loose
        return lambda a, v: 0.0036 + min(0.0022, max(0.0, loose(a, v) - 0.008) * 0.14) + 0.0035 * C.smooth(1.27, 1.33, v)

    def body(self, grow, hem=0.866, neck=1.372, cols=40, step=0.036, dense=(), top=None, tail=None, slot='shirt@b', edge='shirtDark', snug_hem=0.864, levels=None):
        flare = 0.003 if not self.snug and hem < 0.95 else 0.0
        fitted = self.fit(grow)
        self.grow = lambda a, y: fitted(a, y) + flare * C.smooth(0.965, 0.905, y)
        if self.snug and hem < 0.95: hem, tail = snug_hem, None
        self.hem = hem
        pick = (lambda shell_, r, k: slot(math.degrees(C.wrap(self.angles[k] + 0.5 * C.wrap(self.angles[(k + 1) % cols] - self.angles[k]))), self.rows[r])) if callable(slot) else slot
        self.angles = C.even(1.05, cols)
        plan = list(levels) if levels else C.rows_between(hem, 1.335, step, dense)
        plan = [hem] + [y for y in plan if y > hem + 0.004] + [y for y in (1.335, 1.35, 1.362) if y > plan[-1] + 0.004]
        self.rows = [(a + b) / 2 for a, b in zip(plan, plan[1:] + [neck])]
        self.plan = plan
        if levels:
            kept = CORPO_camisas.rows_between
            CORPO_camisas.rows_between = lambda *a: [y for y in plan if y < 1.349]
        try: self.top = Top(False, self.grow, hem_y=hem, neck=neck, cols=cols, slot=pick, step=step, dense=dense, top=top, tail=tail)
        finally:
            if levels: CORPO_camisas.rows_between = kept
        self.c, self.t = self.top.c, self.top.t
        if edge: self.top.edge(edge, 0.014, 0.003)
        return self.top

    def sleeves(self, end, grow, slot='shirt@a', **more):
        self.end = end
        self.tube_ = self.top.sleeves(end, self.fit(grow), slot, **more)
        return self.tube_

    def spot(self, where, u, v, x, y, lift):
        if where == 0:
            a, b = self.t.locate(math.radians(u), v, -x, y)
            return self.t.point(a, b, lift), weights(self.t.skin(a, b))
        a, b = self.tube_.locate(math.radians(u), v, -x * where, y)
        p, w = self.tube_.point(a, b, lift), weights(self.tube_.skin(a, b))
        return (p, w) if where > 0 else (p * (-1, 1, 1), flipped(w))

    def out(self, where, u, v):
        if where == 0: return self.t.normal(math.radians(u), v)
        return self.tube_.normal(math.radians(u), v) * (where, 1, 1)

    def decal(self, where, u, v, outline, height, slot, step=0.042, sink=-0.002, wall=None, dome=0.0, edges=True):
        if self.snug: height, dome = height * 0.75, dome * 0.6
        p = [tuple(q) for q in outline]
        tris = ears(p)
        n = len(p)
        rim = {(i, (i + 1) % n) for i in range(n)}
        while True:
            cut = {}
            for tri in tris:
                for a, b in zip(tri, tri[1:] + tri[:1]):
                    key = (min(a, b), max(a, b))
                    if key not in cut and math.dist(p[a], p[b]) > step:
                        cut[key] = len(p)
                        p.append(((p[a][0] + p[b][0]) / 2, (p[a][1] + p[b][1]) / 2))
            if not cut: break
            rim = {pair for a, b in rim for pair in (((a, cut[min(a, b), max(a, b)]), (cut[min(a, b), max(a, b)], b)) if (min(a, b), max(a, b)) in cut else ((a, b),))}
            fresh = []
            for a, b, c in tris:
                ab, bc, ca = (cut.get((min(q), max(q))) for q in ((a, b), (b, c), (c, a)))
                ring = [k for k in (a, ab, b, bc, c, ca) if k is not None]
                if len(ring) == 3: fresh.append((a, b, c))
                elif len(ring) == 4:
                    if ab is not None: fresh += [(a, ab, c), (ab, b, c)]
                    elif bc is not None: fresh += [(b, bc, a), (bc, c, a)]
                    else: fresh += [(c, ca, b), (ca, a, b)]
                elif len(ring) == 5:
                    if ab is None: fresh += [(ca, bc, c), (a, b, bc), (a, bc, ca)]
                    elif bc is None: fresh += [(ab, ca, a), (b, c, ca), (b, ca, ab)]
                    else: fresh += [(bc, ab, b), (c, a, ab), (c, ab, bc)]
                else: fresh += [(a, ab, ca), (b, bc, ab), (c, ca, bc), (ab, bc, ca)]
            tris = fresh
        border = {k for pair in rim for k in pair}
        ids = []
        for k, (x, y) in enumerate(p): ids.append(self.add(*self.spot(where, u, v, x, y, height + (0 if k in border else dome))))
        n_ = self.out(where, u, v)
        for a, b, c in tris: self.tri(ids[a], ids[b], ids[c], slot, n_)
        if not edges: return ids
        low = {k: self.add(self.spot(where, u, v, *p[k], sink)[0], self.skins[ids[k]]) for k in border}
        turn = 1 if area_of([tuple(q) for q in outline]) > 0 else -1
        for a, b in rim:
            d = np.array(p[b]) - np.array(p[a])
            m = (np.array(p[a]) + np.array(p[b])) / 2
            side = np.array((d[1], -d[0])) * turn
            away = self.spot(where, u, v, *(m + unit(side) * 0.004), 0)[0] - self.spot(where, u, v, *m, 0)[0]
            self.quad(ids[a], ids[b], low[b], low[a], wall or slot, away)
        return ids

    def backed(self, where, u, v, outline, height, slot, rim, width=0.006, **more):
        outline = [tuple(q) for q in outline]
        if area_of(outline) < 0: outline.reverse()
        inner, outer = grown(outline, -0.0022), grown(outline, width)
        lift = max(0.0021, height * 0.42) * (0.75 if self.snug else 1)
        low, high = ([self.add(*self.spot(where, u, v, x, y, lift)) for x, y in ring] for ring in (inner, outer))
        n = self.out(where, u, v)
        for i in range(len(outline)): self.quad(low[i], low[(i + 1) % len(outline)], high[(i + 1) % len(outline)], high[i], rim, n)
        self.decal(where, u, v, outline, height, slot, sink=height * 0.2, **more)

    def rope(self, where, path, half, slot, sink=-0.002, flat_=0.0):
        rows = []
        for i, (u, v, x, y, lift) in enumerate(path):
            a, b = path[max(0, i - 1)], path[min(len(path) - 1, i + 1)]
            d = unit(np.array((b[2] - a[2], (b[1] - a[1]) * (1 if where == 0 else -1) + b[3] - a[3])))
            side = np.array((-d[1], d[0]))
            h = call(half, i / (len(path) - 1))
            cross = [(-h, sink), (-h * flat_, lift), (h * flat_, lift), (h, sink)] if flat_ else [(-h, sink), (0, lift), (h, sink)]
            rows.append([self.add(*self.spot(where, u, v, x + side[0] * k, y + side[1] * k, e if e < 0 or not self.snug else e * 0.7)) for k, e in cross])
        n = self.out(where, path[len(path) // 2][0], path[len(path) // 2][1])
        for a, b, p in zip(rows, rows[1:], path):
            n = self.out(where, p[0], p[1])
            for k in range(len(a) - 1): self.quad(a[k], b[k], b[k + 1], a[k + 1], slot, n)
        return rows

    def frill(self, where, path, drop, lift, flare, wave, slot, back=None, cup=0.0):
        if self.snug: lift, flare, wave = min(lift, 0.004), min(flare, 0.0035), min(wave, 0.0022)
        rows = [[], [], []]
        for i, (u, v, x, y) in enumerate(path):
            way = 1 if i % 2 else -1
            for row, t, e in zip(rows, (0.0, 0.55, 1.0), (lift, lift + flare * 0.7 + way * wave * 0.5, lift + flare + way * wave)):
                row.append(self.add(*self.spot(where, u, v, x + call(cup, i / (len(path) - 1)) * t, y - call(drop, i / (len(path) - 1)) * t, e)))
        for a, b in zip(rows, rows[1:]):
            for i in range(len(path) - 1):
                n = self.out(where, path[i][0], path[i][1])
                self.quad(a[i], a[i + 1], b[i + 1], b[i], slot, n)
                self.quad(a[i], a[i + 1], b[i + 1], b[i], back or slot, -n)
        return rows

    def patch(self, rows, lift, slot, across=5):
        base = C.Torso(lambda a, y: lift)
        spots = [[(C.theta_of(min(1.33, y), half * f), y) for f in C.spread(-1, 1, across)] for y, half in rows]
        self.c.grid([[base.point(*q) for q in row] for row in spots], [[base.skin(*q) for q in row] for row in spots], slot, False, C.V(0, 0, 1))

    def surface(self, where=0):
        def at(u, v, extra=0.0):
            p, w = self.spot(where, u, v, 0, 0, extra)
            return p, self.out(where, u, v), w
        return at

    def rib(self, slot='shirtTrim', wide=0.028, height=0.006, columns=40, ribs=0.0014, drop=None):
        low = lambda theta: C.descend(theta, wide + (drop(theta) if drop else 0.0))
        high = lambda theta: C.descend(theta, 0.002 + (drop(theta) if drop else 0.0))
        return C.band(self.c, self.t, C.even(1.3, columns), low, high, height if not self.snug else min(height, 0.004), slot, ribs=ribs)

    def straps(self, rim, inner, outer, slot, edge, steps=12, height=0.0015):
        for side in (-1, 1):
            rows, skins = [], []
            for i in range(steps + 1):
                q = i / steps
                a, b = inner(q), outer(q)
                row, line_ = [], []
                for f, up in ((0.0, -0.004), (0.02, height + 0.003), (0.13, height + 0.003), (0.14, height), (0.5, height), (0.86, height), (0.87, height + 0.003), (0.98, height + 0.003), (1.0, -0.004)):
                    x = C.lerp(a, b, f)
                    low = [rim(C.shoulder_theta(x, 1.23) if front else math.pi - C.shoulder_theta(x, 1.23)) - 0.012 for front in (True, False)]
                    p, w = C.over_shoulder(self.t, x, q, low[0], low[1], side, up)
                    row.append(p)
                    line_.append(w)
                rows.append(row)
                skins.append(line_)
            self.c.grid(rows, skins, lambda r, k: edge if k in (0, 1, 2, 5, 6, 7) else slot, False, C.V(0, 1, 0))

    def pillow(self, where, u, v, x, y, long_, wide, spin, lift, slot, sides=8):
        if self.snug: lift *= 0.62
        c, s = math.cos(math.radians(spin)), math.sin(math.radians(spin))
        put = lambda a, b, e: self.add(*self.spot(where, u, v, x + a * c + b * s, y + b * c - a * s, e))
        ring = [put(wide * math.sin(tau * k / sides), long_ * math.cos(tau * k / sides), -0.0012) for k in range(sides)]
        top = put(0, 0, lift)
        n = self.out(where, u, v)
        for k in range(sides): self.tri(ring[k], ring[(k + 1) % sides], top, slot, n)

    def take(self):
        base = len(self.points)
        self.points += [np.asarray(p, float) for p in self.c.p]
        self.skins += [weights(w) for w in self.c.w]
        self.faces += [(a + base, b + base, c + base, s) for (a, b, c), s in zip(self.c.f, self.c.s)]
        self.c = Top.__new__(Top)

    def cut(self, label, *fields): self.marks.append((label, fields, None))
    def paint(self, label, choose): self.marks.append((label, (), choose))

    def press(self):
        p = np.array(self.points)
        spots, normals = body_cloud()
        far, near = cKDTree(spots).query(p)
        lift = np.einsum('ij,ij->i', p - spots[near], normals[near])
        keep = (lift > 0.0055) & (lift > far * 0.6)
        rate = np.where((p[:, 1] > 1.32) & (np.abs(p[:, 0]) < 0.25), 0.62, 0.34)
        kept = np.where(keep, 0.0055 + (lift - 0.0055) * rate, lift)
        tucked = (lift > 0.0004) & (lift > far * 0.6) & (np.abs(p[:, 0]) < 0.262) & (p[:, 1] < 1.03) & (self.hem < 0.95)
        slim = np.minimum(kept * 0.3, 0.0022 + kept * 0.04)
        kept = np.where(tucked, mix(slim, kept, smooth(0.985, 1.03, p[:, 1])), kept)
        move = (lift - kept)[:, None] * normals[near]
        self.points = list(p - move)

    def mesh(self):
        self.take()
        if self.snug: self.press()
        m = self.finish()
        for label, fields, choose in self.marks:
            for field in fields: m = split(m, label, field)
            if choose:
                centers = m['p'][m['t']].mean(1)
                m['s'] = [(choose(c) or s) if s.endswith(label) else s for c, s in zip(centers, m['s'])]
        m['s'] = [plain(s) for s in m['s']]
        return separate(m)


clouds = []


def body_cloud():
    if clouds: return clouds[0]
    spots, normals = [], []
    for y in np.arange(0.75, 1.391, 0.004):
        for a in np.arange(0, tau, 0.03):
            spots.append(C.seat(C.around(y, a)))
            normals.append(C.outward(min(1.388, y), a))
    limb = C.Limb(1, 'arm')
    for s in np.arange(0.02, full + 0.05, 0.004):
        for a in np.arange(0, tau, 0.08):
            p, n = limb.point(s, a), limb.normal(s, a)
            spots += [p, p * (-1, 1, 1)]
            normals += [n, n * (-1, 1, 1)]
    clouds.append((np.array(spots), np.array(normals)))
    return clouds[0]


def split(m, label, field):
    p, n, w = list(m['p']), list(m['n']), list(m['w'])
    tris, names = [], []
    seen, made = {}, {}

    def value(k):
        if k not in seen:
            f = float(field(p[k]))
            seen[k] = f if abs(f) > 4e-5 else 0.0
        return seen[k]

    def between(a, b):
        key = (min(a, b), max(a, b))
        if key not in made:
            a, b = key
            fa, fb = value(a), value(b)
            lo, hi, at = 0.0, 1.0, fa / (fa - fb)
            for _ in range(5):
                f = float(field(p[a] + (p[b] - p[a]) * at))
                if (f > 0) == (fa > 0): lo, fa = at, f
                else: hi, fb = at, f
                if abs(fa - fb) < 1e-9: break
                at = lo + (hi - lo) * min(0.95, max(0.05, fa / (fa - fb)))
            made[key] = len(p)
            p.append(p[a] + (p[b] - p[a]) * at)
            n.append(unit(n[a] + (n[b] - n[a]) * at))
            w.append(w[a] + (w[b] - w[a]) * at)
            seen[made[key]] = 0.0
        return made[key]

    for tri, name in zip(m['t'], m['s']):
        tri = [int(k) for k in tri]
        signs = [np.sign(value(k)) for k in tri] if name.endswith(label) else [1]
        if min(signs) >= 0 or max(signs) <= 0:
            tris.append(tri)
            names.append(name)
            continue
        ring = []
        for a, b in zip(tri, tri[1:] + tri[:1]):
            ring.append(a)
            if value(a) * value(b) < 0: ring.append(between(a, b))
        for way in (1, -1):
            part = [k for k in ring if seen[k] * way >= 0]
            for i in range(1, len(part) - 1):
                tris.append([part[0], part[i], part[i + 1]])
                names.append(name)
    return dict(p=np.array(p), n=np.array(n), w=np.array(w), t=np.array(tris), s=names)


def separate(m):
    table, order, tris = {}, [], []
    for tri, name in zip(m['t'], m['s']):
        row = []
        for k in tri:
            key = (int(k), name)
            if key not in table:
                table[key] = len(order)
                order.append(int(k))
            row.append(table[key])
        tris.append(row)
    w = m['w'][order]
    low = np.argsort(-w, 1)[:, 4:]
    np.put_along_axis(w, low, 0, 1)
    return dict(p=m['p'][order], n=m['n'][order], w=w / w.sum(1, keepdims=True), t=np.array(tris), s=list(m['s']))


def arm_at(p):
    p = np.array((abs(p[0]), p[1], p[2]))
    if p[1] < 1.16: return arm_steps[5] + 1.166 - p[1]
    low, high = -0.05, arm_steps[6]
    limb = C.Limb(1, 'arm')
    for _ in range(16):
        s = (low + high) / 2
        c, axis = limb.frame(s)[:2]
        if (p - c) @ axis > 0: low = s
        else: high = s
    return (low + high) / 2


def arm_angle(p):
    c = C.Limb(1, 'arm').frame(arm_at(p))[0]
    return math.degrees(math.atan2(abs(p[0]) - c[0], p[2] - c[2]))


def to_view(p, side, low):
    c, _, w, d, _ = arm_station(side, arm_row(p[1]))
    x, z = p[0] - c[0], p[2] - c[2]
    size = math.hypot(x, z)
    r = (abs(x / w) ** 2.2 + abs(z / d) ** 2.2) ** (-1 / 2.2) * size if size > 1e-6 else 0
    up = p[1] - 0.787
    distance = up * shrink if up < 0.2 else 0.2 * shrink + (up - 0.2) * 1.3
    return view_spot(side, max(low, distance), math.atan2(-side * z, side * x), (size - r) * shrink)


def view_sleeve(m, side, lift, after, high=1.13, low=0.002):
    names = [bone[n + tag(side)] for n in ('Arm', 'Forearm', 'Hand')]
    out = Traje()
    out.crease = 52
    welded = {}
    share = m['w'][:, names].sum(1)
    good = (m['p'][:, 0] * side > 0.15) & (m['p'][:, 1] > 0.735) & (m['p'][:, 1] < high) & (share > (0.96 if high < 1.14 else 0.8))
    for tri, name in zip(m['t'], m['s']):
        if not good[tri].all(): continue
        row = []
        for k in tri:
            key = tuple(np.round(m['p'][k], 5))
            if key not in welded: welded[key] = out.add(to_view(m['p'][k], side, low), 'Rig')
            row.append(welded[key])
        out.faces.append((*row, name))
    along = view_elbow * (side, 1, 1)
    reach = min(0.29 if high < 1.14 else 0.36, max((out.points[k] - view_wrist * (side, 1, 1)) @ along for k in welded.values()))
    if high > 1.14: reach -= 0.045
    before = None
    count = 5 if callable(after) else 2
    marks = [reach - 0.014] + [reach + 0.02 + k * (0.455 - reach - 0.02) / count for k in range(count + 1)]
    for i, distance in enumerate(marks):
        ring = [out.add(view_spot(side, distance, tau * k / 14, lift * shrink * (0.86 if i == 0 else 1) + 0.0015), 'Rig') for k in range(14)]
        if before: out.bridge(before, ring, after(i - 1) if callable(after) else after)
        before = ring
    mesh = out.finish()
    mesh['w'] = np.tile(one('Rig'), (len(mesh['p']), 1))
    return mesh


def tinted(color):
    c = np.array(color, float) / 255
    light = c @ (0.299, 0.587, 0.114)
    if light > 0.78: trim, dark = mix(c, np.array((0.62, 0.67, 0.78)), 0.32), mix(c * 0.72, np.array((0.5, 0.54, 0.66)), 0.3)
    else: trim, dark = c + (1 - c) * (0.2 if light < 0.24 else 0.26), c * (0.52 if light < 0.24 else 0.66)
    return {16: tuple(color), 17: tuple(int(q * 255) for q in trim), 18: tuple(int(q * 255) for q in dark)}


def from_library(name, variant, tints):
    m = library[name, variant]
    colors = [tints.get(s) or tone(s) if not isinstance(s, str) else skin_tone for s in (slot_of(m['uv'][t].mean(0)) for t in m['t'])]
    return dict(p=m['p'], n=m['n'], w=m['w'], t=m['t'], c=np.array(colors, float), tag=name)


def painted(mesh, color):
    tints = tinted(color)
    return dict(p=mesh['p'], n=mesh['n'], w=mesh['w'], t=mesh['t'], c=np.array([tints.get(slot_names[s]) or tone(s) for s in mesh['s']], float), tag='Camisa')
