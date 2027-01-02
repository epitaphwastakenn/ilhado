import sys
from PESCA_peixes import *


def silver(back, side, belly, flank=None):
    return [(-1, belly), (-0.55, belly), (-0.12, side), (0.3, flank or side), (0.62, back), (1, back)]


def spots(f, color, t, u, tone, count, r, seed, zone, ring=None):
    rng = np.random.default_rng(seed)
    x, y, placed = f.px, f.py, []
    for _ in range(4000):
        if len(placed) >= count: break
        a, b = rng.uniform(zone[0], zone[1]), rng.uniform(zone[2], zone[3])
        c = np.array([float(a * f.body * f.scale + 10), high / 2 - b * float(f.up(a) if b > 0 else f.low(a)) * f.scale])
        if any(np.hypot(*(c - q[:2])) < r * 2.7 for q in placed): continue
        placed.append((c[0], c[1], r * rng.uniform(0.65, 1.15)))
    for cx, cy, s in placed:
        d = np.hypot(x - cx, (y - cy) * 1.15)
        if ring: color = blend(color, ring, smooth(s * 1.9, s * 1.5, d) * 0.7)
        color = blend(color, tone, smooth(s * 1.08, s * 0.82, d) * 0.92)
    return color


def bars(f, color, t, u, tone, places, low=-0.35, force=0.85, wave=0.012):
    wobble = noise((high, wide), 16, f.seed + 5) * wave * 2
    for at, half in places:
        d = np.abs(t + wobble + 0.03 * (u - 0.3) ** 2 - at)
        color = blend(color, tone, smooth(half, half * 0.55, d) * smooth(low - 0.12, low + 0.2, u) * force)
    return color


def paint_sardinha(f, t, u, z):
    c = ramp(u, [(-1, 'f4f6f4'), (-0.4, 'e6ecee'), (0.1, 'c4d2da'), (0.36, '8fb4c4'), (0.5, '2f7f96'), (0.72, '1d4f6b'), (1, '143a52')])
    c = f.scales(c, 13, 0.24)
    c = blend(c, 'e9cf7a', smooth(0.1, 0.02, np.abs(u - 0.36)) * smooth(0.24, 0.3, t) * 0.45)
    for i in range(7): c = blend(c, '1c2a36', smooth(9, 6, np.hypot(f.px - (0.29 + i * 0.075) * f.body * f.scale - 10, f.py - (high / 2 - 0.02 * f.scale))) * 0.72)
    return f.shade(f.head(c, t, u, 0.235, (-0.01, 0.12, 0.07, -0.28), face='dfe6e4'), t, u)


def paint_pargo(f, t, u, z):
    c = ramp(u, [(-1, 'fbe6dc'), (-0.5, 'f6cdbf'), (0, 'ee9a8c'), (0.45, 'dc5a52'), (0.8, 'b8343a'), (1, '92262f')])
    c = f.scales(c, 15, 0.2, light=0.8)
    c = spots(f, c, t, u, '6fb6d8', 16, 4.2, 3, (0.3, 0.8, 0.1, 0.7))
    return f.shade(f.head(c, t, u, 0.27, (0.0, -0.2, 0.085, -0.42), face='e4746a', lip='f0a898'), t, u)


def paint_tilapia(f, t, u, z):
    c = ramp(u, [(-1, 'ece6cc'), (-0.55, 'd6cfa6'), (0, 'a8a87c'), (0.5, '74805e'), (1, '46543f')])
    c = bars(f, c, t, u, '3b4a3c', [(0.32 + i * 0.105, 0.026) for i in range(6)], -0.6, 0.5)
    c = f.scales(c, 18, 0.24, light=0.7)
    c = blend(c, '243028', smooth(17, 11, np.hypot(f.px - 0.255 * f.body * f.scale - 10, f.py - high / 2 + 0.02 * f.scale)) * 0.8)
    return f.shade(f.head(c, t, u, 0.25, (0.0, -0.05, 0.05, -0.18), face='8d946c', lip='b9b48c'), t, u)


def paint_truta(f, t, u, z):
    c = ramp(u, [(-1, 'f7f1e2'), (-0.55, 'e9e2c8'), (-0.2, 'd2cfa8'), (0.35, '97a067'), (0.7, '5e7146'), (1, '3c4f35')])
    c = blend(c, 'e0607a', smooth(0.36, 0.08, np.abs(u - 0.02 + 0.05 * np.sin(t * 9))) * smooth(0.1, 0.3, t) * 0.78)
    c = f.scales(c, 9, 0.1)
    c = spots(f, c, t, u, '1f2620', 95, 4.6, 8, (0.1, 0.98, -0.1, 0.95))
    return f.shade(f.head(c, t, u, 0.225, (0.0, -0.1, 0.12, -0.3), face='a8985e'), t, u)


def paint_robalo(f, t, u, z):
    c = ramp(u, [(-1, 'fbf8ee'), (-0.4, 'eceadc'), (0.1, 'cfd2c2'), (0.42, 'a4a888'), (0.7, '7a7c58'), (1, '4e5340')])
    c = f.scales(c, 12, 0.2)
    path = 0.3 - 0.24 * smooth(0.25, 0.75, t)
    c = blend(c, '1b1f1e', smooth(0.085, 0.045, np.abs(u - path)) * smooth(0.2, 0.25, t) * 0.92)
    return f.shade(f.head(c, t, u, 0.265, (-0.02, 0.05, 0.13, -0.3), face='c0b98a'), t, u)


def paint_tucunare(f, t, u, z):
    c = ramp(u, [(-1, 'fbe9a6'), (-0.6, 'f6c84a'), (-0.1, 'e2b030'), (0.3, 'a9a238'), (0.65, '5f7a34'), (1, '30502e')])
    c = blend(c, 'e8662a', smooth(-0.35, -0.7, u) * smooth(0.42, 0.12, t) * 0.8)
    c = bars(f, c, t, u, '17211c', [(0.36, 0.034), (0.54, 0.034), (0.71, 0.03)], -0.25, 0.94, 0.02)
    c = f.scales(c, 13, 0.18)
    c = spots(f, c, t, u, 'e9d25a', 40, 3.4, 4, (0.3, 0.92, 0.15, 0.85))
    d = np.hypot(f.px - 0.955 * f.body * f.scale - 10, f.py - high / 2 + 4)
    c = blend(c, 'f8d44e', smooth(25, 20, d))
    c = blend(c, '101614', smooth(17, 13, d))
    return f.shade(f.head(c, t, u, 0.265, (-0.015, 0.02, 0.12, -0.35), face='b9a838'), t, u)


def paint_salmao(f, t, u, z):
    c = ramp(u, [(-1, 'd9685a'), (-0.6, 'd2483c'), (0, 'cf3327'), (0.6, 'b3241f'), (1, '7e1b1c')])
    c = f.scales(c, 9, 0.14, light=0.9)
    c = blend(c, 'f08a6c', smooth(0.07, 0.0, np.abs(u - 0.1)) * smooth(0.3, 0.4, t) * 0.4)
    green = ramp(u, [(-1, 'cfd0b4'), (-0.4, '9aa885'), (0.2, '61805c'), (1, '2f5240')])
    k = smooth(0.285, 0.225, t + 0.05 * u * u + noise((high, wide), 12, 5) * 0.012)
    c = c + (green - c) * k[..., None]
    c = spots(f, c, t, u, '3c1416', 26, 3.6, 12, (0.32, 0.95, 0.45, 0.92))
    return f.shade(f.head(c, t, u, 0.245, (-0.01, -0.02, 0.15, -0.3), lip='d8d6bc'), t, u)


def paint_baiacu(f, t, u, z):
    c = ramp(u, [(-1, 'fdfaf0'), (-0.25, 'f8efd4'), (-0.02, 'eac670'), (0.3, 'c08a3c'), (0.7, '855528'), (1, '5a3a20')])
    rough = noise((high, wide), 7, 31)
    c = blend(c, '4a2c18', smooth(0.12, 0.3, rough) * smooth(-0.02, 0.22, u) * 0.8)
    c = blend(c, 'f3d488', smooth(0.2, 0.36, -rough) * smooth(0.02, 0.25, u) * 0.6)
    c = blend(c, '3c2415', smooth(26, 18, np.hypot(f.px - 0.3 * f.body * f.scale - 10, f.py - high / 2 + 0.03 * f.scale)) * 0.7)
    c = blend(c, 'e39b8c', smooth(0.052, 0.03, t) * smooth(0.95, 0.6, np.abs(u)) * 0.8)
    return f.shade(f.head(c, t, u, 0.24, (-0.01, -0.05, 0.035, -0.06), lip='f6cdb8'), t, u, 0.06)


def paint_atum(f, t, u, z):
    wobble = u + noise((high, wide), 22, 2) * 0.12
    c = ramp(wobble, [(-1, 'f2f4f4'), (-0.35, 'dde4e8'), (0.05, 'b7c5cf'), (0.24, '7f9ab0'), (0.36, '2b557e'), (0.6, '16345c'), (1, '0d213f')])
    c = blend(c, 'ffffff', smooth(0.3, 0.8, np.sin(t * 95 + u * 3)) * smooth(-0.1, -0.35, u) * smooth(0.35, 0.45, t) * 0.3)
    c = blend(c, 'f0c23c', smooth(0.05, 0.0, np.abs(u - 0.26)) * smooth(0.2, 0.3, t) * smooth(0.95, 0.8, t) * 0.6)
    c = blend(c, '2c4a68', smooth(0.09, 0.05, np.abs(u)) * smooth(0.84, 0.9, t) * 0.8)
    c = f.scales(c, 10, 0.05)
    return f.shade(f.head(c, t, u, 0.265, (-0.005, 0.0, 0.1, -0.28), face='6d8598'), t, u)


def paint_bagre(f, t, u, z):
    c = ramp(u, [(-1, 'f8ece4'), (-0.4, 'f0d8d0'), (0.2, 'e2b6b0'), (0.7, 'c68d90'), (1, 'a26f7a')])
    veins = np.abs(noise((high, wide), 10, 44))
    c = blend(c, 'b24a62', smooth(0.05, 0.0, veins) * smooth(1.0, 0.2, t) * 0.3)
    c = blend(c, 'cf7f86', smooth(0.05, 0.0, np.abs(u - 0.08)) * smooth(0.26, 0.34, t) * 0.5)
    c = blend(c, 'd99ca0', smooth(16, 6, np.hypot(f.px - 0.13 * f.body * f.scale - 10, f.py - high / 2 + 0.03 * f.scale)) * 0.6)
    return f.shade(f.head(c, t, u, 0.265, (-0.02, -0.05, 0.09, -0.12), lip='d8959a'), t, u)


lume_dots = [(0.27 + i * 0.075, 0.14 + 0.05 * math.sin(i * 0.8)) for i in range(9)] + [(0.3 + i * 0.09, -0.52) for i in range(7)] + [(0.1, -0.42), (0.16, -0.5), (0.2, 0.05)]


def lume_light(f, t, u, z):
    out = np.zeros(t.shape)
    for a, b in lume_dots:
        c = (a * f.body * f.scale + 10, high / 2 - b * float(f.up(a) if b > 0 else f.low(a)) * f.scale)
        d = np.hypot(f.px - c[0], f.py - c[1])
        out = np.maximum(out, smooth(11, 6, d) + 0.3 * smooth(26, 8, d))
    return out * ((t > 0) & (t < 1) & (np.abs(u) < 1.2))


def paint_lume(f, t, u, z):
    c = ramp(u, [(-1, '2c6a94'), (-0.5, '1c4474'), (0, '142a56'), (0.5, '0e1a3a'), (1, '080e22')])
    c = blend(c, '3a86b8', smooth(0.1, 0.3, noise((high, wide), 11, 9)) * 0.3)
    c = f.scales(c, 14, 0.3, light=1.0)
    c = f.shade(f.head(c, t, u, 0.27, (-0.01, 0.1, 0.17, -0.3), dark='04070f', lip='2f7cae'), t, u, -0.1)
    return blend(c, '9ffcff', np.clip(lume_light(f, t, u, z), 0, 1))


def paint_ouro(f, t, u, z):
    c = ramp(u, [(-1, 'fff3b8'), (-0.5, 'ffdf6a'), (0, 'fbbf2c'), (0.5, 'e8981a'), (1, 'b86a10')])
    c = f.scales(c, 20, 0.34, light=0.9)
    c = blend(c, 'fffbe0', smooth(0.24, 0.42, noise((high, wide), 13, 71)) * 0.35)
    return f.shade(f.head(c, t, u, 0.25, (0.0, -0.05, 0.055, -0.22), dark='8a4a08', face='ffd25a', lip='ffe9a0'), t, u, 0.05, 0.08)


def lure(f):
    glow = np.array([wide - patch / 2, 3.5 * patch])
    dark = np.array([0.5 * f.body * f.scale + 10, high / 2 - float(f.up(0.5)) * 0.6 * f.scale])
    x, z = float(f.x(0.15)), float(f.up(0.15))
    path = [(x, 0, z * 0.85), (x + 0.03, 0, z + 0.07), (x + 0.1, 0, z + 0.115), (x + 0.18, 0, z + 0.085), (x + 0.215, 0, z + 0.02)]
    f.tube(path, [0.011, 0.0085, 0.007, 0.006, 0.006], dark)
    c = np.array(path[-1])
    points, uvs, faces, n = [], [], [], 10
    rings = [(-0.9, 0.4), (-0.35, 0.95), (0.35, 0.95), (0.9, 0.4)]
    for h, r in rings:
        for k in range(n): points.append(c + np.array((math.cos(tau * k / n) * r, math.sin(tau * k / n) * r, h - 0.6)) * 0.03), uvs.append(glow)
    for i in range(3):
        for k in range(n): faces.append((i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k))
    faces += [tuple(reversed(range(n))), tuple(range(3 * n, 4 * n))]
    f.mesh.closed(points, uvs, faces, 'isca')
    f.lamp = True


def whiskers(f):
    spot = np.array([0.35 * f.body * f.scale + 10, high / 2 - float(f.up(0.35)) * 0.55 * f.scale])
    for s in (1, -1):
        for t, v, reach, sweep, r in ((0.02, 0.35, 0.2, 0.28, 0.0075), (0.045, -0.55, 0.12, 0.16, 0.006), (0.075, -0.8, 0.09, 0.12, 0.005)):
            z = v * float(f.up(t) if v > 0 else f.low(t))
            y = s * float(f.thick(t)) * 0.8
            x = float(f.x(t))
            path = [(x - 0.01, y * 0.7, z), (x + 0.035, y + s * reach * 0.3, z + v * 0.03), (x + 0.02, y + s * reach * 0.65, z + v * 0.06 - 0.01), (x - sweep * 0.55, y + s * reach * 0.8, z + v * 0.09 - 0.02), (x - sweep, y + s * reach * 0.7, z + v * 0.12 - 0.04)]
            q = np.array(path)
            fine = np.stack([PchipInterpolator(np.arange(5), q[:, i])(np.linspace(0, 4, 11)) for i in range(3)], axis=1)
            f.tube(fine, np.linspace(r, r * 0.25, 11), spot, 6)


def thorns(f):
    spot = np.array([0.5 * f.body * f.scale + 10, high / 2 + float(f.low(0.5)) * 0.8 * f.scale])
    count = 0
    for i, t in enumerate(np.linspace(0.16, 0.8, 9)):
        n = 11
        for k in range(n):
            a = tau * (k + 0.5 * (i % 2)) / n
            u, l, w = float(f.up(t)), float(f.low(t)), float(f.thick(t))
            h = u if math.sin(a) > 0 else l
            p = np.array((float(f.x(t)), w * math.cos(a), h * math.sin(a)))
            slope = (float(f.thick(t + 0.03)) - float(f.thick(t - 0.03))) / (0.06 * f.body)
            m = np.array((slope * 0.8, math.cos(a) / max(w, 0.01), math.sin(a) / max(h, 0.01)))
            m[1:] /= np.linalg.norm(m[1:])
            m /= np.linalg.norm(m)
            if t < 0.3 and abs(math.sin(a) - 0.42) < 0.3: continue
            f.spike(p, m, 0.011, 0.05, spot)
            count += 1


def finlets(f):
    spot = np.array([0.6 * f.body * f.scale + 10, high / 2 - float(f.up(0.6)) * 0.26 * f.scale])
    for i in range(7):
        t = 0.655 + i * 0.043
        for s in (1, -1):
            z = float(f.up(t) if s > 0 else f.low(t)) * s
            x, size = float(f.x(t)), 0.03 - i * 0.0022
            points = [(x, 0.005, z * 0.86), (x, -0.005, z * 0.86), (x - size * 0.8, 0, z * 0.86), (x - size * 1.15, 0, z + s * size * 0.85)]
            f.mesh.closed(points, [spot] * 4, [(0, 1, 2), (0, 3, 1), (1, 3, 2), (2, 3, 0)], 'aletinha')
    keel = np.array([0.95 * f.body * f.scale + 10, high / 2])
    for s in (1, -1):
        w = float(f.thick(0.93))
        x = float(f.x(0.93))
        points = [(x + 0.05, 0, 0), (x - 0.045, 0, 0), (x, s * (w + 0.02), 0), (x, 0, 0.006), (x, 0, -0.006)]
        f.mesh.closed(points, [keel] * 5, [(0, 3, 2), (3, 1, 2), (1, 4, 2), (4, 0, 2), (0, 4, 3), (1, 3, 4)], 'quilha')


def crown(f):
    gold = np.array([wide - patch / 2 - 22, 3.5 * patch])
    red = np.array([wide - patch / 2 + 22, 3.5 * patch])
    t = 0.175
    z, w = float(f.up(t)), 0.034
    c = np.array((float(f.x(t)), 0, z * 0.93))
    n, points, uvs, faces = 10, [], [], []
    for r, h in ((w, 0), (w * 1.12, 0.026), (w * 0.86, 0.026), (w * 0.8, 0.004)):
        for k in range(n):
            tip = 0.028 if (h > 0.02 and k % 2 == 0) else 0
            points.append(c + np.array((math.cos(tau * k / n) * r, math.sin(tau * k / n) * r, h + tip))), uvs.append(gold)
    for i in range(4):
        for k in range(n): faces.append((i * n + k, i * n + (k + 1) % n, (i + 1) % 4 * n + (k + 1) % n, (i + 1) % 4 * n + k))
    f.mesh.closed(points, uvs, faces, 'coroa')
    for k in range(0, n, 2):
        q = c + np.array((math.cos(tau * k / n) * w * 1.12, math.sin(tau * k / n) * w * 1.12, 0.017))
        way = np.array((math.cos(tau * k / n), math.sin(tau * k / n), 0))
        f.spike(q, way, 0.0065, 0.006, red, 6)
    f.jewel = True


def silver_fin(tone, tip, rays=14, **more): return dict(base=tone, tip=tip, rays=rays, **more)


def species():
    out = []
    add = lambda *a, **k: out.append(Fish(*a, **k))
    add('sardinha', 0.2, [(0, 0.012), (0.05, 0.036), (0.15, 0.062), (0.38, 0.088), (0.6, 0.074), (0.85, 0.036), (1, 0.03)], [(0, 0.012), (0.04, 0.034), (0.15, 0.07), (0.4, 0.108), (0.62, 0.086), (0.86, 0.036), (1, 0.03)], [(0, 0.01), (0.06, 0.028), (0.25, 0.05), (0.5, 0.05), (0.85, 0.02), (1, 0.01)], paint_sardinha, 0.8, (0.095, 0.16, 0.026), ('e8e4d0', '8c8a70'),
        [dict(a=0.42, b=0.58, shape=[(0, 0.04), (0.2, 0.085), (0.6, 0.05), (1, 0.025)], kind=silver_fin('7d98a4', 'c2d2d8', 9)), dict(a=0.76, b=0.9, side=-1, shape=[(0, 0.03), (0.3, 0.04), (1, 0.02)], kind=silver_fin('a9bcc4', 'dfe8ea', 9)), dict(a=0.5, b=0.56, side=-1, shape=[(0, 0.05), (1, 0.03)], n=7, kind=silver_fin('a9bcc4', 'dfe8ea', 5))],
        dict(reach=0.15, span=0.15, notch=0.68, power=1.0, kind=silver_fin('6d8794', '2c3a44', 13)), dict(t=0.27, z=-0.05, long=0.11, tall=0.04, kind=silver_fin('b8c8ce', 'e2eaec', 7)), None, seed=1)
    add('peixe', 0.36, [(0, 0.016), (0.05, 0.062), (0.13, 0.125), (0.3, 0.178), (0.5, 0.152), (0.78, 0.066), (0.9, 0.046), (1, 0.048)], [(0, 0.018), (0.05, 0.058), (0.16, 0.105), (0.34, 0.135), (0.55, 0.118), (0.78, 0.062), (0.9, 0.044), (1, 0.048)], [(0, 0.012), (0.06, 0.036), (0.25, 0.076), (0.5, 0.068), (0.85, 0.026), (1, 0.013)], paint_pargo, 0.79, (0.125, 0.33, 0.034), ('f2c84a', 'a8481c'),
        [dict(a=0.25, b=0.8, shape=[(0, 0.035), (0.12, 0.095), (0.45, 0.075), (0.62, 0.055), (0.78, 0.075), (1, 0.03)], n=21, jag=0.22, lean=0.3, kind=silver_fin('c8464a', 'f2a08e', 10)), dict(a=0.64, b=0.8, side=-1, shape=[(0, 0.05), (0.25, 0.08), (1, 0.03)], n=9, jag=0.15, kind=silver_fin('d8645e', 'f6baa8', 5))],
        dict(reach=0.17, span=0.165, notch=0.5, power=1.3, kind=silver_fin('c8464a', '8f2630', 15)), dict(t=0.29, z=-0.035, long=0.17, tall=0.055, kind=silver_fin('ee9a8c', 'fcd6c8', 8)), dict(t=0.34, z=-0.125, long=0.12, tall=0.04, out=0.18, lean=0.7, kind=silver_fin('e07a70', 'fac4b4', 6)), seed=2)
    add('tilapia', 0.32, [(0, 0.022), (0.05, 0.075), (0.14, 0.15), (0.32, 0.212), (0.55, 0.178), (0.8, 0.078), (0.9, 0.06), (1, 0.062)], [(0, 0.022), (0.05, 0.07), (0.16, 0.13), (0.36, 0.172), (0.58, 0.148), (0.8, 0.072), (0.9, 0.058), (1, 0.062)], [(0, 0.014), (0.06, 0.04), (0.25, 0.08), (0.5, 0.074), (0.85, 0.028), (1, 0.014)], paint_tilapia, 0.8, (0.13, 0.36, 0.031), ('e2b84c', '7a3018'),
        [dict(a=0.24, b=0.86, shape=[(0, 0.04), (0.15, 0.08), (0.6, 0.085), (0.85, 0.12), (1, 0.04)], n=25, jag=0.14, lean=0.35, kind=silver_fin('5f6c50', '9aa078', 12, rim='c8584a', dots=('2c382e', 12, 4))), dict(a=0.62, b=0.84, side=-1, shape=[(0, 0.05), (0.6, 0.11), (1, 0.04)], n=11, kind=silver_fin('7a8262', 'b2b48a', 6, rim='c8584a'))],
        dict(reach=0.17, span=0.13, notch=-0.16, kind=silver_fin('8a8a66', 'c8806a', 12, bars=('c0503e', 4))), dict(t=0.29, z=-0.03, long=0.17, tall=0.055, kind=silver_fin('b0a878', 'd8cfa0', 8)), dict(t=0.35, z=-0.155, long=0.13, tall=0.04, out=0.18, lean=0.7, kind=silver_fin('8a8f6a', 'c8745e', 6)), seed=3)
    add('truta', 0.38, [(0, 0.018), (0.05, 0.05), (0.15, 0.078), (0.38, 0.105), (0.62, 0.088), (0.86, 0.045), (1, 0.05)], [(0, 0.016), (0.05, 0.045), (0.15, 0.075), (0.4, 0.105), (0.62, 0.088), (0.86, 0.042), (1, 0.05)], [(0, 0.014), (0.06, 0.034), (0.25, 0.062), (0.5, 0.062), (0.85, 0.028), (1, 0.013)], paint_truta, 0.82, (0.1, 0.28, 0.024), ('e6c25a', '7a4a18'),
        [dict(a=0.42, b=0.57, shape=[(0, 0.06), (0.2, 0.1), (1, 0.045)], kind=silver_fin('6c7a4a', 'a8a86c', 9, dots=('20281e', 7, 4))), dict(a=0.8, b=0.835, shape=[(0, 0.03), (1, 0.035)], n=5, lean=0.9, kind=silver_fin('77804e', 'c8785a', 3)), dict(a=0.72, b=0.82, side=-1, shape=[(0, 0.075), (1, 0.03)], n=9, kind=silver_fin('c08a5c', 'f0d2a8', 6)), dict(a=0.52, b=0.58, side=-1, shape=[(0, 0.075), (1, 0.035)], n=7, kind=silver_fin('c08a5c', 'f0d2a8', 5))],
        dict(reach=0.13, span=0.12, notch=0.16, power=1.6, kind=silver_fin('7c8250', 'a89a62', 13, dots=('20281e', 9, 4))), dict(t=0.25, z=-0.05, long=0.13, tall=0.045, lean=0.4, kind=silver_fin('b88a58', 'ead0a0', 7)), None, seed=4)
    add('robalo', 0.5, [(0, 0.012), (0.05, 0.03), (0.14, 0.048), (0.24, 0.078), (0.4, 0.1), (0.62, 0.08), (0.86, 0.042), (1, 0.046)], [(0, 0.022), (0.05, 0.05), (0.16, 0.082), (0.38, 0.1), (0.62, 0.082), (0.86, 0.042), (1, 0.046)], [(0, 0.012), (0.06, 0.03), (0.25, 0.058), (0.5, 0.058), (0.85, 0.026), (1, 0.012)], paint_robalo, 0.81, (0.115, 0.34, 0.021), ('eccc58', '8a6418'),
        [dict(a=0.35, b=0.49, shape=[(0, 0.05), (0.2, 0.115), (1, 0.02)], n=13, jag=0.25, lean=0.3, kind=silver_fin('6f7258', 'b2b08a', 6)), dict(a=0.58, b=0.72, shape=[(0, 0.075), (1, 0.03)], n=11, kind=silver_fin('8e8a52', 'd2c06a', 7)), dict(a=0.66, b=0.76, side=-1, shape=[(0, 0.085), (1, 0.03)], n=9, kind=silver_fin('c8a83c', 'f0dc80', 6))],
        dict(reach=0.15, span=0.14, notch=0.52, power=1.3, kind=silver_fin('a8963e', 'e2c650', 15)), dict(t=0.3, z=-0.04, long=0.13, tall=0.045, kind=silver_fin('d2b448', 'f4e498', 7)), dict(t=0.35, z=-0.09, long=0.1, tall=0.035, out=0.18, lean=0.7, kind=silver_fin('d2b448', 'f4e498', 5)), seed=5)
    add('tucunare', 0.46, [(0, 0.016), (0.05, 0.05), (0.14, 0.098), (0.24, 0.142), (0.4, 0.152), (0.62, 0.122), (0.86, 0.062), (1, 0.068)], [(0, 0.024), (0.05, 0.062), (0.16, 0.112), (0.38, 0.13), (0.62, 0.108), (0.86, 0.058), (1, 0.068)], [(0, 0.014), (0.06, 0.038), (0.25, 0.074), (0.5, 0.07), (0.85, 0.032), (1, 0.014)], paint_tucunare, 0.81, (0.135, 0.38, 0.027), ('e8482a', '8a1410'),
        [dict(a=0.28, b=0.55, shape=[(0, 0.04), (0.35, 0.1), (0.8, 0.045), (1, 0.03)], n=17, jag=0.18, lean=0.3, kind=silver_fin('4a6a3a', '8fa05a', 8, dots=('dce6a0', 9, 3))), dict(a=0.57, b=0.82, shape=[(0, 0.055), (0.3, 0.1), (1, 0.035)], n=13, kind=silver_fin('4a6a3a', '92a45c', 9, dots=('dce6a0', 8, 4))), dict(a=0.66, b=0.82, side=-1, shape=[(0, 0.06), (0.4, 0.085), (1, 0.03)], n=9, kind=silver_fin('d8582a', 'f6a04c', 6))],
        dict(reach=0.165, span=0.13, notch=-0.2, kind=silver_fin('6a7c3a', 'e0702e', 13, dots=('e6ecb0', 10, 5))), dict(t=0.29, z=-0.035, long=0.15, tall=0.05, kind=silver_fin('b8a840', 'e8d880', 7)), dict(t=0.33, z=-0.115, long=0.13, tall=0.04, out=0.18, lean=0.7, kind=silver_fin('d8582a', 'f8b060', 6)), seed=6)
    add('salmao', 0.6, [(0, 0.022), (0.04, 0.04), (0.12, 0.06), (0.22, 0.108), (0.36, 0.148), (0.6, 0.112), (0.86, 0.05), (1, 0.055)], [(0, 0.008), (0.03, 0.036), (0.08, 0.052), (0.18, 0.076), (0.4, 0.118), (0.62, 0.1), (0.86, 0.046), (1, 0.055)], [(0, 0.012), (0.06, 0.032), (0.25, 0.064), (0.5, 0.066), (0.85, 0.028), (1, 0.013)], paint_salmao, 0.82, (0.125, 0.3, 0.018), ('e8c860', '7c5a1c'),
        [dict(a=0.42, b=0.56, shape=[(0, 0.06), (0.2, 0.09), (1, 0.04)], kind=silver_fin('8c2a26', 'c8584a', 9)), dict(a=0.8, b=0.83, shape=[(0, 0.03), (1, 0.035)], n=5, lean=0.9, kind=silver_fin('5a6a4a', '8a8a62', 3)), dict(a=0.71, b=0.83, side=-1, shape=[(0, 0.08), (1, 0.03)], n=9, kind=silver_fin('7c4a3a', 'b88a6a', 6)), dict(a=0.52, b=0.58, side=-1, shape=[(0, 0.075), (1, 0.035)], n=7, kind=silver_fin('7c4a3a', 'b88a6a', 5))],
        dict(reach=0.13, span=0.125, notch=0.26, power=1.5, kind=silver_fin('6a4238', '46543f', 13)), dict(t=0.27, z=-0.055, long=0.12, tall=0.045, lean=0.4, kind=silver_fin('5f7452', '9aa27a', 7)), None, seed=7)
    add('baiacu', 0.3, [(0, 0.045), (0.05, 0.085), (0.14, 0.165), (0.38, 0.25), (0.6, 0.2), (0.8, 0.075), (0.9, 0.05), (1, 0.05)], [(0, 0.04), (0.05, 0.08), (0.14, 0.18), (0.4, 0.31), (0.62, 0.25), (0.8, 0.09), (0.9, 0.05), (1, 0.05)], [(0, 0.036), (0.05, 0.075), (0.16, 0.18), (0.4, 0.265), (0.62, 0.2), (0.82, 0.062), (1, 0.026)], paint_baiacu, 0.82, (0.16, 0.42, 0.058), ('f0c23a', '2f8a6a'),
        [dict(a=0.72, b=0.82, shape=[(0, 0.08), (0.5, 0.12), (1, 0.07)], n=9, kind=silver_fin('c89a48', 'f0d890', 7)), dict(a=0.74, b=0.83, side=-1, shape=[(0, 0.07), (0.5, 0.1), (1, 0.06)], n=9, kind=silver_fin('e0b860', 'f8e8b0', 7))],
        dict(reach=0.15, span=0.115, notch=-0.22, kind=silver_fin('b8843a', 'f0d080', 11, bars=('7a4a20', 2))), dict(t=0.33, z=-0.03, long=0.16, tall=0.12, out=1.1, lean=0.05, kind=silver_fin('d8a850', 'f8e4a0', 9), point=0.8), None, thorns, 1.0, seed=8)
    add('atum', 0.95, [(0, 0.008), (0.05, 0.036), (0.16, 0.084), (0.38, 0.132), (0.6, 0.11), (0.82, 0.042), (0.93, 0.018), (1, 0.022)], [(0, 0.01), (0.05, 0.04), (0.16, 0.09), (0.4, 0.14), (0.62, 0.11), (0.82, 0.042), (0.93, 0.018), (1, 0.022)], [(0, 0.008), (0.06, 0.034), (0.2, 0.082), (0.42, 0.11), (0.65, 0.08), (0.88, 0.022), (1, 0.014)], paint_atum, 0.84, (0.095, 0.12, 0.02), ('dfe6e2', '6c7c80'),
        [dict(a=0.31, b=0.5, shape=[(0, 0.095), (0.25, 0.07), (0.7, 0.035), (1, 0.02)], n=13, lean=0.5, jag=0.1, kind=silver_fin('1c3354', '4c6c8c', 7)), dict(a=0.55, b=0.61, shape=[(0, 0.16), (0.5, 0.09), (1, 0.03)], n=9, lean=0.75, spread=0.1, kind=silver_fin('caa030', 'f4d048', 4)), dict(a=0.6, b=0.66, side=-1, shape=[(0, 0.16), (0.5, 0.09), (1, 0.03)], n=9, lean=0.75, spread=0.1, kind=silver_fin('caa030', 'f4d048', 4))],
        dict(reach=0.145, span=0.21, notch=0.8, power=1.15, n=19, kind=silver_fin('22324a', '0f1c30', 9)), dict(t=0.29, z=0.0, long=0.2, tall=0.04, out=0.3, lean=0.12, point=0.15, kind=silver_fin('1c3354', '2c4a6c', 5)), dict(t=0.33, z=-0.125, long=0.08, tall=0.03, out=0.15, lean=0.5, kind=silver_fin('8a9cac', 'c2ccd4', 4)), finlets, seed=9)
    add('bagre_cego', 0.48, [(0, 0.024), (0.04, 0.042), (0.14, 0.066), (0.26, 0.098), (0.45, 0.095), (0.7, 0.07), (0.88, 0.042), (1, 0.04)], [(0, 0.02), (0.04, 0.036), (0.16, 0.062), (0.34, 0.108), (0.55, 0.085), (0.78, 0.052), (0.9, 0.04), (1, 0.04)], [(0, 0.05), (0.04, 0.078), (0.14, 0.108), (0.28, 0.105), (0.5, 0.07), (0.85, 0.026), (1, 0.012)], paint_bagre, 0.82, None, ('ffffff', 'ffffff'),
        [dict(a=0.32, b=0.42, shape=[(0, 0.13), (0.3, 0.115), (1, 0.04)], n=9, lean=0.4, kind=silver_fin('c88a90', 'f4d2cc', 6)), dict(a=0.66, b=0.76, shape=[(0, 0.03), (0.5, 0.045), (1, 0.035)], n=7, lean=0.7, kind=silver_fin('d29a9c', 'f0c8c4', 3)), dict(a=0.58, b=0.82, side=-1, shape=[(0, 0.04), (0.4, 0.08), (1, 0.035)], n=13, kind=silver_fin('d29a9c', 'f6dcd6', 9))],
        dict(reach=0.15, span=0.12, notch=0.36, power=1.3, kind=silver_fin('c88a90', 'f2ccc8', 13)), dict(t=0.27, z=-0.045, long=0.15, tall=0.045, out=0.75, lean=0.15, kind=silver_fin('cc9094', 'f6dcd6', 7)), dict(t=0.52, z=-0.08, long=0.08, tall=0.035, out=0.3, lean=0.5, kind=silver_fin('d29a9c', 'f6dcd6', 5)), whiskers, 0.85, seed=10)
    add('peixe_lume', 0.34, [(0, 0.03), (0.05, 0.08), (0.14, 0.138), (0.32, 0.178), (0.55, 0.142), (0.8, 0.062), (0.9, 0.046), (1, 0.048)], [(0, 0.036), (0.05, 0.085), (0.16, 0.142), (0.36, 0.165), (0.58, 0.128), (0.8, 0.058), (0.9, 0.044), (1, 0.048)], [(0, 0.018), (0.06, 0.05), (0.25, 0.094), (0.5, 0.078), (0.85, 0.028), (1, 0.013)], paint_lume, 0.78, (0.13, 0.36, 0.042), ('a8fff6', '1a7ca8', 0.9),
        [dict(a=0.3, b=0.78, shape=[(0, 0.05), (0.2, 0.11), (0.6, 0.075), (0.85, 0.09), (1, 0.03)], n=21, jag=0.24, kind=silver_fin('14305c', '5ce8f4', 10, glow=0.55)), dict(a=0.58, b=0.82, side=-1, shape=[(0, 0.05), (0.4, 0.1), (1, 0.03)], n=11, jag=0.18, kind=silver_fin('14305c', '5ce8f4', 6, glow=0.55))],
        dict(reach=0.19, span=0.17, notch=0.45, power=1.2, jag=0.08, kind=silver_fin('143a68', '66f0f8', 13, glow=0.6)), dict(t=0.31, z=-0.04, long=0.18, tall=0.07, kind=silver_fin('1c4a78', '66f0f8', 8, glow=0.5)), dict(t=0.36, z=-0.14, long=0.12, tall=0.04, out=0.18, lean=0.7, kind=silver_fin('1c4a78', '66f0f8', 6, glow=0.5)), lure, 1.0, lume_light, seed=11)
    add('peixe_ouro', 0.36, [(0, 0.022), (0.05, 0.068), (0.14, 0.125), (0.32, 0.172), (0.55, 0.146), (0.8, 0.066), (0.9, 0.05), (1, 0.052)], [(0, 0.02), (0.05, 0.062), (0.16, 0.12), (0.36, 0.165), (0.58, 0.134), (0.8, 0.062), (0.9, 0.048), (1, 0.052)], [(0, 0.014), (0.06, 0.042), (0.25, 0.092), (0.5, 0.086), (0.85, 0.032), (1, 0.014)], paint_ouro, 0.7, (0.135, 0.32, 0.036), ('fff2c0', 'c8780e'),
        [dict(a=0.27, b=0.8, shape=[(0, 0.05), (0.25, 0.125), (0.6, 0.1), (1, 0.05)], n=21, jag=0.1, lean=0.55, kind=silver_fin('d88a18', 'ffe488', 11, rim='fff4c4')), dict(a=0.62, b=0.82, side=-1, shape=[(0, 0.07), (0.4, 0.12), (1, 0.05)], n=11, lean=0.6, kind=silver_fin('d88a18', 'ffe488', 6, rim='fff4c4'))],
        dict(reach=0.27, span=0.21, notch=0.5, power=1.1, n=21, jag=0.05, kind=silver_fin('dc8c1a', 'ffeca0', 17, rim='fff6d0')), dict(t=0.29, z=-0.03, long=0.17, tall=0.065, kind=silver_fin('eaa42c', 'fff0b0', 8)), dict(t=0.35, z=-0.14, long=0.15, tall=0.045, out=0.18, lean=0.7, kind=silver_fin('eaa42c', 'fff0b0', 6)), crown, seed=12)
    return out


class Boot(Fish):
    def __init__(self):
        self.name, self.length, self.scale, self.middle, self.seed = 'bota_velha', 1.0, 1500, 0.5, 13
        self.eye, self.mesh, self.paint_fins, self.tail_kind = None, Mesh(), [], None

    def uv(self, x, z): return np.array([(x + 0.18) * self.scale, high - 40 - (z + 0.012) * self.scale])

    def spot(self, i): return np.array([wide - patch / 2, (i + 0.5) * patch])

    def build(self):
        rings = [((0.143, 0.024), (0.146, 0.04), 0.016), ((0.133, 0.018), (0.134, 0.064), 0.036), ((0.108, 0.016), (0.104, 0.082), 0.047), ((0.068, 0.016), (0.064, 0.093), 0.049), ((0.028, 0.016), (0.036, 0.112), 0.045), ((-0.018, 0.016), (0.016, 0.138), 0.042), ((-0.07, 0.016), (0.002, 0.162), 0.043), ((-0.112, 0.03), (-0.003, 0.182), 0.046), ((-0.122, 0.08), (-0.007, 0.2), 0.047), ((-0.111, 0.142), (-0.009, 0.222), 0.047), ((-0.107, 0.2), (-0.004, 0.25), 0.05), ((-0.113, 0.248), (0.005, 0.277), 0.054), ((-0.12, 0.268), (0.013, 0.288), 0.059), ((-0.121, 0.284), (0.014, 0.303), 0.06), ((-0.112, 0.29), (0.005, 0.308), 0.052), ((-0.105, 0.24), (-0.004, 0.262), 0.044), ((-0.1, 0.15), (-0.018, 0.2), 0.036)]
        sides, points, uvs, faces = 18, [], [], []
        for i, (low, top, w) in enumerate(rings):
            low, top = np.array(low), np.array(top)
            for k in range(sides):
                a = tau * k / sides
                m = (low + top) / 2 + (top - low) / 2 * math.sin(a)
                c = math.copysign(abs(math.cos(a)) ** 0.82, math.cos(a))
                points.append((m[0], c * w, m[1])), uvs.append(self.spot(1) if i > 13 else self.uv(m[0], m[1]))
        for i in range(len(rings) - 1):
            for k in range(sides): faces.append((i * sides + k, i * sides + (k + 1) % sides, (i + 1) * sides + (k + 1) % sides, (i + 1) * sides + k))
        faces += [tuple(reversed(range(sides))), tuple(range((len(rings) - 1) * sides, len(rings) * sides))]
        self.mesh.closed(points, uvs, faces, 'cano')
        plan = curve([(0, 0.0), (0.03, 0.028), (0.1, 0.041), (0.3, 0.036), (0.45, 0.036), (0.68, 0.052), (0.86, 0.049), (0.96, 0.03), (1, 0.0)])
        for a, b, bottom, top, grow in ((-0.13, 0.156, 0.002, 0.024, 0.003), (-0.13, -0.045, -0.012, 0.004, 0.001)):
            row = np.linspace(0, 1, 13)[1:-1]
            half = [(a, 0.0)] + [(a + (b - a) * t, float(plan((a + (b - a) * t + 0.13) / 0.286)) + grow) for t in row] + [(b, 0.0 if b > 0.1 else 0.034)]
            loop = half + [(x, -y) for x, y in reversed(half[1:-1] if b > 0.1 else half[1:])]
            n, points, uvs, faces = len(loop), [], [], []
            for z in (bottom, top):
                for x, y in loop: points.append((x, y, z)), uvs.append(self.uv(x, z))
            for k in range(n): faces.append((k, (k + 1) % n, n + (k + 1) % n, n + k))
            faces += [tuple(reversed(range(n))), tuple(range(n, 2 * n))]
            for face in faces[-2:]:
                middle = len(points)
                m = np.mean([points[i] for i in face], axis=0)
                points.append(tuple(m)), uvs.append(self.uv(m[0], m[2]))
                for i in range(n): faces.append((middle, face[i], face[(i + 1) % n]))
            faces = [f for f in faces if len(f) < 5]
            self.mesh.closed(points, uvs, faces, 'sola')
        front = curve([(0.112, 0.037), (0.138, 0.017), (0.162, 0.003), (0.182, -0.002), (0.2, -0.006), (0.222, -0.008), (0.25, -0.003), (0.277, 0.006)])
        for i in range(5):
            z = 0.128 + i * 0.03
            for s in (1, -1): self.tube([(float(front(z)) - 0.016, 0.03 * s, z - 0.006), (float(front(z)) + 0.0015, 0.015 * s, z), (float(front(z + 0.008)) + 0.005, 0, z + 0.008), (float(front(z + 0.016)) + 0.0015, -0.015 * s, z + 0.016), (float(front(z + 0.02)) - 0.016, -0.03 * s, z + 0.02)], 0.0028, self.spot(0), 6)
        knot = (float(front(0.268)) + 0.006, 0, 0.268)
        for path in ([knot, (0.022, 0.02, 0.25), (0.019, 0.034, 0.215), (0.012, 0.043, 0.17)], [knot, (0.024, -0.016, 0.248), (0.022, -0.026, 0.22)], [knot, (0.02, 0.016, 0.285), (0.021, 0.03, 0.268), knot]):
            path = np.array(path)
            fine = np.stack([PchipInterpolator(np.arange(len(path)), path[:, i])(np.linspace(0, len(path) - 1, 10)) for i in range(3)], axis=1)
            fine[-1] += 0.0015
            self.tube(fine, 0.0026, self.spot(0), 6)
        for path, width in (([(-0.04, 0.047, 0.31), (-0.05, 0.063, 0.27), (-0.056, 0.055, 0.2), (-0.07, 0.054, 0.13), (-0.062, 0.058, 0.07)], 0.02), ([(-0.09, -0.045, 0.31), (-0.1, -0.06, 0.262), (-0.092, -0.053, 0.2), (-0.104, -0.054, 0.15)], 0.017), ([(0.09, -0.02, 0.09), (0.096, -0.04, 0.078), (0.1, -0.056, 0.05), (0.112, -0.06, 0.012)], 0.016)):
            path = np.array(path)
            fine = np.stack([PchipInterpolator(np.arange(len(path)), path[:, i])(np.linspace(0, len(path) - 1, 9)) for i in range(3)], axis=1)
            front_, back_, uv_ = [], [], []
            for i, p in enumerate(fine):
                size = width * (1 - 0.75 * (i / 8) ** 2) * (1 + 0.18 * math.sin(i * 2.1))
                way = fine[min(i + 1, 8)] - fine[max(i - 1, 0)]
                out = np.array((0, math.copysign(1.0, p[1]), 0.0))
                across = np.cross(way, out)
                across /= np.linalg.norm(across)
                rowf, rowb, rowu = [], [], []
                for j, v in enumerate((-1, -0.35, 0.35, 1)):
                    q = p + across * v * size + out * 0.004 * math.sin(i * 1.7 + v * 2)
                    rowf.append(q + out * 0.0022), rowb.append(q - out * 0.0022), rowu.append(self.spot(2) + np.array([v * 0.8, i / 4 - 1]) * (patch / 2 - 8))
                front_.append(rowf), back_.append(rowb), uv_.append(rowu)
            self.mesh.closed(*grid_closed(front_, back_, uv_, uv_), 'alga')

    def picture(self):
        x, y = np.meshgrid(np.arange(wide) + 0.5, np.arange(high) + 0.5)
        X, Z = x / self.scale - 0.18, (high - 40 - y) / self.scale - 0.012
        base = ramp(Z, [(0, '4a2a17'), (0.08, '7a4a28'), (0.18, '8a5630'), (0.3, '96623a')])
        rough, fine = noise((high, wide), 26, 3), noise((high, wide), 2.2, 4)
        base = base * (1 + 0.28 * rough + 0.12 * fine)[..., None]
        base = blend(base, 'b98452', smooth(0.15, 0.45, noise((high, wide), 9, 6)) * 0.5)
        for i in range(4):
            line = 0.105 + i * 0.022 + 0.012 * np.sin(X * 60 + i)
            base = blend(base, '3a2010', smooth(0.0045, 0.0, np.abs(Z - line)) * smooth(0.03, 0.0, np.abs(X - 0.004 + i * 0.012)) * 0.7)
        def stitch(d, along):
            return smooth(0.0016, 0.0006, np.abs(d)) * (np.sin(along * 900) > -0.2)
        cap = np.hypot(X - 0.2, (Z - 0.03) * 1.1) - 0.112
        base = base * (1 - 0.22 * (cap < 0))[..., None]
        base = blend(base, '2c180c', smooth(0.0022, 0.0, np.abs(cap)) * 0.8)
        base = blend(base, 'dcc08a', stitch(cap - 0.004, Z))
        heel = np.hypot(X + 0.15, (Z - 0.07) * 0.8) - 0.075
        base = blend(base, '2c180c', smooth(0.002, 0.0, np.abs(heel)) * 0.8)
        base = blend(base, 'dcc08a', stitch(heel - 0.004, Z))
        base = blend(base, '55301a', smooth(0.262, 0.268, Z - 0.14 * (X + 0.05)))
        base = blend(base, 'dcc08a', stitch(Z - 0.14 * (X + 0.05) - 0.262, X))
        base = blend(base, 'c9c3a8', smooth(0.1, 0.35, noise((high, wide), 14, 8)) * smooth(0.075, 0.03, Z) * 0.55)
        base = blend(base, '5d7a3c', smooth(0.22, 0.45, noise((high, wide), 11, 21)) * 0.6)
        sole = ramp(Z, [(-0.012, '16171a'), (0.02, '2b2c30'), (0.024, '45403a')]) * (0.86 + 0.2 * (np.sin(X * 700) > 0) * (Z < 0.014))[..., None]
        base = np.where((Z < 0.0235)[..., None], sole, base)
        base = blend(base, 'c9a878', smooth(0.0016, 0.0005, np.abs(Z - 0.0215)) * (np.sin(X * 1100) > 0))
        self.color, self.light = base, np.zeros((high, wide))
        for i, tone in enumerate(('d8c48c', '1c120c', '4f7a34', '4f7a34')): self.color[i * patch:(i + 1) * patch, wide - patch:] = rgb(tone)
        a, b = np.meshgrid(np.linspace(-1, 1, patch), np.linspace(0, 1, patch))
        kelp = ramp(b, [(0, '7da044'), (0.6, '55802f'), (1, '34591f')]) * (0.8 + 0.3 * smooth(0.14, 0.0, np.abs(a)) + 0.12 * np.sin(b * 60 + np.abs(a) * 14))[..., None]
        self.color[2 * patch:3 * patch, wide - patch:] = kelp
        self.color = np.clip(self.color, 0, 1)

    def export(self, index):
        self.body, self.bend = 1.0, 0.0
        for q in self.mesh.p: q[:, 0] += 0
        p, n, uv, f = self.mesh.done(42)
        turn = lambda v: np.stack([v[:, 0], v[:, 2], v[:, 1]], axis=1)
        p, n, f = turn(p), turn(n), f[:, [0, 2, 1]]
        p[:, 1] -= p[:, 1].min()
        a, b, c = (p[f[:, i]] for i in range(3))
        if (np.einsum('ij,ij->i', np.cross(b - a, c - a), n[f].sum(1)) <= 0).any(): raise ValueError('bota: faces viradas')
        col, row = index % columns, index // columns
        q = np.stack([(uv[:, 0] + col * wide) / (columns * wide), 1 - (uv[:, 1] + row * high) / (rows * high)], axis=1)
        self.out = (p, n, uv, q, f)
        return p, n, q, f


def main():
    only = [a for a in sys.argv[1:] if not a.startswith('-')]
    os.makedirs(shots, exist_ok=True), os.makedirs(arte, exist_ok=True)
    big = np.zeros((rows * high, columns * wide, 3))
    light = np.zeros((rows * high, columns * wide))
    sheet, faults = [], 0
    for index, f in enumerate(species() + [Boot()]):
        if only and f.name not in only: continue
        f.build(), f.picture()
        if hasattr(f, 'lamp'): f.color[3 * patch:, wide - patch:], f.light[3 * patch:, wide - patch:] = rgb('c8fffb'), 1
        if hasattr(f, 'jewel'):
            f.color[3 * patch:, wide - patch:wide - patch // 2] = rgb('f6b81e')
            f.color[3 * patch:, wide - patch // 2:] = rgb('d02030')
        p, n, q, t = f.export(index)
        c, r = index % columns, index // columns
        big[r * high:(r + 1) * high, c * wide:(c + 1) * wide] = f.color
        light[r * high:(r + 1) * high, c * wide:(c + 1) * wide] = f.light
        write(os.path.join(modelos, f.name + '.bytes'), [(f.name, p, n, q, t)])
        if f.name == 'peixe': write_plain(os.path.join(modelos, 'peixe_simples.bytes'), 'peixe', p, f.out[2], t, f.color)
        texture = np.clip(f.color * (1 + 0.6 * f.light[..., None]), 0, 1)
        top, a = render(p, n, f.out[2], t, texture, (900, 470), *((0, 88) if f.name != 'bota_velha' else (12, 16)))
        low, b = render(p, n, f.out[2], t, texture, (450, 300), 35, 28)
        back, d = render(p, n, f.out[2], t, texture, (450, 300), 200, -40)
        faults += a + b + d
        print('%-12s %5d triangulos, pontos de face vista por tras: %d' % (f.name, len(t), a + b + d))
        cell = np.concatenate([top, np.concatenate([low, back], axis=1)])
        sheet.append(cell)
    if not only:
        Image.fromarray((big * 255).astype(np.uint8)).save(arte + '/peixes.png')
        Image.fromarray((light * 255).astype(np.uint8)).resize((columns * wide // 2, rows * high // 2)).save(arte + '/peixes_luz.png')
    while len(sheet) % 3: sheet.append(np.full_like(sheet[0], 0.2))
    lines = [np.concatenate(sheet[i:i + 3], axis=1) for i in range(0, len(sheet), 3)]
    for i in range(0, len(lines), 2): Image.fromarray((np.concatenate(lines[i:i + 2]) * 255).astype(np.uint8)).resize((1890, int(1890 * 770 * len(lines[i:i + 2]) / 2700))).save(shots + '/folha_%d.jpg' % (i // 2), quality=88)
    if faults: sys.exit('FALTA FACE')


main()
