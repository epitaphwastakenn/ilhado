from FAUNA_kit import *

f = Bicho('caranguejo', 512)
f.bone('corpo', (0, 0.062, 0))
f.bone('olhoE', (-0.024, 0.08, 0.052), 'corpo', True)
f.bone('braco1E', (-0.06, 0.055, 0.045), 'corpo', True).bone('braco2E', (-0.1, 0.06, 0.082), 'braco1E', True).bone('pincaE', (-0.088, 0.058, 0.118), 'braco2E', True).bone('dedoE', (-0.083, 0.072, 0.135), 'pincaE', True)
f.bones['dedoD'] = (vec(0.082, 0.08, 0.146), 'pincaD')
rows = [(0.03, 0.078, 0.155), (0.006, 0.026, 0.168), (-0.02, -0.03, 0.163), (-0.043, -0.082, 0.142)]
for i, (z0, z1, x) in enumerate(rows):
    k = str(i + 1)
    f.bone('perna%sE' % k, (-0.062, 0.055, z0), 'corpo', True).bone('canela%sE' % k, (-0.062 - (x - 0.062) * 0.52, 0.096, mix((0, 0, z0), (0, 0, z1), 0.5)[2]), 'perna%sE' % k, True).bone('pata%sE' % k, (-0.062 - (x - 0.062) * 0.86, 0.05, mix((0, 0, z0), (0, 0, z1), 0.85)[2]), 'canela%sE' % k, True)
    for s, e in lados: f.leg(k + e, 'perna%s%s' % (k, e), 'canela%s%s' % (k, e), 'pata%s%s' % (k, e), (s * x, 0, z1), (0, 1, 0))
shell, wine, cream = (232, 82, 34), (150, 32, 26), (255, 214, 160)
head = (0, 0.07, 0.03)


def garra(m, s, big):
    e = 'D' if s > 0 else 'E'
    c = vec(s * 0.09, 0.06, 0.122)
    m.cone((s * 0.056, 0.056, 0.044), (s * 0.1, 0.06, 0.082), 0.0125, 0.0165 * big ** 0.5, 'braco1' + e, 0.008)
    m.cone((s * 0.1, 0.06, 0.082), (s * 0.092, 0.059, 0.108), 0.0155 * big ** 0.5, 0.0135 * big ** 0.5, 'braco2' + e, 0.005)
    m.ball(c + (0, 0.0035 * big, 0.012 * big), (0.0155 * big, 0.0195 * big, 0.026 * big), 'pinca' + e, 0.006)
    m.cone(c + (0, -0.006 * big, 0.026 * big), c + (-s * 0.006 * big, 0.001, 0.063 * big), 0.0095 * big, 0.0028, 'pinca' + e, 0.01)


def make(f):
    m = f.massa(0.0032, 0.0075)
    m.ball((0, 0.066, 0.0), (0.084, 0.03, 0.06), 'corpo', 0.02)
    m.ball((0, 0.056, 0.008), (0.07, 0.027, 0.055), 'corpo', 0.02)
    m.ball((0.05, 0.07, 0.024), (0.036, 0.02, 0.03), 'corpo', 0.02, None, True)
    for k in range(4): m.cone((0.066 + k * 0.006, 0.07, 0.046 - k * 0.015), (0.08 + k * 0.0055, 0.073, 0.057 - k * 0.018), 0.008, 0.002, 'corpo', 0.006, True)
    for x in (0.008, 0.045): m.cone((x, 0.074, 0.05), (x * 1.06, 0.077, 0.067), 0.008, 0.002, 'corpo', 0.006, True)
    for i, (z0, z1, x) in enumerate(rows):
        k = str(i + 1)
        knee, low = f.bones['canela%sD' % k][0], f.bones['pata%sD' % k][0]
        m.cone((0.056, 0.055, z0), knee, 0.0105, 0.0108, 'perna%sD' % k, 0.008, True)
        m.cone(knee, low, 0.0095, 0.007, 'canela%sD' % k, 0.003, True)
        m.cone(low, (x, 0.002, z1), 0.0068, 0.0018, 'pata%sD' % k, 0.003, True)
    garra(m, 1, 1.5)
    garra(m, -1, 1.02)
    m.cone((0.022, 0.078, 0.048), (0.026, 0.108, 0.054), 0.0055, 0.0062, 'olhoD', 0.004, True)
    body = f.malha(m, 4300, None, False)

    def tone(p, n):
        x, y, z = p.T
        ax = np.abs(x)
        out = tinge(flat(p, shell), (255, 130, 50), ramp(0.3, 0.75, grain(p, 60, 3)) * 0.55)
        carapace = (ax < 0.095) * (np.abs(z) < 0.07) * (y > 0.055)
        out = tinge(out, wine, carapace * ramp(0.3, 0.9, n[:, 1]) * ramp(0.35, 0.75, grain(p, 38, 8)) * 0.7)
        spots = np.minimum.reduce([np.hypot(ax - a, z - b) - r for a, b, r in ((0.02, -0.024, 0.0048), (0.042, -0.008, 0.0038), (0.0, 0.006, 0.0045), (0.058, 0.02, 0.003), (0.03, 0.018, 0.0032), (0.052, -0.03, 0.0032))])
        out = tinge(out, cream, ramp(0.0012, -0.0012, spots) * carapace * (n[:, 1] > 0.4))
        out = tinge(out, wine, ramp(0.0016, 0.0006, np.abs(np.hypot(ax * 0.9, (z + 0.085) * 1.1) - 0.078)) * carapace * (n[:, 1] > 0.4) * 0.8)
        out = tinge(out, cream, ramp(-0.2, -0.75, n[:, 1]) * ramp(0.03, 0.04, y) * 0.9)
        belly = (ax < 0.03) * (n[:, 1] < -0.6) * (y > 0.02) * (z < 0.02)
        out = tinge(out, (200, 130, 90), belly * line(np.sin(z * 420), 0.25) * 0.8)
        leg = (ax > 0.09) * (y < 0.11) * (z < 0.09)
        out = tinge(out, (255, 196, 120), leg * line(y - 0.088, 0.008) * 0.6)
        out = tinge(out, (54, 22, 22), leg * ramp(0.022, 0.008, y) * 0.85)
        claw = (z > 0.165) * (ax > 0.05)
        out = tinge(out, (60, 24, 26), claw * ramp(0.168, 0.182, z) * 0.9)
        out = tinge(out, (80, 30, 24), (ax < 0.016) * (z > 0.05) * ramp(0.064, 0.058, y) * (y > 0.04) * (line(x, 0.0016) + line(ax - 0.011, 0.0016)))
        out = tinge(out, (255, 170, 110), (y > 0.082) * (np.hypot(ax - 0.025, z - 0.052) < 0.012) * 0.7)
        return out * (0.86 + 0.28 * grain(p, 330, 5))[:, None]
    f.layer(body, tone)
    d = f.massa(0.0026, 0.0075)
    for s, big in ((1, 1.5), (-1, 1.02)):
        e = 'D' if s > 0 else 'E'
        c = vec(s * 0.09, 0.06, 0.122)
        d.chain([c + (0, 0.0145 * big, 0.022 * big), c + (-s * 0.002, 0.0195 * big, 0.044 * big), c + (-s * 0.006 * big, 0.006 * big, 0.064 * big)], [0.0082 * big, 0.0066 * big, 0.0022], 'dedo' + e, 0.004)
    f.layer(f.malha(d, 420, None, False), lambda p, n: tinge(flat(p, shell), (54, 22, 24), ramp(0.155, 0.176, p[:, 2])) * (0.88 + 0.24 * grain(p, 330, 5))[:, None], 1.2)
    teeth = Pile()
    for s, big in ((1, 1.5), (-1, 1.02)):
        e = 'D' if s > 0 else 'E'
        c = vec(s * 0.09, 0.06, 0.122)
        for k in range(3): ponta(teeth, c + (-s * 0.002 * k, -0.001 * big + 0.0006 * k, (0.032 + 0.009 * k) * big), c + (-s * 0.002 * k, 0.0058 * big, (0.033 + 0.009 * k) * big), 0.0036 * big, 'pinca' + e, 4)
    f.layer(teeth, lambda p, n: flat(p, (255, 226, 190)), 1)
    f.olho((0.0265, 0.114, 0.0555), 0.0102, (0.35, 0.1, 1), ((40, 30, 34), (16, 12, 16)), 0.62, (250, 244, 232), None, bone='olhoD', share=0.72, shine=0.24)
    f.lids = {}


f.esculpe(make)


def olhos(t, k=1.0):
    return dict(olhoE=(12 * k * onda(t, 2, 0.1), 0, 14 * k * onda(t, 3)), olhoD=(12 * k * onda(t, 3, 0.4), 0, 14 * k * onda(t, 2, 0.6)))


def garras(one=0, two=0, left=None, snap=(0, 0), lift=0):
    return dict(braco1D=(one, 0, lift), braco1E=(one if left is None else left, 0, -lift), braco2D=(two, 0, 0), braco2E=(two, 0, 0), dedoD=(-snap[0], 0, 0), dedoE=(-snap[1], 0, 0))


def parado(t):
    b = onda(t, 2)
    tap = max(0, onda(t, 8)) * (0.6 < t < 0.85)
    return Pose((0, -0.004 + 0.0015 * b, 0), {**olhos(t), **garras(-4 + 2 * b, 3, None, (10 * max(0, onda(t, 3)), 14 * max(0, onda(t, 4, 0.3)))), 'corpo': (0.8 * b, 0, 0)}, {'1D': (0, 0.014 * tap, 0), '1E': (0, 0.014 * max(0, onda(t, 8, 0.5)) * (0.6 < t < 0.85), 0)})


f.clip('parado', 3.4, [parado(i / 60) for i in range(60)], True)
phases = {'1E': 0.0, '2E': 0.5, '3E': 0.08, '4E': 0.58, '1D': 0.45, '2D': 0.95, '3D': 0.53, '4D': 0.03}


def de_lado(stride, seconds, count, duty, lift, drop, wave):
    out = []
    for i in range(count):
        t = i / count
        feet = {}
        for name, start in phases.items():
            shift, _ = passo(t - start, duty, stride, lift, 0)
            feet[name] = (-shift[2], shift[1], 0)
        pose = Pose((0, drop + 0.003 * onda(t, 2), 0), {**garras(-14 + 4 * onda(t, 2), 4, -14 - 4 * onda(t, 2), (12, 12), 4), 'corpo': (0, 0, wave * onda(t, 2, 0.2)), 'olhoE': (-10, 0, -8 * onda(t, 2)), 'olhoD': (-10, 0, -8 * onda(t, 2))}, feet)
        pose.giro = 90
        out.append(pose)
    return out


f.clip('andar', 0.1 / 0.7, de_lado(0.1, 0, 16, 0.6, 0.02, -0.002, 2), True, 0.1)
f.clip('correr', 0.2 / 2.6, de_lado(0.2, 0, 14, 0.46, 0.026, 0.004, 4), True, 0.2)


def comer(t):
    a, b = max(0, onda(t, 2)), max(0, onda(t, 2, 0.5))
    pose = Pose((0, -0.012, 0), {**olhos(t, 0.6), 'corpo': (4, 0, 0), 'braco1D': (16 - 34 * a, -26 * a, 0), 'braco1E': (16 - 34 * b, 26 * b, 0), 'braco2D': (4 - 10 * a, -66 * a, 0), 'braco2E': (4 - 10 * b, 66 * b, 0), 'pincaD': (0, -38 * a, 0), 'pincaE': (0, 38 * b, 0), 'dedoD': (-16 * (1 - a), 0, 0), 'dedoE': (-16 * (1 - b), 0, 0)})
    return pose


f.clip('comer', 1.8, f.deita([comer(i / 44) for i in range(44)]), True)


def descansar(t):
    b = onda(t, 2)
    return Pose((0, -0.03 + 0.001 * b, 0), {**garras(4, 0, None, (0, 0)), 'braco1D': (4, -18, 0), 'braco1E': (4, 18, 0), 'braco2D': (0, -44, 0), 'braco2E': (0, 44, 0), 'olhoE': (58 - 20 * max(0, onda(t)), 0, 0), 'olhoD': (58, 0, 0)})


f.clip('descansar', 4.0, f.deita([descansar(i / 32) for i in range(32)]), True)


def pinca(t):
    beat = (t * 4) % 1
    snap = 34 * (1 - ease(min(1, beat / 0.22))) if beat < 0.4 else 34 * ease((beat - 0.4) / 0.6)
    s = onda(t, 2)
    return Pose((0.018 * s, 0.014 + 0.006 * abs(onda(t, 2)), 0), {**olhos(t, 1.2), 'corpo': (-20, 0, 7 * s), 'braco1D': (-58 + 8 * s, 12, 10), 'braco1E': (-58 - 8 * s, -12, -10), 'braco2D': (-26, 0, 0), 'braco2E': (-26, 0, 0), 'pincaD': (-8, -12, 0), 'pincaE': (-8, 12, 0), 'dedoD': (-snap, 0, 0), 'dedoE': (-snap, 0, 0)})


f.clip('pinca', 2.0, [pinca(i / 64) for i in range(64)], True)
f.clip('avisar', 2.0, [pinca(i / 64) for i in range(64)], True)
curl = {}
for i in range(4):
    for s, e in lados: curl.update({'perna%d%s' % (i + 1, e): (0, 0, s * (38 + 6 * i)), 'canela%d%s' % (i + 1, e): (0, 0, -s * 62), 'pata%d%s' % (i + 1, e): (0, 0, -s * 40)})
curl.update(braco1D=(-20, 0, 20), braco1E=(-20, 0, -20), braco2D=(0, -50, 0), braco2E=(0, 50, 0), dedoD=(-14, 0, 0), dedoE=(-14, 0, 0), olhoE=(40, 0, 20), olhoD=(40, 0, -10))
vira = lambda roll: f.chao(Pose((0, 0.03, 0), curl, None, (0, 0, roll), limp=1.0), 0.002)
f.clip('morrer', 1.0, keyed([(0, Pose((0, -0.004, 0))), (0.14, Pose((0, 0.05, 0), garras(-40, 0, None, (30, 30)), None, (0, 0, 40), limp=0.5), quick), (0.36, vira(180), heavy), (0.5, vira(196)), (0.64, vira(170)), (0.78, vira(180)), (1.0, vira(180))], 1.0, 30))

if __name__ == '__main__': f.fim(head, 0.13)
