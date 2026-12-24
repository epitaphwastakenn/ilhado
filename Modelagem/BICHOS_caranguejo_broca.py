from BICHOS_fundo import *

pernas = (('1', (0.5, 0.84, 0.3), (1.02, 1.2, 0.62), (1.3, 0.0, 0.92)), ('2', (0.55, 0.82, 0.0), (1.16, 1.24, 0.02), (1.5, 0.0, 0.04)), ('3', (0.5, 0.84, -0.3), (1.0, 1.18, -0.6), (1.26, 0.0, -0.92)))
eixo = unit(vec(0, 0.62, -1))


class Casca(Model):
    def at(self, bone):
        return self.bones[bone][0]

    def wear(self, label, pile):
        self.part(label, pile)
        return self


def corpo_broca():
    body = Casca('caranguejo_broca')
    body.bone('corpo', (0, 0.92, 0))
    body.bone('casco', (0, 1.02, -0.22), 'corpo')
    for s, e in lados:
        for n, hip, knee, foot_ in pernas:
            body.bone('coxa' + n + e, (s * hip[0], hip[1], hip[2]))
            body.bone('canela' + n + e, (s * knee[0], knee[1], knee[2]), 'coxa' + n + e)
    for s, e in lados:
        body.bone('olho' + e, (s * 0.13, 1.12, 0.5), 'corpo')
        body.bone('mandibula' + e, (s * 0.1, 0.84, 0.6), 'corpo')
    body.bone('bracoE', (-0.46, 0.9, 0.42), 'corpo')
    body.bone('antebracoE', (-0.98, 0.94, 0.7), 'bracoE')
    body.bone('pincaE', (-0.9, 1.05, 1.08), 'antebracoE')
    body.bone('bracoD', (0.46, 0.9, 0.42), 'corpo')
    body.bone('antebracoD', (0.92, 1.0, 0.62), 'bracoD')
    body.bone('broca', (0.72, 0.98, 1.24), 'antebracoD')
    return body


def carcaca(body, seed=1):
    m = Massa(0.0165, 0.05)
    m.on('pele', pele)
    m.ball((0, 0.93, 0.06), (0.62, 0.24, 0.52), 'corpo', 0.08)
    m.ball((0, 1.02, 0.12), (0.46, 0.2, 0.42), 'corpo', 0.1)
    m.ball((0.3, 1.02, 0.2), (0.2, 0.14, 0.24), 'corpo', 0.06, None, True)
    m.ball((0, 0.8, 0.1), (0.42, 0.18, 0.42), 'corpo', 0.08)
    m.cone((0.62, 0.95, 0.05), (0.45, 0.96, 0.43), 0.06, 0.06, 'corpo', 0.06, True)
    m.cone((0.45, 0.96, 0.43), (0.0, 1.0, 0.57), 0.06, 0.065, 'corpo', 0.06, True)
    for s, e in lados: m.ball((s * 0.13, 1.1, 0.53), (0.075, 0.07, 0.08), 'corpo', 0.03, cut=True)
    m.ball((0, 0.86, 0.6), (0.2, 0.1, 0.12), 'corpo', 0.03, cut=True)
    m.stain('pele', clara, ragged(lambda p: 0.84 - p[:, 1], seed, 0.14, 0.02))
    m.stain('pele', escura, ragged(any_of(inside(*pair(brush((0.3, 1.14, 0.14), (0.16, 0.1, 0.16)))), inside(brush((0, 1.2, 0.36), (0.14, 0.09, 0.12))), inside(*pair(brush((0.6, 0.98, 0.0), (0.1, 0.08, 0.2))))), seed + 1, 0.13, 0.03))
    m.stain('pele', 'DeepMaw', inside(brush((0, 0.86, 0.58), (0.215, 0.115, 0.12))))
    pile = m.mesh(2300, fine=4)
    for s in (-1, 1):
        for x, z, d, long in ((0.6, 0.2, (1, 0.25, 0.4), 0.16), (0.54, 0.36, (0.8, 0.3, 0.7), 0.17), (0.4, 0.47, (0.5, 0.3, 1), 0.14), (0.24, 0.55, (0.25, 0.35, 1), 0.12), (0.63, 0.02, (1, 0.2, 0.0), 0.13)):
            spot = onto(m, (0, 0.96, 0.1), (s * x, 0, z - 0.1), -0.02, 0.9)[0]
            d = unit(vec(s * d[0], d[1], d[2]))
            pile.spike(spot, spot + d * long, 0.045, escura, 'corpo', 7, (0, 0.012, 0.01))
    return m, pile


def perna(pile, body, s, n, seed):
    e = 'E' if s < 0 else 'D'
    a, b, c = body.at('coxa' + n + e), body.at('canela' + n + e), next(vec(s * f[0], f[1], f[2]) for q, h, j, f in pernas if q == n)
    m = Massa(0.0135, 0.03)
    m.on('pele', pele)
    m.ball(a, (0.095, 0.085, 0.085), 'coxa' + n + e, 0.04)
    m.cone(a, b, 0.07, 0.082, 'coxa' + n + e, 0.03)
    m.ball(mix(a, b, 0.62) + (0, 0.02, 0), (0.1, 0.075, 0.075), 'coxa' + n + e, 0.05)
    m.cone(b, mix(b, c, 0.34), 0.068, 0.078, 'canela' + n + e, 0.004)
    m.cone(mix(b, c, 0.34), mix(b, c, 0.74), 0.078, 0.038, 'canela' + n + e, 0.02)
    out = unit(vec(c[0] - a[0], 0, c[2] - a[2]))
    m.stain('pele', 'DeepMaw', inside(brush(b + (0, 0.0, 0), (0.072, 0.072, 0.072))))
    m.stain('pele', escura, ragged(along(b, c, 0.5, 2), seed, 0.08, 0.02))
    pile.join(m.mesh(300, fine=5))
    pile.spike(mix(b, c, 0.72), c + (0, 0.004, 0), 0.04, 'DeepBlack', 'canela' + n + e, 7, tuple(out * 0.035), 70, False, 3)
    for t, long in ((0.35, 0.09), (0.62, 0.12), (0.86, 0.13)):
        q = mix(a, b, t) + (0, 0.062, 0)
        pile.spike(q, q + unit(vec(out[0] * 0.25, 1, out[2] * 0.25)) * long, 0.028, escura, 'coxa' + n + e, 6)
    for t in (0.18, 0.42):
        q = mix(b, c, t) + out * 0.055
        pile.spike(q, q + unit(out + vec(0, 0.25, 0)) * 0.095, 0.026, escura, 'canela' + n + e, 6)
    return pile


def pinca(pile, body, seed=1):
    a, b, p = body.at('bracoE'), body.at('antebracoE'), body.at('pincaE')
    o = p - vec(-0.72, 1.14, 1.16)
    Q = lambda x, y, z: vec(x, y, z) + o
    m = Massa(0.0145, 0.035)
    m.on('pele', pele)
    m.ball(a, (0.12, 0.11, 0.11), 'bracoE', 0.04)
    m.cone(a, b, 0.09, 0.115, 'bracoE', 0.04)
    m.ball(b, (0.125, 0.12, 0.12), 'antebracoE', 0.01)
    palm = Q(-0.76, 1.03, 1.06)
    m.cone(b, palm, 0.09, 0.15, 'antebracoE', 0.04)
    m.ball(palm + (0, 0, 0.02), (0.15, 0.195, 0.25), 'antebracoE', 0.05, euler(-6, 10))
    m.chain([Q(-0.75, 0.92, 1.18), Q(-0.71, 0.875, 1.42), Q(-0.62, 0.92, 1.62), Q(-0.55, 1.0, 1.74)], [0.105, 0.09, 0.055, 0.014], 'antebracoE', 0.05)
    m.stain('pele', escura, ragged(any_of(inside(brush(palm + (0, 0.16, 0), (0.12, 0.09, 0.2))), inside(brush(mix(a, b, 0.7) + (0, 0.1, 0), (0.12, 0.07, 0.12)))), seed, 0.1, 0.025))
    m.stain('pele', 'DeepMaw', inside(brush(b, (0.128, 0.126, 0.126))))
    m.stain('pele', 'DeepBlack', ragged(lambda q: q[:, 2] - 1.4 - o[2], seed, 0.08, 0.015))
    pile.join(m.mesh(820, fine=5))
    f = Massa(0.0135, 0.03)
    f.on('pele', pele)
    f.chain([p + (0, -0.02, -0.02), Q(-0.71, 1.185, 1.36), Q(-0.63, 1.17, 1.58), Q(-0.55, 1.07, 1.74)], [0.092, 0.08, 0.052, 0.014], 'pincaE', 0.05)
    f.stain('pele', 'DeepBlack', ragged(lambda q: q[:, 2] - 1.4 - o[2], seed + 1, 0.08, 0.015))
    pile.join(f.mesh(300, fine=5))
    for i in range(4):
        z = 1.32 + i * 0.09
        pile.sphere(Q(-0.71 + i * 0.03, 0.965 + 0.012 * i * i * 0.6, z), (0.028, 0.034, 0.034), clara, 'antebracoE', None, 4, 7)
        pile.sphere(Q(-0.7 + i * 0.03, 1.115 - 0.004 * i * i, z + 0.03), (0.026, 0.03, 0.032), clara, 'pincaE', None, 4, 7)
    for q, d in (((-0.9, 1.12, 0.98), (-1, 0.5, 0.1)), ((-0.88, 1.2, 1.08), (-0.7, 1, 0.1)), ((-0.8, 1.24, 0.96), (-0.2, 1, 0))):
        spot = onto(m, palm, Q(*q) - palm, -0.015, 0.4)[0]
        pile.spike(spot, spot + unit(vec(*d)) * 0.12, 0.038, escura, 'antebracoE', 7)
    colonia(pile, m, palm + (-0.05, 0, 0), (-1, 0.1, 0.0), 0.11, 5, (0.02, 0.036), 'antebracoE', seed + 11)
    return m, pile


def furadeira(pile, body, seed=1):
    a, b, c = body.at('bracoD'), body.at('antebracoD'), body.at('broca')
    m = Massa(0.0145, 0.035)
    m.on('pele', pele)
    m.ball(a, (0.12, 0.11, 0.11), 'bracoD', 0.04)
    m.cone(a, b, 0.09, 0.12, 'bracoD', 0.04)
    m.ball(b, (0.13, 0.125, 0.125), 'antebracoD', 0.01)
    d = unit(c - b)
    m.cone(b, b + d * 0.28, 0.12, 0.2, 'antebracoD', 0.04)
    for i in range(6):
        t = i * math.tau / 6 + 0.3
        frame = facing(d)
        o = frame @ vec(math.cos(t), math.sin(t), 0)
        m.cone(b + d * 0.2 + o * 0.15, b + d * (0.4 + 0.06 * (i % 2)) + o * 0.23, 0.06, 0.02, 'antebracoD', 0.03)
    m.stain('pele', 'DeepMaw', inside(brush(b, (0.133, 0.13, 0.13))))
    m.stain('pele', escura, ragged(along(b, c, 0.45, 2), seed, 0.08, 0.02))
    pile.join(m.mesh(760, fine=5))
    frame = facing(d)
    at = lambda x, y, z: b + frame @ vec(x, y, z)
    size = np.linalg.norm(c - b)
    ring = lambda z0, z1, r0, r1, tone, n=14, bone='antebracoD', crease=35: pile.tube([at(0, 0, z0), at(0, 0, z1)], [r0, r1], tone, bone, n, crease)
    ring(0.2, size - 0.06, 0.21, 0.21, 'MetalPlateDark')
    ring(0.29, 0.335, 0.235, 0.235, 'Rust')
    ring(0.36, 0.43, 0.222, 0.222, 'Hazard')
    ring(size - 0.12, size - 0.06, 0.245, 0.245, 'Rust')
    ring(size - 0.06, size - 0.015, 0.18, 0.18, 'MetalDark')
    for i in range(8):
        t = math.tau * i / 8
        o = vec(math.cos(t), math.sin(t), 0)
        spot = at(*(o * 0.245 + vec(0, 0, size - 0.09)))
        pile.tube([spot, spot + frame @ (o * 0.016)], [0.0165, 0.0165], 'MetalLight', 'antebracoD', 6, 30)
    for i in range(7):
        t = math.tau * (i + 0.5) / 14 * 2
        o = vec(math.cos(t), math.sin(t), 0)
        u = vec(-math.sin(t), math.cos(t), 0)
        q = [at(*(o * 0.2265 + u * 0.038 + vec(0, 0, 0.365))), at(*(o * 0.2265 - u * 0.005 + vec(0, 0, 0.365))), at(*(o * 0.2265 - u * 0.055 + vec(0, 0, 0.425))), at(*(o * 0.2265 - u * 0.01 + vec(0, 0, 0.425)))]
        q += [v - frame @ o * 0.012 for v in q]
        faces = [(0, 1, 2), (0, 2, 3), (4, 6, 5), (4, 7, 6), (0, 4, 5), (0, 5, 1), (1, 5, 6), (1, 6, 2), (2, 6, 7), (2, 7, 3), (3, 7, 4), (3, 4, 0)]
        if np.cross(q[1] - q[0], q[2] - q[0]) @ (frame @ o) < 0: faces = [f[::-1] for f in faces]
        pile.raw(q, faces, 'Black', 'antebracoD')
    pile.tube([at(0.0, 0.2, 0.22), at(0.02, 0.33, 0.27), at(0.0, 0.35, 0.44), at(0, 0.22, 0.54)], [0.03, 0.03, 0.03, 0.03], 'Rubber', 'antebracoD', 7)
    pile.tube([at(0.15, 0.15, 0.22), at(0.24, 0.23, 0.3), at(0.23, 0.22, 0.48), at(0.16, 0.15, 0.56)], [0.017] * 4, 'CopperWorn', 'antebracoD', 6)
    return m, pile


def broca(pile, body):
    c, b = body.at('broca'), body.at('antebracoD')
    frame = facing(vec(-0.12, -0.02, 1))
    at = lambda x, y, z: c + frame @ vec(x, y, z)
    pile.tube([at(0, 0, -0.02), at(0, 0, 0.06), at(0, 0, 0.1)], [0.135, 0.135, 0.1], 'MetalDark', 'broca', 10, 30)
    long, wide = 1.24, 0.285
    pile.tube([at(0, 0, z) for z in (0.08, 0.38, 0.76, 1.08, long)], [0.14, 0.13, 0.09, 0.045, 0.008], 'MetalPlate', 'broca', 9, 40)
    for start in (0, math.pi):
        rows, tips = [], []
        count = 30
        for i in range(count + 1):
            t = i / count
            a = start + t * math.tau * 2.1
            z = 0.12 + t * 1.02
            r = wide * (1 - t) ** 0.72 + 0.024
            core = 0.115 * (1 - t) + 0.004
            o = vec(math.cos(a), math.sin(a), 0)
            rows.append([at(*(o * core + vec(0, 0, z - 0.012))), at(*(o * (core + r) / 2 + vec(0, 0, z + 0.004))), at(*(o * r + vec(0, 0, z + 0.03)))])
            if i % 3 == 1 and i < count - 2: tips.append((o, r, z, a))
        pile.sheet(rows, 'MetalLight', 'broca', 0.036, 50, 'MetalPlateDark')
        for o, r, z, a in tips:
            u = vec(-math.sin(a), math.cos(a), 0)
            spot = at(*(o * (r - 0.012) + vec(0, 0, z + 0.03)))
            pile.spike(spot, spot + frame @ unit(o * 0.75 + u * 0.35 + vec(0, 0, 0.75)) * 0.082, 0.028, 'Hazard', 'broca', 5, (0, 0, 0), 30, False, 1, 1.0, 0.3)
    return pile


def bujao(pile, glow, body, seed=1):
    base = body.at('casco')
    frame = facing(eixo)
    at = lambda x, y, z: base + frame @ vec(x, y, z)
    tone = 'Verdigris'
    pile.tube([at(0, 0, z) for z in (-0.12, 0.0, 0.08, 0.62, 0.78)], [0.4, 0.46, 0.475, 0.44, 0.39], 'MetalPlateDark', 'casco', 18, 34, 1.0, (0, 1, 0), False)
    pile.tube([at(0, 0, z) for z in (0.78, 0.62, 0.2)], [0.35, 0.37, 0.36], 'DeepBlack', 'casco', 18, 60, 1.0, (0, 1, 0), False)
    def aro(z0, z1, r, tone_, inner):
        n = 18
        pts, faces = [], []
        for z, q in ((z0, inner), (z0, r), (z1, r), (z1, inner)):
            for k in range(n): pts.append(at(math.cos((k + 0.5) * math.tau / n) * q, math.sin((k + 0.5) * math.tau / n) * q, z))
        for i in range(4):
            for k in range(n):
                a, b, c, d = i * n + k, i * n + (k + 1) % n, ((i + 1) % 4) * n + k, ((i + 1) % 4) * n + (k + 1) % n
                faces += [(a, b, d), (a, d, c)]
        q = [vec(*p) for p in pts]
        n0 = np.cross(q[n + 1] - q[n], q[2 * n] - q[n]) @ (q[n] - at(0, 0, z0))
        if n0 < 0: faces = [f[::-1] for f in faces]
        pile.raw(pts, faces, tone_, 'casco', 30)
    aro(-0.02, 0.05, 0.53, 'Rust', 0.44)
    aro(0.06, 0.13, 0.53, 'MetalPlateDark', 0.44)
    aro(0.4, 0.45, 0.485, 'Rust', 0.42)
    aro(0.72, 0.8, 0.45, 'Rust', 0.345)
    for i in range(12):
        t = math.tau * (i + 0.5) / 12
        o = vec(math.cos(t), math.sin(t), 0)
        if o[1] < -0.75: continue
        pile.tube([at(*(o * 0.495 + vec(0, 0, -0.045))), at(*(o * 0.495 + vec(0, 0, 0.16)))], [0.022, 0.022], 'MetalLight', 'casco', 6, 30)
    for i in range(9):
        t = math.radians(i * 40 + 8)
        if math.sin(t) < -0.5: continue
        q = []
        for z, turn in ((0.2, 0.0), (0.33, 0.24)):
            for w in (0, 0.2):
                r = 0.475 - (z - 0.08) / 0.54 * 0.035
                q.append((math.cos(t + turn + w) * (r + 0.012), math.sin(t + turn + w) * (r + 0.012), z))
        q = [at(*p) for p in q]
        axis = lambda p: unit(p - at(0, 0, 0.26))
        mid = [mix(q[0], q[1], 0.5), mix(q[2], q[3], 0.5)]
        pts = q + [p + axis(p) * 0.012 for p in mid]
        faces = [(0, 4, 5), (0, 5, 2), (4, 1, 3), (4, 3, 5)]
        if np.cross(pts[4] - pts[0], pts[5] - pts[0]) @ axis(pts[0]) < 0: faces = [f[::-1] for f in faces]
        pile.raw(pts, faces, 'Hazard', 'casco', 60)
    wheel = at(0, 0.56, 0.27)
    up = frame @ vec(0, 1, 0)
    pile.tube([at(0, 0.44, 0.27), wheel], [0.055, 0.04], 'CopperWorn', 'casco', 8, 30)
    turn = facing(up)
    loop = [wheel + turn @ vec(math.cos(math.tau * i / 14) * 0.13, math.sin(math.tau * i / 14) * 0.13, 0.03) for i in range(15)]
    pile.tube(loop, [0.02] * 15, 'ClothRed', 'casco', 6, 70, 1.0, tuple(up), False)
    for i in range(3):
        o = turn @ vec(math.cos(i * math.tau / 3), math.sin(i * math.tau / 3), 0)
        pile.tube([wheel + up * 0.03, wheel + up * 0.03 + o * 0.12], [0.015, 0.013], 'ClothRed', 'casco', 5)
    pile.tube([wheel, wheel + up * 0.055], [0.03, 0.03], 'MetalLight', 'casco', 6, 30)
    side = at(0.44, 0.1, 0.3)
    pile.tube([side, at(0.62, 0.14, 0.3), at(0.68, 0.16, 0.38), at(0.68, 0.16, 0.6)], [0.07, 0.07, 0.07, 0.07], 'MetalPlate', 'casco', 9, 40)
    pile.tube([at(0.68, 0.16, 0.56), at(0.68, 0.16, 0.62)], [0.095, 0.095], 'Rust', 'casco', 9, 30)
    pile.tube([at(0.68, 0.16, 0.6201), at(0.68, 0.16, 0.6202)], [0.05, 0.05], 'Black', 'casco', 9, 30)
    m = Massa(0.0165, 0.05)
    m.on('mole', 'DeepMaw')
    for i, (z, r) in enumerate(((0.5, 0.3), (0.66, 0.31), (0.8, 0.285), (0.93, 0.235), (1.04, 0.17), (1.13, 0.1))): m.ball(at(0, 0.0 - 0.015 * i, z), (r, r, 0.085), 'casco', 0.03, frame)
    m.stain('mole', 'CharTongue', lambda p: np.sin(((p - base) @ (frame @ vec(0, 0, 1))) * math.tau / 0.137 + 1.1) - 0.72)
    soft = m.mesh(620)
    pile.join(soft)
    for i in range(9):
        a = i * 2.4
        z = 0.84 + 0.035 * i * 0.7
        o = vec(math.cos(a), math.sin(a), 0.0)
        spot, n = onto(m, at(0, 0, z), frame @ o, 0.0, 0.6)
        glow.sphere(spot, (0.03, 0.03, 0.014), 'DeepGlow', 'casco', facing(n), 4, 8)
    return m, at, frame


def rosto(pile, glow, body, seed=1):
    for s, e in lados:
        o = body.at('olho' + e)
        tip = o + (s * 0.055, 0.17, 0.1)
        pile.tube([o - (0, 0.03, 0.02), mix(o, tip, 0.5) + (0, 0.0, 0.02), tip], [0.036, 0.027, 0.034], escura, 'olho' + e, 7)
        pile.sphere(tip + (0, 0.02, 0.01), (0.056, 0.06, 0.056), 'DeepBlack', 'olho' + e, None, 6, 10)
        glow.sphere(tip + (s * 0.006, 0.024, 0.044), (0.036, 0.04, 0.025), 'DeepGlow', 'olho' + e, euler(0, s * 10), 5, 10)
        q = body.at('mandibula' + e)
        pile.tube([q + (s * 0.07, 0.03, -0.03), q + (s * 0.075, -0.05, 0.09), q + (s * 0.03, -0.14, 0.12), q + (-s * 0.045, -0.185, 0.1)], [0.056, 0.056, 0.042, 0.014], pele, 'mandibula' + e, 8)
        pile.tube([q + (s * 0.15, 0.03, -0.04), q + (s * 0.19, -0.05, 0.05), q + (s * 0.15, -0.13, 0.09), q + (s * 0.06, -0.2, 0.09)], [0.045, 0.042, 0.03, 0.01], escura, 'mandibula' + e, 7)
        for i, u in enumerate((0.25, 0.5, 0.75)): pile.spike(mix(q + (s * 0.075, -0.05, 0.09), q + (s * 0.03, -0.14, 0.12), u) + (-s * 0.03, 0, 0.02), mix(q + (s * 0.075, -0.05, 0.09), q + (s * 0.03, -0.14, 0.12), u) + (-s * 0.085, -0.02, 0.045), 0.0155, 'CharTeeth', 'mandibula' + e, 5)
        pile.tube([(s * 0.23, 1.0, 0.54), (s * 0.34, 1.16, 0.78), (s * 0.55, 1.28, 0.96), (s * 0.8, 1.24, 1.06)], [0.022, 0.014, 0.01, 0.004], escura, 'corpo', 5)
    pile.sphere((0, 0.85, 0.555), (0.13, 0.06, 0.07), 'CharMouth', 'corpo', None, 5, 10)
    glow.sphere((0, 0.85, 0.6), (0.05, 0.022, 0.03), 'DeepGlow', 'corpo', None, 5, 9)
    return pile


def caranguejo(body, seed=1):
    pile, glow = Pile(), Pile()
    m, p = carcaca(body, seed)
    pile.join(p)
    for s in (-1, 1):
        for n, *_ in pernas: perna(pile, body, s, n, seed + int(n) + s)
    pinca(pile, body, seed)
    furadeira(pile, body, seed)
    broca(pile, body)
    sm, at, frame = bujao(pile, glow, body, seed)
    rosto(pile, glow, body, seed)
    colonia(pile, m, (0.3, 1.5, 0.3), (0.1, -1, 0), 0.17, 9, (0.026, 0.05), 'corpo', seed + 3)
    colonia(pile, m, (-0.42, 1.5, 0.05), (-0.05, -1, 0), 0.13, 6, (0.024, 0.045), 'corpo', seed + 4)
    for i, (a, z, size) in enumerate(((60, 0.25, 0.06), (72, 0.3, 0.045), (50, 0.33, 0.04), (118, 0.5, 0.065), (106, 0.56, 0.045), (128, 0.57, 0.05), (150, 0.2, 0.05), (160, 0.26, 0.038), (30, 0.55, 0.05), (20, 0.5, 0.036))):
        t = math.radians(a)
        r = 0.475 - (z - 0.08) / 0.54 * 0.035
        craca(pile, at(math.cos(t) * r, math.sin(t) * r, z), frame @ vec(math.cos(t), math.sin(t), 0), size, 'casco', seed + i)
    for i, (a, z) in enumerate(((172, 0.1), (195, 0.2), (8, 0.1), (-12, 0.18), (140, 0.62), (100, 0.7), (60, 0.66))):
        t = math.radians(a)
        o = frame @ vec(math.cos(t), math.sin(t), 0)
        q = at(math.cos(t) * 0.5, math.sin(t) * 0.5, z)
        out = unit(vec(o[0], 0, o[2] - 0.3))
        alga(pile, [q, q + o * 0.05 + vec(0, -0.08, 0), q + out * 0.12 + vec(0, -0.3, 0), q + out * 0.1 + vec(0, -0.52 - 0.1 * (i % 3), 0)], 0.1, 'KelpDark' if i % 2 else 'KelpLight', 'casco', 0.01, 0.4, seed + i, tuple(out))
    return pile, glow


def modelo():
    body = corpo_broca()
    pile, glow = caranguejo(body, 1)
    body.wear('Corpo', pile)
    body.wear('Olhos', glow)
    return body


if __name__ == '__main__':
    from DEADZONE_base import args
    options = args()
    body = modelo()
    for n, p, _ in body.parts: print(n, len(p.faces))
    if 'exporta' in options:
        made = body.build()
        export('BICHOS/caranguejo_broca', made)
    else: mostra('broca', [(body, {}, 1.75, 0, 22, None), (body, {}, -1.85, 0, 215, None)], size=(1900, 900), look=(0, 0.95, 0.2), eye=(0, 1.9, 9.2), lens=50)
