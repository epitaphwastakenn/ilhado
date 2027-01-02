import hashlib
import inspect
from VULTO_kit import *

skin = (0.500, 0.392, 0.338)
lip = (0.385, 0.262, 0.232)
hair = (0.0170, 0.0128, 0.0105)
face = (0.34, 0.12)
gaze = (0.95, 0.0)
sink = vec(0, -0.014, 0)
part = 0.030


def eye(side): return vec(side * 0.0310, 1.7985, 0.0655)


def noise(x, seed=0):
    x = np.asarray(x, float)
    cell = np.floor(x)
    f = x - cell
    f = f * f * (3 - 2 * f)

    def roll(n): return np.modf(np.abs(np.sin(n * 127.1 + seed * 311.7) * 43758.5453))[0]
    return roll(cell) * (1 - f) + roll(cell + 1) * f


def cloud(p, seed=0):
    p = np.asarray(p, float) + seed * 17.3
    cell = np.floor(p)
    f = p - cell
    f = f * f * (3 - 2 * f)
    total = np.zeros(len(p))
    for i in range(8):
        corner = np.array([i & 1, i >> 1 & 1, i >> 2 & 1])
        n = np.modf(np.abs(np.sin((cell + corner) @ np.array([127.1, 311.7, 74.7])) * 43758.5453))[0]
        total += n * np.prod(np.where(corner, f, 1 - f), axis=1)
    return total


class Fissure:
    def __init__(self, side, open_up, open_low, k=0.0016):
        self.side, self.open_up, self.open_low, self.k = side, open_up, open_low, k
        self.kind, self.cut, self.bone, self.tint, self.data = 'fresta', True, 'cabeca', None, {}

    def distance(self, p):
        e = eye(self.side)
        x = (p[..., 0] - e[0]) * self.side
        u = np.clip((x + 0.0005) / 0.0148, -1.4, 1.4)
        tilt = 0.0006 * u
        top = self.open_up * np.maximum(1 - np.abs(u) ** 2.3, -0.6) + tilt
        low = -self.open_low * np.maximum(1 - np.abs(u + 0.12) ** 2.0, -0.6) + tilt
        y = p[..., 1] - e[1]
        d = np.maximum(y - top, low - y)
        return np.maximum(d * 0.85, e[2] + 0.002 - p[..., 2])


class Lip:
    def __init__(self, half, k):
        self.kind, self.cut, self.bone, self.tint, self.k = 'cone', False, 'cabeca', None, k
        half = np.array(half, float)
        dense = np.linspace(0, half[-1, 0], 26)
        mirrored = np.concatenate([half[:0:-1] * (-1, 1, 1, 1), half])
        half = [(x, *row) for x, row in zip(dense, curve(mirrored, dense))]
        line = [(-x, y, z, r) for x, y, z, r in half[:0:-1]] + half
        self.parts = [Shape('cone', {'a': vec(*a[:3]), 'b': vec(*b[:3]), 'ra': a[3], 'rb': b[3]}, 0, 'cabeca') for a, b in zip(line, line[1:])]
        self.data = {'a': vec(*line[0][:3]), 'b': vec(*line[-1][:3]), 'ra': 0.004, 'rb': 0.004}

    def distance(self, p): return np.min(np.stack([part.distance(p) for part in self.parts]), axis=0)


grooves = [
    ([(0.0120, 1.7665), (0.0190, 1.7560), (0.0262, 1.7435), (0.0285, 1.7360)], 0.0050, 0.00070),
    ([(0.0268, 1.7310), (0.0282, 1.7205), (0.0270, 1.7110)], 0.0044, 0.00028),
    ([(0.0172, 1.8000), (0.0230, 1.8046), (0.0320, 1.8064), (0.0415, 1.8042), (0.0482, 1.7992)], 0.0017, 0.00085),
    ([(0.0186, 1.7922), (0.0245, 1.7878), (0.0325, 1.7860), (0.0410, 1.7876), (0.0470, 1.7918)], 0.0024, 0.00062),
    ([(0.0162, 1.7930), (0.0225, 1.7842), (0.0305, 1.7792), (0.0390, 1.7785)], 0.0040, 0.00110),
    ([(0.0058, 1.8105), (0.0064, 1.8160), (0.0060, 1.8215)], 0.0022, 0.00014),
    ([(0.0, 1.8330), (0.0150, 1.8322), (0.0330, 1.8345)], 0.0024, 0.00008),
    ([(0.0, 1.8425), (0.0170, 1.8415), (0.0360, 1.8440)], 0.0024, 0.00009),
    ([(0.0, 1.8520), (0.0150, 1.8508), (0.0300, 1.8530)], 0.0024, 0.00006),
    ([(0.0, 1.7530), (0.0, 1.7415)], 0.0030, 0.00050),
    ([(0.0505, 1.8010), (0.0545, 1.8030), (0.0580, 1.8060)], 0.0014, 0.00016),
    ([(0.0508, 1.7985), (0.0550, 1.7984), (0.0590, 1.7990)], 0.0014, 0.00018),
    ([(0.0498, 1.7958), (0.0535, 1.7932), (0.0565, 1.7900)], 0.0014, 0.00015),
    ([(0.0, 1.6350), (0.0200, 1.6335), (0.0400, 1.6420)], 0.0026, 0.00030),
    ([(0.0, 1.6120), (0.0220, 1.6095), (0.0420, 1.6190)], 0.0026, 0.00025),
]


def near_line(line, x, y):
    best = np.full(x.shape, 1.0)
    for (ax, ay), (bx, by) in zip(line, line[1:]):
        wx, wy = bx - ax, by - ay
        t = np.clip(((x - ax) * wx + (y - ay) * wy) / (wx * wx + wy * wy), 0, 1)
        best = np.minimum(best, np.hypot(x - ax - wx * t, y - ay - wy * t))
    return best


def worn(p):
    x, y, z = np.abs(p[..., 0]), p[..., 1], p[..., 2]
    ahead = smoothstep(-0.005, 0.030, z)
    out = np.zeros(x.shape)
    for line, width, depth in grooves: out = out + depth * np.exp(-(near_line(line, x, y) / width) ** 2)
    return out * ahead


class Worn:
    def __init__(self, clay): self.clay, self.voxel, self.shapes = clay, clay.voxel, clay.shapes

    def value(self, p): return self.clay.value(p) + worn(p)

    def gradient(self, p, h=0.0008):
        g = np.zeros_like(p)
        for i in range(3):
            step = np.zeros(3)
            step[i] = h
            g[:, i] = self.value(p + step) - self.value(p - step)
        return unit(g)

    def bounds(self): return self.clay.bounds()


def head_clay(look):
    clay = Clay(0.0016, 0.05)
    clay.ball((0, 1.832, -0.014), (0.0720, 0.0830, 0.0950), k=0)
    clay.ball((0, 1.778, 0.022), (0.0585, 0.0820, 0.0590), k=0.045)
    clay.ball((0, 1.853, 0.034), (0.0560, 0.0450, 0.0500), k=0.04)
    clay.cone((0.0455, 1.7320, 0.0025), (0.0165, 1.6945, 0.0632), 0.0106, 0.0126, k=0.034, both=True)
    clay.cone((0.0555, 1.7750, -0.0040), (0.0466, 1.7330, 0.0008), 0.0117, 0.0106, k=0.028, both=True)
    clay.ball((0, 1.6945, 0.0740), (0.0190, 0.0130, 0.0135), k=0.016)
    clay.ball((0.0460, 1.7735, 0.0470), (0.0170, 0.0105, 0.0182), k=0.028, rot=euler(0, 0, 0), both=True)
    clay.cone((0.0505, 1.7762, 0.0430), (0.0650, 1.7832, 0.0060), 0.0076, 0.0058, k=0.022, both=True)
    clay.cone((0.0100, 1.8150, 0.0785), (0.0330, 1.8160, 0.0730), 0.0070, 0.0080, k=0.018, both=True)
    clay.cone((0.0330, 1.8155, 0.0735), (0.0510, 1.8100, 0.0550), 0.0082, 0.0065, k=0.016, both=True)
    clay.ball((0.0290, 1.7985, 0.0985), (0.0165, 0.0095, 0.0195), k=0.014, both=True, cut=True)
    clay.ball((0.0170, 1.7960, 0.0920), (0.0060, 0.0085, 0.0120), k=0.010, both=True, cut=True)
    clay.ball((0, 1.7345, 0.0665), (0.0300, 0.0260, 0.0195), k=0.028)
    clay.ball((0.0685, 1.7470, 0.0500), (0.0110, 0.0190, 0.0230), k=0.036, both=True, cut=True)
    clay.ball((0.0830, 1.8330, 0.0380), (0.0120, 0.0200, 0.0260), k=0.028, both=True, cut=True)
    clay.cone((0, 1.8080, 0.0800), (0, 1.7850, 0.0905), 0.0056, 0.0066, k=0.012)
    clay.cone((0, 1.7850, 0.0905), (0, 1.7665, 0.0985), 0.0066, 0.0070, k=0.006)
    clay.cone((0.0060, 1.7960, 0.0790), (0.0110, 1.7630, 0.0850), 0.0060, 0.0060, k=0.014, both=True)
    clay.ball((0, 1.7640, 0.1005), (0.0082, 0.0074, 0.0084), k=0.007)
    clay.ball((0.0112, 1.7600, 0.0895), (0.0050, 0.0062, 0.0080), k=0.006, both=True)
    clay.ball((0.0062, 1.7540, 0.0945), (0.0026, 0.0024, 0.0045), k=0.0035, both=True, cut=True)
    wide = look['boca']
    clay.shapes.append(Lip([(0, 1.7384, 0.0876, 0.0033), (0.0055, 1.7391, 0.0874, 0.0035), (0.0120, 1.7382, 0.0856, 0.0032), (0.0185, 1.7360, 0.0819, 0.0025), (wide, 1.7338, 0.0772, 0.0014)], 0.0050))
    clay.shapes.append(Lip([(0, 1.7291, 0.0866, 0.0040), (0.0065, 1.7292, 0.0863, 0.0039), (0.0130, 1.7302, 0.0842, 0.0034), (0.0190, 1.7317, 0.0808, 0.0024), (wide - 0.0008, 1.7332, 0.0771, 0.0012)], 0.0050))
    clay.ball((0, 1.7180, 0.0900), (0.0150, 0.0042, 0.0050), k=0.014, cut=True)
    clay.ball((0.0765, 1.7880, -0.0130), (0.0068, 0.0300, 0.0178), k=0.005, rot=euler(-8, 16, -6), both=True)
    clay.ball((0.0846, 1.7930, -0.0100), (0.0042, 0.0175, 0.0100), k=0.004, rot=euler(-8, 16, -6), both=True, cut=True)
    helix = [(0.0775, 1.7950, 0.0005), (0.0790, 1.8080, -0.0035), (0.0808, 1.8145, -0.0110), (0.0826, 1.8130, -0.0200), (0.0836, 1.8040, -0.0262), (0.0832, 1.7920, -0.0270), (0.0815, 1.7790, -0.0220), (0.0790, 1.7670, -0.0120), (0.0768, 1.7615, -0.0050)]
    helix = path3(helix, 25)
    for i in range(24): clay.cone(helix[i], helix[i + 1], 0.0028 + 0.0005 * max(0, i - 15) / 9, 0.0028 + 0.0005 * max(0, i - 14) / 9, k=0.004, both=True)
    clay.cone((0.0790, 1.7980, -0.0180), (0.0790, 1.7760, -0.0160), 0.0024, 0.0022, k=0.004, both=True)
    clay.ball((0.0770, 1.7845, -0.0030), (0.0030, 0.0070, 0.0035), k=0.004, both=True)
    clay.cone((0, 1.5400, -0.036), (0, 1.7300, -0.030), 0.0530, 0.0465, k=0.014)
    clay.cone((0.0470, 1.7420, -0.034), (0.0130, 1.5700, 0.0060), 0.0085, 0.0070, k=0.020, both=True)
    clay.ball((0, 1.6430, 0.0125), (0.0070, 0.0140, 0.0075), k=0.018)
    for side in (-1, 1):
        clay.ball(eye(side), 0.0141, k=0.0045)
        clay.shapes.append(Fissure(side, look['alto'], look['baixo']))
    return Worn(clay)


skull = Clay(0.0016, 0.05)
skull.ball((0, 1.832, -0.014), (0.0720, 0.0830, 0.0950), k=0)
skull.ball((0, 1.778, 0.022), (0.0585, 0.0820, 0.0590), k=0.045)
skull.ball((0, 1.853, 0.034), (0.0560, 0.0450, 0.0500), k=0.04)
skull.cone((0.0505, 1.7762, 0.0430), (0.0650, 1.7832, 0.0060), 0.0076, 0.0058, k=0.022, both=True)
skull.ball((0.0830, 1.8330, 0.0380), (0.0120, 0.0200, 0.0260), k=0.028, both=True, cut=True)
skull.cone((0, 1.5400, -0.036), (0, 1.7300, -0.030), 0.0530, 0.0465, k=0.014)

rim = [(0, 1.8705), (18, 1.8720), (32, 1.8765), (44, 1.8690), (55, 1.8480), (64, 1.8220), (71, 1.7900), (76, 1.7690), (86, 1.7690), (92, 1.8120), (108, 1.8120), (118, 1.7940), (132, 1.7600), (150, 1.7430), (180, 1.7400)]


def around(p):
    phi = np.degrees(np.arctan2(np.abs(p[..., 0]), p[..., 2] + 0.012))
    return np.clip(phi, 0, 180)


def hairline(p, rough=1.0):
    shape = p.shape[:-1]
    flat = p.reshape(-1, 3)
    phi = around(flat)
    y = curve(rim, phi)[:, 0]
    slope = (curve(rim, phi + 1)[:, 0] - curve(rim, phi - 1)[:, 0]) / 2 / (math.radians(1) * 0.085)
    ragged = rough * (0.0030 * (noise(phi * 0.75, 1) - 0.5) + 0.0018 * (noise(phi * 2.3, 2) - 0.5))
    high = np.max(np.stack([curve(rim, phi + step)[:, 0] for step in (-14, -9, -5, 0, 5, 9, 14)]), axis=0)
    near = (flat[:, 1] - y - ragged) / np.sqrt(1 + slope * slope)
    return np.maximum(near, flat[:, 1] - high - ragged).reshape(shape)


def flow(p):
    x, y, z = p[..., 0], p[..., 1], p[..., 2]
    ahead = smoothstep(0.035, 0.065, z)
    top = np.maximum(smoothstep(1.845, 1.885, y), ahead * smoothstep(1.858, 1.868, y))
    sweep = np.arctan2(y - 1.800, z + 0.020) * 0.095 + 0.32 * (x - part) - 1.2 * np.maximum(0, -x - 0.02) ** 1.5
    return top * sweep + (1 - top) * (np.radians(around(p)) * 0.085 + 0.25 * (y - 1.80)), top


def thickness(p):
    x, y, z = p[..., 0], p[..., 1], p[..., 2]
    m = hairline(p, 0.25)
    ahead = smoothstep(0.02, 0.075, z)
    grow = 0.30 * smoothstep(0.0, 0.007, m) + 0.70 * smoothstep(0.002, 0.018 + 0.016 * ahead, m)
    top = smoothstep(1.838, 1.890, y)
    crown = 0.0125 + 0.0045 * smoothstep(part, -0.035, x) * smoothstep(-0.07, 0.03, z) - 0.0025 * ahead
    body = 0.0042 + 0.0036 * smoothstep(1.78, 1.84, y) + (crown - 0.0078) * top
    groove = np.exp(-((x - part - 0.10 * (0.05 - z)) / 0.0042) ** 2) * smoothstep(-0.05, 0.0, z) * top
    s, _ = flow(p)
    relief = 0.0013 * (noise(s * 170, 3) - 0.5) + 0.0009 * (noise(s * 420, 4) - 0.5) + 0.0004 * (noise(s * 950, 5) - 0.5)
    return grow * (body * (1 - 0.34 * groove) + relief * (0.35 + 0.65 * top) * smoothstep(0.004, 0.022, m)) - 0.0035 * (1 - smoothstep(-0.004, 0.0015, m))


class Hair:
    voxel = 0.0021

    def __init__(self, scalp): self.scalp = scalp

    def value(self, p):
        base = self.scalp(p)
        return base - thickness(p)

    def gradient(self, p, h=0.0012):
        g = np.zeros_like(p)
        for i in range(3):
            step = np.zeros(3)
            step[i] = h
            g[:, i] = self.value(p + step) - self.value(p - step)
        return unit(g)

    def bounds(self): return vec(-0.105, 1.715, -0.145), vec(0.105, 1.955, 0.115)


def scalp(p): return skull.value(p)


def face_tone(points, look):
    tone = np.broadcast_to(np.array(skin), (len(points), 3)).copy()
    x, y, z = np.abs(points[:, 0]), points[:, 1], points[:, 2]
    wide = look['boca']

    def mix(mask, color, strength):
        share = np.clip(mask * strength, 0, 1)[:, None]
        tone[:] = tone * (1 - share) + np.array(color) * share

    upper = np.exp(-((y - 1.7385 + 0.0045 * (x / wide) ** 2) / 0.0040) ** 2) * (1 - smoothstep(wide * 0.72, wide * 1.02, x)) * (z > 0.06)
    lower = np.exp(-((y - 1.7290 - 0.0030 * (x / wide) ** 2) / 0.0045) ** 2) * (1 - smoothstep(wide * 0.62, wide * 0.95, x)) * (z > 0.06)
    mix(np.maximum(upper, lower), lip, 0.62)
    mix(np.exp(-((y - 1.7340 + 0.0006 * (x / wide) ** 2) / 0.0013) ** 2) * (1 - smoothstep(wide * 0.75, wide * 1.05, x)) * (z > 0.06), (0.175, 0.105, 0.092), 0.62)
    mix(np.exp(-((x - 0.031) / 0.020) ** 2 - ((y - 1.7975) / 0.0120) ** 2) * (z > 0.03), (0.285, 0.205, 0.185), 0.55)
    mix(np.exp(-((x - 0.028) / 0.014) ** 2 - ((y - 1.7865) / 0.0040) ** 2) * (z > 0.03), (0.330, 0.245, 0.225), 0.40)
    level = look['sobrancelha'] + 0.0010 * smoothstep(0.016, 0.034, x) - 0.0046 * smoothstep(0.036, 0.054, x)
    half = 0.0044 - 0.0020 * smoothstep(0.030, 0.053, x)
    strand = 0.60 + 0.46 * noise((x * 0.62 + (y - 1.81) * 1.05) * 430, 7) + 0.16 * noise((x * 0.80 + (y - 1.81) * 0.8) * 760, 8)
    brow = np.exp(-np.abs((y - level) / half) ** 2.4) * smoothstep(0.0095, 0.0165, x + 0.002 * noise(y * 900, 9)) * (1 - smoothstep(0.046, 0.054, x)) * (z > 0.03)
    mix(brow * strand, (0.050, 0.037, 0.031), look['peso'])
    beard = smoothstep(1.757, 1.735, y) * (1 - smoothstep(1.694, 1.672, y) * 0.7) * smoothstep(-0.01, 0.03, z)
    beard = beard + 0.35 * np.exp(-((y - 1.7465) / 0.0055) ** 2) * (x < 0.022) * (z > 0.06)
    mix(beard, (0.375, 0.312, 0.292), 0.42)
    mix(np.exp(-((x - 0.050) / 0.014) ** 2 - ((y - 1.750) / 0.016) ** 2) * (z > 0.0), (0.385, 0.292, 0.262), 0.38)
    mix(np.exp(-((x) / 0.012) ** 2 - ((y - 1.7600) / 0.0060) ** 2) * (z > 0.085), (0.480, 0.345, 0.300), 0.40)
    m = hairline(points)
    s, _ = flow(points)
    fringe = m + 0.0052 * (noise(s * 700, 11) - 0.5) + 0.0040 * (noise(s * 1500, 12) - 0.5)
    rough = 0.55 * (cloud(points * 95, 21) - 0.5) + 0.45 * (cloud(points * 260, 22) - 0.5)
    red = np.exp(-(x / 0.014) ** 2 - ((y - 1.763) / 0.011) ** 2) * (z > 0.08) + 0.7 * np.exp(-((x - 0.046) / 0.017) ** 2 - ((y - 1.768) / 0.014) ** 2) * (z > 0.02) + 0.8 * (x > 0.0735)
    mix(red * (0.8 + rough), (0.470, 0.290, 0.245), 0.34)
    mix(np.exp(-(near_line(grooves[4][0], x, y) / 0.0065) ** 2) * (z > 0.03), (0.250, 0.185, 0.190), 0.42)
    mix(np.clip(worn(points) / 0.0010, 0, 1), (0.270, 0.180, 0.155), 0.42)
    mix(beard * (0.5 + 0.9 * cloud(points * 900, 23)), (0.235, 0.205, 0.200), 0.30)
    tone *= 1 + 0.22 * rough[:, None] * np.array([0.8, 1.1, 1.15])
    ear = (x > 0.0735) & (np.abs(y - 1.788) < 0.035) & (z > -0.036) & (z < 0.008)
    mix(smoothstep(-0.0042, 0.0050, fringe) * ~ear, hair, 0.96)
    return tone


def neck_skin(points):
    y, z = points[:, 1], points[:, 2]
    up = smoothstep(1.600, 1.698, y + z * 0.5)
    low = 1 - smoothstep(1.55, 1.62, y - z * 0.35)
    return {'cabeca': up, 'pescoco': (1 - up) * (1 - low), 'peito': (1 - up) * low}


def lived(points):
    out = points.copy()
    x, y, z = points[:, 0], points[:, 1], points[:, 2]
    ahead = smoothstep(0.0, 0.05, z) * smoothstep(1.67, 1.70, y)
    low = smoothstep(1.79, 1.72, y)
    out[:, 0] += ahead * low * 0.0011
    out[:, 1] += ahead * (0.0009 * np.sin(x * 32) + 0.0006 * np.exp(-((x - 0.024) / 0.010) ** 2 - ((y - 1.7335) / 0.008) ** 2))
    return out


def veil(points, look):
    y, z = points[:, 1] - sink[1], points[:, 2]
    return 1 - look['veu'] * smoothstep(1.722, 1.792, y) * smoothstep(-0.02, 0.05, z)


looks = {
    'a': {'boca': 0.0245, 'alto': 0.0046, 'baixo': 0.0042, 'sobrancelha': 1.8133, 'peso': 0.76, 'veu': 0.50},
    'b': {'boca': 0.0235, 'alto': 0.0037, 'baixo': 0.0038, 'sobrancelha': 1.8124, 'peso': 0.72, 'veu': 0.52},
    'c': {'boca': 0.0255, 'alto': 0.0054, 'baixo': 0.0046, 'sobrancelha': 1.8148, 'peso': 0.64, 'veu': 0.34},
}


def build(body, look, count=17000):
    head = head_clay(look)
    keep = os.path.join(root, 'shots', 'cabeca_' + hashlib.md5((inspect.getsource(head_clay) + inspect.getsource(build) + str(grooves) + str(look) + str(count)).encode()).hexdigest()[:10] + '.npz')
    ready = np.load(keep) if os.path.exists(keep) else None
    points, faces, normals = (ready['p'], ready['f'], ready['n']) if ready else clay_mesh(head, count, 0)

    def detail(p):
        x, y, z = np.abs(p[:, 0]), p[:, 1], p[:, 2]
        size = np.full(len(p), 1.0)
        mouth = (x < 0.030) & (np.abs(y - 1.7335) < 0.0115) & (z > 0.055)
        sight = (np.abs(x - 0.0325) < 0.0190) & (np.abs(y - 1.7965) < 0.0125) & (z > 0.040)
        brow = (np.abs(x - 0.0310) < 0.0245) & (np.abs(y - look['sobrancelha']) < 0.0075) & (z > 0.030)
        nose = (x < 0.019) & (np.abs(y - 1.7590) < 0.0120) & (z > 0.075)
        edge = (np.abs(hairline(p)) < 0.0075) & (y > 1.735)
        lobe = (x > 0.0715) & (np.abs(y - 1.788) < 0.036) & (z > -0.038) & (z < 0.010)
        size = np.where(lobe, 0.0013, size)
        size = np.where(worn(p) > 0.00012, 0.0017, np.where((z > 0.02) & (y > 1.68), 0.0034, size))
        return np.where(mouth, 0.00085, np.where(sight, 0.00095, np.where(brow, 0.00085, np.where(nose, 0.0012, np.where(edge, 0.0014, size)))))

    def settle(p):
        for _ in range(3): p = p - np.clip(head.value(p), -0.0015, 0.0015)[:, None] * head.gradient(p, 0.0006)
        return p

    if not ready:
        points, faces = denser(points, faces, detail, settle)
        points = settle(points)
        normals = head.gradient(points, 0.0007)
        np.savez(keep, p=points, f=faces, n=normals)
    tone = face_tone(points, look)
    body.add(lived(points) + sink, faces, normals, lambda p: tone, face, lambda p: neck_skin(p - sink * 0.5))
    for side in (-1, 1):
        center = eye(side)
        ball = Clay(0.0013, 0.05)
        ball.ball(center, 0.0122, k=0)
        points, faces, normals = clay_mesh(ball, 1800, 0)
        way = unit(points - center)
        angle = np.degrees(np.arccos(np.clip(way @ unit(vec(-side * 0.015, 0.0, 1.0)), -1, 1)))
        iris, pupil = 1 - smoothstep(26, 30, angle), 1 - smoothstep(11, 14, angle)
        tone_eye = np.array([0.185, 0.172, 0.162]) * (1 - iris)[:, None] + np.array([0.020, 0.0175, 0.0160]) * iris[:, None]
        tone_eye = tone_eye * (1 - pupil)[:, None] + np.array([0.004, 0.004, 0.004]) * pupil[:, None]
        body.add(lived(points) + sink, faces, normals, lambda p, t=tone_eye: t, gaze, 'cabeca')
    mane = Hair(scalp)
    points, faces, normals = clay_mesh(mane, int(count * 1.3), 0, 3)
    m = hairline(points)
    keep = (m[faces] > 0.0012).any(axis=1) & (points[faces][:, :, 1].min(axis=1) > 1.735)
    faces = faces[keep]
    used = np.unique(faces)
    remap = np.full(len(points), -1)
    remap[used] = np.arange(len(used))
    points, normals, faces = points[used], normals[used], remap[faces]
    points = points - scalp_normal(points) * (0.30 * np.maximum(thickness(points), 0))[:, None]
    s, top = flow(points)
    streak = 0.45 * noise(s * 420, 4) + 0.35 * noise(s * 950, 5) + 0.20 * noise(s * 1900, 6)
    tone_hair = np.array(hair) * (0.30 + 0.30 * streak)[:, None]
    body.add(points + sink, faces, normals, lambda p: tone_hair, (0.22, 0.20), 'cabeca')
    strands(body, mane, points, faces)


def comb(p):
    x, y, z = p[:, 0], p[:, 1], p[:, 2]
    n = scalp_normal(p)
    line = part + 0.10 * (0.05 - z) * smoothstep(-0.02, 0.05, z)
    away = np.tanh((x - line) / 0.004)
    crest = smoothstep(1.835, 1.895, y - 0.10 * np.maximum(0, z - 0.03))
    front = smoothstep(0.02, 0.075, z)
    crest = np.maximum(crest, smoothstep(0.015, 0.045, z) * smoothstep(1.838, 1.858, y))
    over = np.column_stack([np.where(away > 0, 0.75, 0.95) * away, np.full(len(p), -0.10) + 0.45 * front, -0.62 - 0.35 * (1 - front) - 0.45 * front])
    ear = smoothstep(-0.02, -0.075, z)
    down = np.column_stack([np.zeros(len(p)), -0.55 - 0.65 * ear - 0.35 * smoothstep(0.02, 0.05, z), -0.85 + 0.55 * ear])
    way = over * crest[:, None] + down * (1 - crest)[:, None]
    way += np.column_stack([rough(p * 30, 51), rough(p * 30, 52), rough(p * 30, 53)]) * 0.22
    return unit(way - n * np.sum(way * n, axis=1)[:, None])


def rough(p, seed): return cloud(p, seed) - 0.5


def scalp_normal(p, h=0.0015):
    g = np.stack([scalp(p + step) - scalp(p - step) for step in np.eye(3) * h], axis=1)
    return unit(g)


def strands(body, mane, points, faces, count=10500, steps=7):
    rng = np.random.default_rng(11)
    a, b, c = points[faces[:, 0]], points[faces[:, 1]], points[faces[:, 2]]
    middle = (a + b + c) / 3
    area = np.linalg.norm(np.cross(b - a, c - a), axis=1)
    edge = np.exp(-(hairline(middle) / 0.010) ** 2)
    parting = np.exp(-((middle[:, 0] - part - 0.10 * (0.05 - middle[:, 2])) / 0.007) ** 2) * (middle[:, 1] > 1.86) * (middle[:, 2] > -0.03)
    chance = area * (1.0 + 3.0 * parting + 3.0 * edge * (middle[:, 2] > -0.02) + 1.2 * edge + 1.6 * smoothstep(0.015, 0.06, middle[:, 2]))
    pick = rng.choice(len(faces), count, p=chance / chance.sum())
    u, v = rng.random(count), rng.random(count)
    flip_over = u + v > 1
    u[flip_over], v[flip_over] = 1 - u[flip_over], 1 - v[flip_over]
    root_at = a[pick] + (b - a)[pick] * u[:, None] + (c - a)[pick] * v[:, None]
    near = np.exp(-(hairline(root_at) / 0.007) ** 2)
    root_at = root_at - scalp_normal(root_at) * scalp(root_at)[:, None]
    root_at[:, 1] -= near * rng.random(count) ** 2 * 0.0065 * smoothstep(0.0, 0.03, root_at[:, 2])
    top = flow(root_at)[1]
    length = (0.016 + 0.034 * top) * rng.uniform(0.7, 1.25, count)
    wide = rng.uniform(0.00042, 0.00080, count) * (1 - 0.45 * near)
    lift = rng.uniform(0.75, 1.16, count)
    stray = rng.normal(0, 0.10, count) + 0.25 * (noise(flow(root_at)[0] * 160, 31) - 0.5)
    rows, sides, norms = [], [], []
    p = root_at.copy()
    way = comb(p)
    for k in range(steps):
        t = k / (steps - 1)
        n = scalp_normal(p)
        side = unit(np.cross(way, n))
        depth = np.maximum(thickness(p), 0.0016)
        high = p - n * scalp(p)[:, None] + n * (depth * lift * (1 - (1 - min(1, 0.45 + t * 3.0)) ** 2) + 0.0002)[:, None]
        rows.append(high)
        sides.append(side)
        norms.append(unit(n + side * rng.uniform(-0.55, 0.55, count)[:, None] * 0.6 if k == 0 else norms[0]))
        fresh = comb(p)
        fresh = unit(fresh + side * stray[:, None])
        way = unit(way * 0.55 + fresh * 0.45)
        p = p + way * (length / (steps - 1))[:, None]
    spots, turned, tones, tris = [], [], [], []
    base = np.array(hair) * rng.uniform(0.55, 2.3, count)[:, None] * np.array([1.0, 1.0, 1.05])
    for k in range(steps):
        t = k / (steps - 1)
        half = (wide * (1 - t ** 2.2 * 0.92))[:, None]
        for sign in (-1, 1):
            spots.append(rows[k] + sides[k] * half * sign)
            turned.append(unit(norms[k] + sides[k] * sign * 0.35))
            tones.append(base * (0.62 + 0.5 * t))
    for k in range(steps - 1):
        i = np.arange(count)
        q = [2 * k * count + i, (2 * k + 1) * count + i, (2 * k + 2) * count + i, (2 * k + 3) * count + i]
        tris += [np.column_stack([q[0], q[1], q[3]]), np.column_stack([q[0], q[3], q[2]])]
    spots, turned, tones, tris = np.concatenate(spots), np.concatenate(turned), np.concatenate(tones), np.concatenate(tris)
    flat = np.cross(spots[tris[:, 1]] - spots[tris[:, 0]], spots[tris[:, 2]] - spots[tris[:, 0]])
    wrong = np.sum(flat * turned[tris].sum(axis=1), axis=1) < 0
    tris[wrong] = tris[wrong][:, ::-1]
    body.add(spots + sink, tris, turned, lambda _: tones, (0.58, 0.30), 'cabeca')
