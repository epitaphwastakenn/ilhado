from BICHOS_fera import *

pena, brilhoPena, pele, ferida, bicoCor = 'Soot', 'ClothBlack', 'MangeSkin', 'MangeSore', 'SteelGrayDark'
quantos = 9


def folha(pile, base, tip, wide, tone, bone, up=(0, 1, 0), thickness=0.005, blunt=0.35, torn=0):
    base, tip = vec(*base), vec(*tip)
    ahead = tip - base
    size = np.linalg.norm(ahead)
    ahead = ahead / size
    side = unit(np.cross(vec(*up), ahead))
    top = np.cross(ahead, side)
    w, h = wide / 2, thickness
    rim = [(-w * 0.5, 0.0), (w * 0.5, 0.0), (w, size * 0.5), (w * blunt, size), (-w * blunt, size * 0.96), (-w, size * 0.45)]
    if torn: rim = [(-w * 0.5, 0.0), (w * 0.5, 0.0), (w, size * 0.42), (w * 0.1, size * 0.5), (w * 0.4, size * 0.88), (-w, size * 0.62)]
    at = lambda x, y, z: base + side * x + ahead * y + top * z
    points = [at(x, y, 0.0) for x, y in rim] + [at(0, size * 0.45, h), at(0, size * 0.45, -h * 0.4)]
    faces = []
    for i in range(6):
        n = (i + 1) % 6
        faces += [(6, i, n), (7, n, i)]
    if np.cross(points[1] - points[0], points[6] - points[0]) @ top < 0: faces = [q[::-1] for q in faces]
    return pile.raw(points, faces, tone, bone)


def corvo(f, n, kind, seed):
    B = lambda name: 'c%d_%s' % (n, name)
    random = sorte.Random(seed)
    f.bone(B('corpo'), (0, 0, 0))
    f.bone(B('cabeca'), (0, 0.035, 0.12), B('corpo'))
    f.bone(B('bico'), (0, 0.068, 0.235), B('cabeca'))
    f.bone(B('pes'), (0, -0.045, -0.01), B('corpo'))
    f.bone(B('dobra'), (0, 0.02, 0.06), B('corpo'))
    f.bone(B('cauda'), (0, 0.0, -0.13), B('corpo'))
    for s, e in lados:
        f.bone(B('asa' + e), (s * 0.052, 0.03, 0.06), B('corpo'))
        f.bone(B('ponta' + e), (s * 0.3, 0.036, 0.075), B('asa' + e))
    m = Massa(0.0078, 0.02)
    m.on('pele', pele)
    m.ball((0, -0.004, 0.0), (0.062, 0.064, 0.14), B('corpo'), 0.03)
    m.ball((0, 0.0, 0.075), (0.052, 0.056, 0.07), B('corpo'), 0.03)
    m.chain([(0, 0.02, 0.1), (0, 0.055, 0.15), (0, 0.078, 0.2)], [0.036, 0.026, 0.025], B('cabeca'), 0.03)
    m.ball((0, 0.084, 0.215), (0.034, 0.033, 0.042), B('cabeca'), 0.018)
    m.ball((0.018, 0.094, 0.232), (0.014, 0.012, 0.016), B('cabeca'), 0.012, None, True)
    if kind == 1: m.ball((0.012, 0.112, 0.2), 0.02, B('cabeca'), 0.012).ball((-0.016, 0.106, 0.188), 0.015, B('cabeca'), 0.01)
    m.stain('pele', ferida, ragged(inside(brush((0, 0.03, 0.15), (0.05, 0.02, 0.05)), brush((0, 0.09, 0.24), (0.034, 0.02, 0.018))), seed, 0.03, 0.006))
    glow = Pile()
    if kind == 2: tumor(m, glow, [((0.02, 0.06, 0.0), 0.034), ((-0.018, 0.056, -0.03), 0.028), ((0.0, 0.062, 0.035), 0.024)], B('corpo'), seed=seed)
    m.cover('pele', 'pena', pena, (B('corpo'),), 0.012)
    m.shapes = [s for s in m.shapes if not (s.layer == 'pena' and s.kind == 'ball' and np.ptp(s.data['s']) < 1e-6)]
    m.on('pena')
    m.cone((0, 0.004, -0.09), (0, 0.004, -0.2), 0.05, 0.022, B('corpo'), 0.03)
    for i in range(9):
        a = i * math.tau / 9
        d = vec(math.cos(a), math.sin(a), 0)
        q = vec(0, 0.012, 0.105) + d * 0.042
        m.cone(q, q + d * 0.026 + (0, 0, 0.032 * (1 if i % 2 else 0.2)), 0.02, 0.004, B('corpo'), 0.012)
    for x, y, z in ((0.035, -0.05, -0.02), (-0.03, -0.055, 0.03), (0.0, -0.058, -0.07), (0.05, 0.03, -0.06), (-0.05, 0.03, -0.05)): m.cone((x, y, z), (x * 1.25, y * 1.25, z - 0.06), 0.022, 0.004, B('corpo'), 0.015)
    if kind == 2: m.ball((0, 0.075, 0.0), (0.05, 0.035, 0.07), B('corpo'), 0.004, None, cut=True)
    if kind == 1: m.ball((-0.055, 0.0, -0.04), (0.035, 0.045, 0.055), B('corpo'), 0.004, None, cut=True)
    if kind == 0: m.ball((0.055, -0.01, 0.0), (0.03, 0.04, 0.05), B('corpo'), 0.004, None, cut=True)
    m.stain('pena', brilhoPena, ragged(lambda p: p[:, 1] - 0.026, seed, 0.05, 0.02))
    pile = m.mesh(420, fine=9)
    c = B('cabeca')
    drop = {0: (0, 0), 1: (0.012, 0), 2: (0, 0)}[kind]
    pile.tube([(0, 0.082, 0.245), (0.002, 0.08, 0.285), (drop[0] * 0.5, 0.07, 0.325), (drop[0], 0.05, 0.352)], [(0.017, 0.019), (0.013, 0.016), (0.009, 0.011), (0.002, 0.003)], bicoCor, c, 6, 50)
    pile.tube([(0, 0.066, 0.24), (0.002, 0.058, 0.28), (0.004, 0.052, 0.322)], [(0.014, 0.008), (0.01, 0.006), (0.002, 0.002)], bicoCor, B('bico'), 6, 50)
    if kind == 1:
        pile.tube([(-0.012, 0.074, 0.236), (-0.035, 0.066, 0.268), (-0.046, 0.05, 0.296)], [(0.011, 0.012), (0.008, 0.009), (0.002, 0.002)], bicoCor, c, 6, 50)
        pile.tube([(-0.014, 0.062, 0.232), (-0.036, 0.05, 0.258), (-0.046, 0.04, 0.276)], [(0.008, 0.006), (0.006, 0.004), (0.002, 0.002)], bicoCor, B('bico'), 6, 50)
    for s in (-1, 1):
        if kind == 1 and s > 0:
            pile.sphere((s * 0.03, 0.09, 0.226), 0.0088, 'RotPale', c, None, 4, 7)
            continue
        pile.sphere((s * 0.0295, 0.09, 0.225), 0.0105, 'Black', c, None, 4, 8)
        glow.sphere((s * 0.0365, 0.0915, 0.229), (0.0052, 0.0062, 0.0062), brilho, c, None, 4, 7)
    if kind == 0: glow.sphere((0, 0.116, 0.226), (0.0062, 0.0052, 0.0062), brilho, c, None, 4, 7)
    for i in range(5):
        u = i - 2
        folha(pile, (u * 0.012, 0.004 - abs(u) * 0.003, -0.12), (u * 0.046, -0.004 - abs(u) * 0.004, -0.335 + abs(u) * 0.02), 0.046, pena if i % 2 else brilhoPena, B('cauda'), (0, 1, 0), 0.005, 0.5, kind == 2 and i in (1, 4))
    for s, e in lados:
        a, p = B('asa' + e), B('ponta' + e)
        bare = kind == 2 and s > 0
        pile.tube([(s * 0.04, 0.03, 0.062), (s * 0.17, 0.042, 0.1), (s * 0.3, 0.036, 0.075)], [(0.022, 0.016), (0.018, 0.013), (0.015, 0.011)], pele if bare else pena, a, 6, 70)
        pile.tube([(s * 0.29, 0.036, 0.076), (s * 0.4, 0.034, 0.078), (s * 0.5, 0.03, 0.04)], [(0.015, 0.011), (0.012, 0.009), (0.004, 0.003)], pele if bare else pena, p, 6, 70)
        for i in range(6):
            t = (i + 0.3) / 6
            base = vec(s * (0.05 + 0.25 * t), 0.034, 0.075 + 0.025 * math.sin(t * math.pi))
            if bare and i in (1, 2, 4): continue
            folha(pile, base, base + (s * 0.018, -0.008 - 0.002 * (i % 2), -0.185 + 0.02 * (i % 2)), 0.06, brilhoPena if i % 2 else pena, a, (0, 1, 0), 0.005, 0.55, random.random() < 0.3)
        for i in range(7):
            t = i / 6
            base = vec(s * (0.3 + 0.17 * t), 0.033 - 0.002 * (i % 2), 0.066 - 0.02 * t)
            ang = math.radians(-82 + 78 * t)
            long = 0.17 + 0.11 * math.sin(t * math.pi * 0.75)
            if bare and i in (0, 3): continue
            folha(pile, base, base + (s * math.cos(ang) * long, -0.006, math.sin(ang) * long), 0.044, pena if i % 2 else brilhoPena, p, (0, 1, 0), 0.005, 0.3, random.random() < 0.35)
        d = B('dobra')
        pile.tube([(s * 0.052, 0.034, 0.085), (s * 0.072, 0.012, 0.03), (s * 0.062, 0.004, -0.06), (s * 0.036, 0.006, -0.17)], [(0.014, 0.024), (0.018, 0.04), (0.014, 0.036), (0.005, 0.014)], pena, d, 7, 70, 1.0, (0, 1, 0))
        for i in range(3): folha(pile, (s * (0.066 - i * 0.004), 0.018 - i * 0.012, -0.01 - i * 0.02), (s * (0.03 + i * 0.002), 0.012 - i * 0.008, -0.27 + i * 0.03), 0.04, brilhoPena if i % 2 else pena, d, (s * 1.0, 0.35, 0), 0.006, 0.3)
        k = B('pes')
        x = s * 0.028
        pile.tube([(x, -0.04, -0.015), (x * 1.1, -0.085, -0.03)], [0.016, 0.009], pena, k, 6, 70)
        pile.tube([(x * 1.1, -0.08, -0.028), (x * 1.15, -0.142, -0.006)], [0.0065, 0.0055], bicoCor, k, 5, 70)
        for u in (-1, 0, 1): pile.spike((x * 1.15, -0.142, -0.006), (x * 1.15 + u * 0.022, -0.15, 0.048 - abs(u) * 0.008), 0.007, bicoCor, k, 4, (0, 0.006, 0), steps=2)
        pile.spike((x * 1.15, -0.142, -0.006), (x * 1.15, -0.15, -0.04), 0.007, bicoCor, k, 4, (0, 0.005, 0), steps=2)
    pile.tube([(0.032, -0.108, -0.018), (0.0325, -0.12, -0.014)], [0.0105, 0.0105], tag, B('pes'), 7, 40)
    return pile, glow


f = Fera('corvos_mutantes')
corpo, luz = Pile(), Pile()
for n in range(quantos):
    a, b = corvo(f, n, n % 3, 11 + n)
    corpo.join(a)
    luz.join(b)
f.root = 'c0_corpo'
f.part('Brilho', luz)
f.part('Corpo', corpo)
guarda(f)
print('triangulos', len(corpo.faces), len(luz.faces), 'ossos', len(f.bones))


def bando(voo=True, seed=3, wide=1.0, center=(0, 1.7, 0)):
    random = sorte.Random(seed)
    pose, places = Pose(), {}
    for n in range(quantos):
        B = lambda name: 'c%d_%s' % (n, name)
        flap = random.uniform(-1, 1)
        a = n * math.tau / quantos + random.uniform(-0.2, 0.2)
        if voo:
            r = wide * random.uniform(0.6, 1.15)
            places[n] = vec(math.sin(a) * r, center[1] + random.uniform(-0.55, 0.55), math.cos(a) * r)
            pose.turns[B('corpo')] = (random.uniform(-14, 10), math.degrees(a) + 90, -18)
            pose.scales[B('dobra')] = 0.001
            pose.turns[B('pes')] = (70, 0, 0)
            for s, e in lados:
                pose.turns[B('asa' + e)] = (0, 0, s * flap * 42)
                pose.turns[B('ponta' + e)] = (0, 0, s * (flap * 30 - 8))
        else:
            r = wide * random.uniform(0.35, 1.0)
            places[n] = vec(math.sin(a) * r, 0.158, math.cos(a) * r)
            tilt_ = random.choice((-24, -24, 20))
            pose.turns[B('corpo')] = (tilt_, random.uniform(-60, 60), 0)
            pose.turns[B('pes')] = (-tilt_, 0, 0)
            pose.turns[B('cabeca')] = (-tilt_ * 0.6, random.uniform(-30, 30), random.uniform(-14, 14))
            for s, e in lados:
                for part in ('asa', 'ponta'): pose.scales[B(part + e)] = 0.001
    return pose, places


def solto(fera, pose, places):
    saved = {n: fera.bones['c%d_corpo' % n][0] for n in places}
    base = fera.frames

    def moved(p):
        out, local = base(p)
        for n, q in places.items():
            for name in out:
                if name.startswith('c%d_' % n): out[name] = (out[name][0], out[name][1] + q)
        return out, local

    fera.frames = moved
    made = fera.posed(pose)
    fera.frames = base
    return made


if __name__ == '__main__':
    export('BICHOS/corvos_mutantes', f.build())
    one = {n: vec(-0.9 + 0.9 * n, 0.158, 0) if n < 3 else vec(-0.9 + 0.9 * (n % 3), 0.75, 0) if n < 6 else vec(0, -5, 0) for n in range(quantos)}
    a, _ = bando(False, 5)
    b, _ = bando(True, 4)
    mix_ = Pose()
    for n in range(quantos):
        src = a if n < 3 else b
        for d in ('turns', 'scales'):
            for k, v in getattr(src, d).items():
                if k.startswith('c%d_' % n): getattr(mix_, d)[k] = v
        mix_.turns['c%d_corpo' % n] = ((-24, 20, 0) if n < 3 else (0, 20, 0))
        mix_.turns['c%d_cabeca' % n] = (12, 14, 0)
    scene_shot(shots + 'corvos_perto.png', [solto(f, mix_, one)], (0.9, 0.85, 3.0), (0, 0.45, 0), 50, (1240, 800), 'estudio')
    p, q = bando(True, 3)
    scene_shot(shots + 'corvos_voo.png', [solto(f, p, q)], (0.5, 1.6, 4.4), (0, 1.6, 0), 45, (900, 800), 'zona')
    p, q = bando(False, 8, 0.8)
    scene_shot(shots + 'corvos_chao.png', [solto(f, p, q)], (0.7, 1.0, 3.0), (0, 0.15, 0), 45, (900, 800), 'zona')
