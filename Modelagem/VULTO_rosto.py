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


def head_clay(look):
    clay = Clay(0.0019, 0.05)
    clay.ball((0, 1.832, -0.014), (0.0720, 0.0830, 0.0950), k=0)
    clay.ball((0, 1.778, 0.022), (0.0585, 0.0820, 0.0590), k=0.045)
    clay.ball((0, 1.853, 0.034), (0.0560, 0.0450, 0.0500), k=0.04)
    clay.cone((0.0462, 1.7325, 0.0030), (0.0165, 1.6950, 0.0630), 0.0115, 0.0130, k=0.036, both=True)
    clay.cone((0.0555, 1.7750, -0.0040), (0.0474, 1.7335, 0.0010), 0.0120, 0.0112, k=0.026, both=True)
    clay.ball((0, 1.6945, 0.0730), (0.0195, 0.0135, 0.0135), k=0.022)
    clay.ball((0.0455, 1.7730, 0.0470), (0.0180, 0.0115, 0.0185), k=0.030, rot=euler(0, 0, 0), both=True)
    clay.cone((0.0500, 1.7760, 0.0430), (0.0640, 1.7830, 0.0060), 0.0080, 0.0060, k=0.022, both=True)
    clay.cone((0.0100, 1.8150, 0.0785), (0.0330, 1.8160, 0.0730), 0.0070, 0.0080, k=0.018, both=True)
    clay.cone((0.0330, 1.8155, 0.0735), (0.0510, 1.8100, 0.0550), 0.0082, 0.0065, k=0.016, both=True)
    clay.ball((0.0290, 1.7985, 0.0985), (0.0165, 0.0095, 0.0195), k=0.014, both=True, cut=True)
    clay.ball((0.0170, 1.7960, 0.0920), (0.0060, 0.0085, 0.0120), k=0.010, both=True, cut=True)
    clay.ball((0, 1.7345, 0.0665), (0.0300, 0.0260, 0.0195), k=0.030)
    clay.ball((0.0365, 1.7440, 0.0500), (0.0130, 0.0220, 0.0150), k=0.034, both=True)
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
    for i in range(8): clay.cone(helix[i], helix[i + 1], 0.0021, 0.0021 if i < 5 else 0.0032, k=0.004, both=True)
    clay.cone((0.0790, 1.7980, -0.0180), (0.0790, 1.7760, -0.0160), 0.0024, 0.0022, k=0.004, both=True)
    clay.ball((0.0770, 1.7845, -0.0030), (0.0030, 0.0070, 0.0035), k=0.004, both=True)
    clay.cone((0, 1.5400, -0.036), (0, 1.7300, -0.024), 0.0540, 0.0485, k=0.022)
    clay.cone((0.0480, 1.7420, -0.030), (0.0120, 1.5700, 0.0140), 0.0105, 0.0105, k=0.024, both=True)
    clay.ball((0, 1.6420, 0.0195), (0.0065, 0.0130, 0.0070), k=0.022)
    for side in (-1, 1):
        clay.ball(eye(side), 0.0141, k=0.0045)
        clay.shapes.append(Fissure(side, look['alto'], look['baixo']))
    return clay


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


def scalp(p):
    skull = Shape('ball', {'c': vec(0, 1.832, -0.014), 's': vec(0.0720, 0.0830, 0.0950), 'r': np.eye(3)}, 0, 'x').distance(p)
    brow = Shape('ball', {'c': vec(0, 1.853, 0.034), 's': vec(0.0560, 0.0450, 0.0500), 'r': np.eye(3)}, 0, 'x').distance(p)
    cheek = Shape('ball', {'c': vec(0, 1.778, 0.022), 's': vec(0.0585, 0.0820, 0.0590), 'r': np.eye(3)}, 0, 'x').distance(p)
    neck = Shape('cone', {'a': vec(0, 1.54, -0.036), 'b': vec(0, 1.73, -0.024), 'ra': 0.054, 'rb': 0.0485}, 0, 'x').distance(p)
    return smooth_min(smooth_min(smooth_min(skull, cheek, 0.045), brow, 0.04), neck, 0.022)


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
    ear = (x > 0.0735) & (np.abs(y - 1.788) < 0.035) & (z > -0.036) & (z < 0.008)
    mix(smoothstep(-0.0042, 0.0050, fringe) * ~ear, hair, 0.96)
    return tone


def neck_skin(points):
    y = points[:, 1] - points[:, 2] * 0.35
    up = smoothstep(1.615, 1.705, y)
    low = 1 - smoothstep(1.55, 1.62, y)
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
    points, faces, normals = clay_mesh(head, count, 0)

    def detail(p):
        x, y, z = np.abs(p[:, 0]), p[:, 1], p[:, 2]
        size = np.full(len(p), 1.0)
        mouth = (x < 0.030) & (np.abs(y - 1.7335) < 0.0115) & (z > 0.055)
        sight = (np.abs(x - 0.0315) < 0.0175) & (np.abs(y - 1.7985) < 0.0085) & (z > 0.040)
        brow = (np.abs(x - 0.0310) < 0.0245) & (np.abs(y - look['sobrancelha']) < 0.0075) & (z > 0.030)
        nose = (x < 0.019) & (np.abs(y - 1.7590) < 0.0120) & (z > 0.075)
        edge = (np.abs(hairline(p)) < 0.0075) & (y > 1.735)
        return np.where(mouth, 0.00085, np.where(sight, 0.00080, np.where(brow, 0.00085, np.where(nose, 0.0012, np.where(edge, 0.0014, size)))))

    def settle(p):
        for _ in range(3): p = p - np.clip(head.value(p), -0.0015, 0.0015)[:, None] * head.gradient(p, 0.0006)
        return p

    points, faces = denser(points, faces, detail, settle)
    points = settle(points)
    normals = head.gradient(points, 0.0007)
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
    keep = (m[faces] > -0.0030).any(axis=1) & (points[faces][:, :, 1].min(axis=1) > 1.735)
    faces = faces[keep]
    used = np.unique(faces)
    remap = np.full(len(points), -1)
    remap[used] = np.arange(len(used))
    points, normals, faces = points[used], normals[used], remap[faces]
    s, top = flow(points)
    streak = 0.45 * noise(s * 420, 4) + 0.35 * noise(s * 950, 5) + 0.20 * noise(s * 1900, 6)
    shade = (0.55 + 1.05 * streak) * (0.72 + 0.28 * smoothstep(0.0, 0.012, hairline(points)))
    tone_hair = np.array(hair) * shade[:, None]
    body.add(points + sink, faces, normals, lambda p: tone_hair, (0.50, 0.30), 'cabeca')
