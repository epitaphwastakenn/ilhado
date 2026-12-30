import numpy as np


def blend(a, b, k): return a + (b - a) * k[:, None]


def stripes(x, pitch, start, width):
    f = np.mod(x / pitch, 1.0)
    return ((f >= start) & (f < start + width)).astype(float)


def plaid(x, y, base):
    base = np.asarray(base, dtype=float)
    dark = base * 0.42
    light = base + (255 - base) * 0.62
    out = np.tile(base, (len(x), 1))
    pitch = 0.074
    out = blend(out, dark, stripes(x, pitch, 0.0, 0.42) * 0.5)
    out = blend(out, dark, stripes(y, pitch, 0.0, 0.42) * 0.5)
    out = blend(out, light, stripes(x, pitch, 0.68, 0.07) * 0.75)
    return blend(out, light, stripes(y, pitch, 0.68, 0.07) * 0.75)


def cell_random(i, j, k):
    h = (np.asarray(i, dtype=np.int64) * 73856093 ^ np.asarray(j, dtype=np.int64) * 19349663 ^ int(k) * 83492791) & 0x7fffffff
    h = (h ^ h >> 13) * 1274126177 & 0x7fffffff
    return ((h ^ h >> 16) & 0xffff) / 65535.0


def noise(x, y, k):
    i, j = np.floor(x), np.floor(y)
    f, g = x - i, y - j
    f, g = f * f * (3 - 2 * f), g * g * (3 - 2 * g)
    a, b = cell_random(i, j, k), cell_random(i + 1, j, k)
    c, d = cell_random(i, j + 1, k), cell_random(i + 1, j + 1, k)
    return (a + (b - a) * f) * (1 - g) + (c + (d - c) * f) * g


def camo(x, y, base):
    base = np.asarray(base, dtype=float)
    out = np.tile(base * 0.96, (len(x), 1))
    wave = lambda sx, sy, k: noise(x * sx + 40, y * sy + 40, k) * 0.7 + noise(x * sx * 2.3 + 40, y * sy * 2.3 + 40, k + 7) * 0.3
    out = blend(out, base * 0.6, (wave(15, 22, 1) > 0.56).astype(float))
    out = blend(out, base + (np.array([196, 180, 138.0]) - base) * 0.6, (wave(16, 24, 2) > 0.63).astype(float))
    return blend(out, base * 0.32, (wave(20, 30, 3) > 0.7).astype(float))


def floral(x, y, base):
    base = np.asarray(base, dtype=float)
    out = np.tile(base, (len(x), 1))
    pitch = 0.082
    for layer, (ox, oy) in enumerate(((0.0, 0.0), (0.5, 0.5))):
        i, j = np.floor(x / pitch + ox), np.floor(y / pitch + oy)
        turn = cell_random(i, j, 11 + layer) * 6.2832
        px = (x / pitch + ox - i - 0.5 - (cell_random(i, j, 21 + layer) - 0.5) * 0.12) * pitch
        py = (y / pitch + oy - j - 0.5 - (cell_random(i, j, 31 + layer) - 0.5) * 0.12) * pitch
        r = np.hypot(px, py)
        a = np.arctan2(py, px) + turn
        leaf = np.abs(np.cos(a * 1.5 + 0.7))
        out = blend(out, np.array([40, 128, 92.0]), (r < 0.0335 * np.sqrt(leaf)).astype(float) * (r > 0.012))
        petal = 0.0135 + 0.0105 * np.abs(np.cos(a * 2.5))
        tone = np.array([250, 246, 236.0]) if layer else np.array([250, 196, 74.0])
        out = blend(out, tone, (r < petal).astype(float))
        out = blend(out, np.array([232, 92, 78.0]), (r < 0.0062).astype(float))
    return out


def tartan(x, y, base):
    base = np.asarray(base, dtype=float)
    out = np.tile(base, (len(x), 1))
    pitch = 0.092
    dark, light, gold = base * 0.36, np.array([232, 232, 220.0]), np.array([226, 182, 70.0])
    for v in (x, y): out = blend(out, dark, stripes(v, pitch, 0.0, 0.4) * 0.55)
    for v, w in ((x, 0.045), (y, 0.06)): out = blend(out, light, stripes(v, pitch, 0.18, w) * 0.7)
    for v, w in ((x, 0.05), (y, 0.065)): out = blend(out, gold, stripes(v, pitch, 0.68, w) * 0.85)
    return out


def mail(x, y, base, pitch=0.0135):
    base = np.asarray(base, dtype=float)
    rise = pitch * 0.726
    row = np.floor(y / rise)
    u = np.mod(x / pitch + 0.5 * np.mod(row, 2), 1.0) - 0.5
    v = np.mod(y / rise, 1.0) - 0.5
    d = np.sqrt(u * u + v * v)
    k = np.where(d < 0.2, 0.42, np.where(d < 0.44, 1.12 + 0.8 * np.clip(v + 0.1, 0, 1), 0.66))
    return np.clip(base[None, :] * k[:, None], 0, 255)
