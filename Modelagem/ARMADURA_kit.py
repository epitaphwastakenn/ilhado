import os, re
from CORPO_corte import *
import CORPO_kit as K
import CORPO_calcas as calcas
import CORPO_camisas as camisas
import CORPO_mangas as mangas
from CORPO_coletes import panel, strap, Lifted


def read_slots():
    folder = os.path.join(K.scripts, 'Player')
    for name in ('CharacterLookOutfits.cs', 'CharacterLookHeadgear.cs', 'CharacterLookPieces.cs', 'CharacterLookArmor.cs'):
        text = open(os.path.join(folder, name), encoding='utf8').read()
        for key, value in re.findall(r'public const int (\w+) = (\d+);', text): K.slots[key] = int(value)
        for key, value in re.findall(r'public const int (\w+) = firstOutfit \+ (\d+);', text): K.slots[key] = 128 + int(value)


read_slots()


def table(**tints):
    colors = K.fill_slots(**tints)
    folder = os.path.join(K.scripts, 'Player')
    for name, places in (('CharacterLookOutfits.cs', range(128, 160)), ('CharacterLookHeadgear.cs', range(114, 128)), ('CharacterLookArmor.cs', (12, 13, 14, 15, 61, 62, 63))):
        text = open(os.path.join(folder, name), encoding='utf8').read()
        for i, value in zip(places, re.findall(r'new Color32\((\d+), (\d+), (\d+)', text)): colors[i] = [int(v) for v in value]
    return colors


class Helm:
    def __init__(self, knots, grow=None):
        self.knots, self.grower = knots, grow or (lambda theta, y: 0.0)

    def at(self, y):
        k = self.knots
        y = min(max(y, k[0][0]), k[-1][0])
        for a, b in zip(k, k[1:]):
            if y <= b[0]:
                t = (y - a[0]) / (b[0] - a[0])
                return [lerp(p, q, t) for p, q in zip(a, b)]
        return k[-1]

    def raw(self, theta, y):
        _, w, front_, back_, sq = self.at(y)
        g = self.grower(theta, y)
        c = math.cos(theta)
        return V((w + g) * sup(math.sin(theta), sq), y, ((front_ if c > 0 else back_) + g) * sup(c, sq))

    def normal(self, theta, y):
        a = self.raw(theta + 0.04, y) - self.raw(theta - 0.04, y)
        b = self.raw(theta, min(self.knots[-1][0], y + 0.008)) - self.raw(theta, y - 0.008)
        n = unit(np.cross(b, a))
        p = self.raw(theta, y)
        return n if n @ V(p[0], (y - 1.6) * 0.6, p[2]) > 0 else -n

    def point(self, theta, y, extra=0.0): return self.raw(theta, y) + self.normal(theta, y) * extra
    def skin(self, theta, y): return {HEAD: 1.0}

    def locate(self, theta, y, du, dv):
        _, w, front_, back_, _ = self.at(y)
        return theta + du / ((w + front_) * 0.5), y + dv

    def dome(self, c, levels, sides, slot, turn=0.0):
        thetas = [k * tau / sides + turn for k in range(sides)]
        ids = [[c.add(self.raw(a, y), {HEAD: 1.0}) for a in thetas] for y in levels]
        c.weave(ids, slot, True, lambda p: V(p[0], (p[1] - 1.6) * 0.5, p[2]))
        apex = c.add(V(0, self.knots[-1][0] + 0.004, -0.004), {HEAD: 1.0})
        for k in range(sides): c.tri(ids[-1][k], ids[-1][(k + 1) % sides], apex, slot(len(levels) - 1, k) if callable(slot) else slot, V(0, 1, 0))
        rim = [c.add(self.raw(a, levels[0]) * V(0.86, 1, 0.86) + V(0, 0.012, 0), {HEAD: 1.0}) for a in thetas]
        c.weave([ids[0], rim], 'black', True, V(0, -1, 0))
        return ids


def plate(c, surface, uv, slot, lift=0.0, depth=0.01, rim=None, edge=0.0035, under=None, skin=None):
    rows, cols = len(uv), len(uv[0])
    up = lift if callable(lift) else (lambda u, v, r, k: lift)
    ids = []
    for r, row in enumerate(uv):
        ids.append([c.add(surface.point(u, v, up(u, v, r, k) - (edge if r in (0, rows - 1) or k in (0, cols - 1) else 0.0)), skin or surface.skin(u, v)) for k, (u, v) in enumerate(row)])
    middle = uv[rows // 2][cols // 2]
    origin = surface.point(*middle, -0.09)
    c.weave(ids, slot, False, lambda p: p - origin)
    loop = [(0, k) for k in range(cols)] + [(r, cols - 1) for r in range(1, rows)] + [(rows - 1, k) for k in range(cols - 2, -1, -1)] + [(r, 0) for r in range(rows - 2, 0, -1)]
    outer = [ids[r][k] for r, k in loop]
    inner = [c.add(surface.point(*uv[r][k], up(*uv[r][k], r, k) - depth), c.w[ids[r][k]]) for r, k in loop]
    core = sum(c.p[i] for i in outer) / len(outer)
    c.weave([outer, inner], rim or slot, True, lambda p: p - core)
    if under:
        low = [[c.add(surface.point(u, v, up(u, v, r, k) - depth), c.w[ids[r][k]]) for k, (u, v) in enumerate(row)] for r, row in enumerate(uv)]
        c.weave(low, under, False, lambda p: origin - p)
    return ids


def edging(c, surface, uv, slot, lift, width=0.005, height=0.004, sides='bt'):
    lines = {'b': uv[0], 't': uv[-1], 'l': [row[0] for row in uv], 'r': [row[-1] for row in uv]}
    for s in sides: seam(c, Lifted(surface, lift - 0.0015), lines[s], width, height, slot, True)


def arcs_uv(low, high, rows, half, cols, middle=0.0, bow=0.0):
    out = []
    for r in range(rows):
        f = r / (rows - 1)
        h = half(f) if callable(half) else half
        out.append([(middle + q * h, lerp(low, high, f) + bow * q * q) for q in spread(-1, 1, cols)])
    return out


def torso_uv(low, high, rows, half, cols, behind=False, bow=0.0, aside=0.0):
    out = []
    for r in range(rows):
        f = r / (rows - 1)
        h = half(f) if callable(half) else half
        row = []
        for q in spread(-1, 1, cols):
            y = lerp(low, high, f) + bow * q * q
            theta = theta_of(min(1.33, max(0.75, y)), aside + q * h)
            row.append((math.pi - theta if behind else theta, y))
        out.append(row)
    return out


def shard(c, base, way, length, radius, skin, low, high, tip=None, sides=6, twist=0.3, split=0.42, foot=0.7, flat=1.0):
    way = unit(way)
    a = unit(np.cross(way, V(0.2, 0.3, 1) if abs(way[2]) < 0.85 else V(1, 0, 0)))
    b = np.cross(way, a)
    away = lambda p: p - base - way * float((p - base) @ way)
    rings = []
    for t, r in ((0.0, foot), (split, 1.0), (0.74, 0.8)):
        rings.append([c.add(base + way * length * t + (a * math.cos(k * tau / sides + twist) + b * math.sin(k * tau / sides + twist) * flat) * radius * r * (1 + 0.12 * (k % 2)), skin) for k in range(sides)])
    c.weave(rings[:2], low, True, away)
    c.weave(rings[1:], high, True, away)
    top = c.add(base + way * length + a * radius * 0.2, skin)
    for k in range(sides): c.tri(rings[-1][k], rings[-1][(k + 1) % sides], top, tip or high, way + unit(away(c.p[rings[-1][k]])))
    end = c.add(base - way * radius * 0.6, skin)
    for k in range(sides): c.tri(rings[0][k], rings[0][(k + 1) % sides], end, low, -way)


def feather(c, points, widths, slot, skin, thick=0.012, aside=V(1, 0, 0)):
    rows = []
    for i, p in enumerate(points):
        t = unit(points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)])
        n = unit(np.cross(aside, t))
        w = widths[i]
        fat = thick * min(1, w / 0.02)
        rows.append([c.add(p + n * w, skin), c.add(p + aside * fat, skin), c.add(p - n * w, skin), c.add(p - aside * fat, skin)])
    for r in range(len(rows) - 1):
        for k in range(4):
            q = [rows[r][k], rows[r][(k + 1) % 4], rows[r + 1][(k + 1) % 4], rows[r + 1][k]]
            c.quad(*q, slot, sum(c.p[i] for i in q) / 4 - (points[r] + points[r + 1]) / 2)
    d = unit(points[-1] - points[-2])
    c.cap(rows[-1], points[-1] + d * 0.012, slot, d)


def paste(c, surface, u, v, outline, height, slot, core=None):
    skin = surface.skin(u, v)
    ring = [c.add(surface.point(*surface.locate(u, v, x, y), height), skin) for x, y in outline]
    low = [c.add(surface.point(*surface.locate(u, v, x, y), height - 0.006), skin) for x, y in outline]
    middle = core or (sum(x for x, _ in outline) / len(outline), sum(y for _, y in outline) / len(outline))
    apex = c.add(surface.point(*surface.locate(u, v, *middle), height + 0.0035), skin)
    n = surface.normal(u, v)
    origin = surface.point(u, v, height)
    for k in range(len(ring)): c.tri(ring[k], ring[(k + 1) % len(ring)], apex, slot, n)
    c.weave([ring, low], slot, True, lambda p: p - origin)


def lume(c, surface, u, v, s, height, slot):
    paste(c, surface, u, v, [(x * s, y * s) for x, y in ((0, 1.05), (0.32, 0.38), (0.4, -0.05), (0.26, -0.42), (0, -0.58), (-0.26, -0.42), (-0.4, -0.05), (-0.32, 0.38))], height, slot)
    for i in (-1, 1): paste(c, surface, u, v, [(x * i * s, y * s) for x, y in ((0.56, 0.75), (0.86, 0.2), (0.62, -0.35), (0.72, 0.2))], height, slot, core=(0.77 * i * s, 0.2 * s))


tops = [(-0.03, 0.155), (0.03, 0.154), (0.06, 0.154), (0.09, 0.146), (0.12, 0.104), (0.15, 0.081), (0.18, 0.062), (0.21, 0.05), (0.236, 0.038)]
wide = [(-0.03, 0.088), (0.06, 0.092), (0.12, 0.098), (0.15, 0.096), (0.18, 0.089), (0.21, 0.077), (0.236, 0.045)]


def foot_skin(z): return mix({bone('foot', 1): 1.0}, {bone('toes', 1): 1.0}, smooth(0.115, 0.16, z))


def lame(c, z0, z1, slot, rim, grow=0.009, cols=11, rise=0.004, peak=0.0):
    rows = []
    for z, g in ((z0, grow - 0.004), (lerp(z0, z1, 0.5), grow + rise * 0.5), (z1, grow + rise), (z1 + 0.0015, grow - 0.008)):
        h, w = line(tops, z) + g, line(wide, z) + g
        row = []
        for k in range(cols):
            a = math.pi * k / (cols - 1)
            ridge = peak * max(0.0, 1 - abs(a - math.pi / 2) / 0.5)
            row.append(c.add(V(0.135 + w * sup(math.cos(a), 2.6), 0.014 + (h - 0.014 + ridge) * sup(math.sin(a), 2.6), z), foot_skin(z)))
        rows.append(row)
    c.weave(rows[:3], slot, False, lambda p: V(p[0] - 0.135, p[1], 0.0))
    c.weave(rows[2:], rim, False, V(0, 0, 1))


def toe(c, z0, z1, slot, grow=0.009, cols=11, peak=0.0, beak=0.0):
    rows = []
    for f in (0.0, 0.35, 0.65, 0.87, 1.0):
        z = lerp(z0, z1, f)
        curl = math.sqrt(max(0.0, 1 - f ** 2.4))
        h, w = (line(tops, min(0.215, z)) + grow - 0.014) * (0.35 + 0.65 * curl), (line(wide, min(0.2, z)) + grow) * (0.12 + 0.88 * curl)
        row = []
        for k in range(cols):
            a = math.pi * k / (cols - 1)
            ridge = peak * max(0.0, 1 - abs(a - math.pi / 2) / 0.5) * curl
            row.append(c.add(V(0.135 + w * sup(math.cos(a), 2.6), 0.014 + (h + ridge) * sup(math.sin(a), 2.6), z + beak * f * f), foot_skin(z)))
        rows.append(row)
    c.weave(rows, slot, False, lambda p: V(p[0] - 0.135, p[1], (p[2] - z0) * 2))
    middle = c.add(V(0.135, 0.02, z1 + beak + 0.004), foot_skin(z1))
    for k in range(cols - 1): c.tri(rows[-1][k], rows[-1][k + 1], middle, slot, V(0, 0.2, 1))


def boot(tones):
    _, pieces = K.read_library()
    m = K.piece_mesh(pieces[49, 3])
    slot = np.rint((m.uv[:, 1] * 768 - 388) / 8).astype(int) * 16 + np.rint((m.uv[:, 0] * 1024 - 900) / 8).astype(int)
    for a, b in tones.items(): m.uv[slot == K.slots[a]] = K.palette_uv(K.slots[b])
    return m


def join(*meshes):
    p, n, uv, w, t, at = [], [], [], [], [], 0
    for m in meshes:
        p.append(m.p)
        n.append(m.n)
        uv.append(m.uv)
        w += list(m.w)
        t.append(m.tris + at)
        at += len(m.p)
    return K.Mesh(np.concatenate(p), np.concatenate(n), np.concatenate(uv), w, np.concatenate(t))


def arm_plate(c, tube_, middle, half, s0, s1, rows, cols, slot, lift, rim=None, depth=0.012, under='gearDarker', bow=0.0):
    uv = arcs_uv(s0, s1, rows, half, cols, middle, bow)
    ids = plate(c, tube_, uv, slot, lift, depth, rim, under=under)
    return uv
