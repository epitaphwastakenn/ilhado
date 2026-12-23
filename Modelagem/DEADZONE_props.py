from DEADZONE_base import *


def trefoil(k, r, color, z=0.0, thick=0.012):
    for i in range(3):
        pts = []
        base = math.radians(60 + i * 120)
        for s in range(5): pts.append((math.cos(base + math.radians(-30 + s * 15)) * r, math.sin(base + math.radians(-30 + s * 15)) * r, z + thick))
        for s in range(3): pts.append((math.cos(base + math.radians(30 - s * 30)) * r * 0.3, math.sin(base + math.radians(30 - s * 30)) * r * 0.3, z + thick))
        k.face(pts, color)
    k.face([(math.cos(math.tau * s / 8) * r * 0.19, math.sin(math.tau * s / 8) * r * 0.19, z + thick) for s in range(8)], color)


def sign(k, x, z, yaw, kind='trefoil', lean=0, sink=0.25):
    with k.stand(x, z, yaw, sink, 0, lean):
        k.box((0, 1.0, 0), (0.07, 2.0, 0.07), 'MetalDark', bevel=0.01)
        with k.frame(0, 1.75, 0.06):
            k.hull([(-0.46, -0.4, 0), (0.46, -0.4, 0), (0.0, 0.42, 0), (-0.46, -0.4, -0.025), (0.46, -0.4, -0.025), (0, 0.42, -0.025)], 'Black')
            tri = lambda s, y: [(-0.46 * s, -0.4 * s + y, 0.006), (0.46 * s, -0.4 * s + y, 0.006), (0.0, 0.42 * s + y, 0.006)]
            k.face(tri(0.84, -0.012), 'Hazard')
            with k.frame(0, -0.14, 0.004): trefoil(k, 0.17, 'Black')
        if kind == 'placa':
            k.box((0, 1.12, 0.05), (0.72, 0.3, 0.025), 'LabWhite', bevel=0.008)
            for i in range(3): k.box((0, 1.2 - i * 0.075, 0.066), (0.56 - i * 0.12, 0.03, 0.004), 'ClothRed' if i == 0 else 'MetalDark')


def barrel(k, x, z, yaw=0, color='Hazard', lying=False, y=None, solid=True, leak=None, dent=0.0):
    base = low_ground(x, z, 0.3) if y is None else y
    with k.frame(x, base + (0.29 if lying else -0.04), z, yaw, 90 if lying else 0):
        rows = [(0.0, 0.27), (0.02, 0.29), (0.3, 0.29), (0.32, 0.305), (0.34, 0.29), (0.6, 0.29), (0.62, 0.305), (0.64, 0.29), (0.9, 0.29), (0.92, 0.27)]
        k.rings([[(math.cos(math.tau * s / 12) * r, h, math.sin(math.tau * s / 12) * r) for s in range(12)] for h, r in rows], lambda i, s: 'MetalDark' if i in (2, 3, 5, 6) else color, (True, True), True)
        k.tube((0.12, 0.92, 0.1), (0.12, 0.945, 0.1), 0.05, None, 6, 'MetalDark')
        with k.frame(0, 0.47, 0.292): 
            k.face([(math.cos(math.tau * s / 10) * 0.125, math.sin(math.tau * s / 10) * 0.125, 0.004) for s in range(10)], 'Black' if color == 'Hazard' else 'Hazard')
            trefoil(k, 0.105, 'Hazard' if color == 'Hazard' else 'Black', 0.002, 0.006)
        if solid: k.solid(k.m, [(math.cos(math.tau * s / 8) * 0.29, h, math.sin(math.tau * s / 8) * 0.29) for s in range(8) for h in (0, 0.92)])


def puddle(k, glow, x, z, r, seed=1, lift=0.05, rim='ToxicDark', core='ToxicLight', y=None):
    rng = random.Random(seed)
    n = 14
    radii = [r * (0.72 + rng.random() * 0.5) for _ in range(n)]
    radii = [(radii[i - 1] + radii[i] * 2 + radii[(i + 1) % n]) / 4 for i in range(n)]

    def disc(scale, up):
        out = []
        for i in range(n):
            a = math.tau * i / n
            px, pz = x + math.cos(a) * radii[i] * scale, z + math.sin(a) * radii[i] * scale
            out.append((px, (grid_ground(px, pz) if y is None else y) + up, pz))
        return out
    outer, middle, inner = disc(1.18, lift * 0.3), disc(1.0, lift), disc(0.62, lift + 0.012)
    k.rise(k.rings([outer, middle], rim, (False, False)))
    center = (x, (grid_ground(x, z) if y is None else y) + lift + 0.014, z)
    target = glow or k
    for i in range(n):
        j = (i + 1) % n
        target.face([middle[i], middle[j], inner[j], inner[i]][::-1], 'ToxicLight' if core == 'ToxicLight' else core)
        target.face([inner[i], inner[j], center][::-1], 'ToxicGlow' if core == 'ToxicLight' else core)
    for _ in range(3):
        a, d = rng.random() * math.tau, rng.random() * r * 0.5
        target.blob((x + math.cos(a) * d, center[1], z + math.sin(a) * d), (0.09 + rng.random() * 0.1, 0.06, 0.09 + rng.random() * 0.1), 'ToxicGlow', 0, 0.05, rng.randrange(99))


def rubble(k, x, z, r, n, colors, seed=1, y=None, big=0.6, solid=True, rebar=False):
    rng = random.Random(seed)
    for i in range(n):
        a, d = rng.random() * math.tau, r * math.sqrt(rng.random())
        s = big * (0.25 + 0.75 * rng.random() ** 2) * (1.1 - 0.5 * d / max(r, 0.1))
        px, pz = x + math.cos(a) * d, z + math.sin(a) * d
        base = ground(px, pz) if y is None else y
        height = max(0.0, (1 - d / r)) * big * 0.9
        up, yaw, pitch, roll = base + height * 0.6 * rng.random() + s * 0.12, rng.random() * 360, rng.uniform(-35, 35), rng.uniform(-35, 35)
        size = (s * rng.uniform(0.9, 1.7), s * rng.uniform(0.35, 0.7), s * rng.uniform(0.7, 1.2))
        rest = size[1] / 2 + size[0] / 2 * math.sin(math.radians(abs(roll))) + size[2] / 2 * math.sin(math.radians(abs(pitch)))
        if y is not None: up = y + rest - 0.02 if s < 0.2 else max(up, y + rest - 0.1)
        with k.frame(px, up, pz, yaw, pitch, roll):
            k.box((0, 0, 0), size, rng.choice(colors), bevel=s * 0.08, solid=solid and s > 0.34)
            if rebar and s > 0.4:
                for q in range(2):
                    v = rng.uniform(-0.3, 0.3) * s
                    k.path([(s * 0.5, 0, v), (s * 0.95, rng.uniform(-0.1, 0.2), v), (s * 1.2, rng.uniform(0, 0.45), v * 1.6)], 0.018, 4, 'Rust', smooth=False)


def bone(k, a, b, r=0.022, color='Bone'):
    a, b = Vector(a), Vector(b)
    k.tube(a, b, r, r, 5, color)
    for p in (a, b): k.blob(p, r * 1.75, color, 0, 0.0)


def skull(k, x, y, z, yaw=0, pitch=0, roll=0, scale=1.0, color='Bone'):
    with k.frame(x, y, z, yaw, pitch, roll, scale):
        k.blob((0, 0.12, -0.02), (0.1, 0.105, 0.125), color, 1, 0.0, 1, True)
        k.box((0, 0.045, 0.07), (0.11, 0.07, 0.09), color, bevel=0.018)
        for s in (-1, 1): k.box((s * 0.043, 0.115, 0.099), (0.05, 0.05, 0.03), 'Black', bevel=0.012)
        k.box((0, 0.07, 0.113), (0.022, 0.035, 0.02), 'Black')
        for i in range(4): k.box((-0.036 + i * 0.024, 0.018, 0.112), (0.017, 0.03, 0.012), 'CharTeeth')


def skeleton(k, x, z, yaw=0, pose='deitado', cloth=None, y=None, seed=1, helmet=None):
    rng = random.Random(seed)
    base = (grid_ground(x, z) if y is None else y) + 0.06
    with k.frame(x, base, z, yaw):
        if pose == 'sentado':
            hip, chest, head = (0, 0.12, 0), (0, 0.5, -0.16), (0.03, 0.68, -0.13)
            legs = [((s * 0.09, 0.12, 0.04), (s * 0.15, 0.3 if s > 0 else 0.1, 0.42), (s * 0.17, 0.03, 0.8)) for s in (-1, 1)]
            arms = [((s * 0.17, 0.52, -0.14), (s * 0.26, 0.27, -0.02), (s * 0.18, 0.08, 0.18)) for s in (-1, 1)]
        else:
            hip, chest, head = (0, 0.06, 0), (0.03, 0.07, 0.4), (0.08, 0.02, 0.66)
            legs = [((s * 0.09, 0.05, -0.03), (s * 0.2, 0.05, -0.42), (s * (0.16 + 0.2 * rng.random()), 0.02, -0.84)) for s in (-1, 1)]
            arms = [((s * 0.18, 0.06, 0.46), (s * 0.4, 0.05, 0.36 + 0.25 * rng.random()), (s * 0.5, 0.03, 0.6 + 0.2 * rng.random())) for s in (-1, 1)]
        k.path([hip, tuple((Vector(hip) + Vector(chest)) / 2 + Vector((0, 0.02, 0))), chest, tuple(Vector(chest).lerp(Vector(head), 0.7))], 0.024, 5, 'Bone', smooth=False)
        k.box(hip, (0.24, 0.09, 0.12), 'Bone', bevel=0.03)
        up = (Vector(chest) - Vector(hip)).normalized()
        across = Vector((1, 0, 0))
        out = up.cross(across)
        for i in range(4):
            c = Vector(hip).lerp(Vector(chest), 0.55 + i * 0.16)
            w = 0.15 - abs(i - 1.5) * 0.018
            pts = [c + across * math.cos(math.radians(t)) * w + out * (math.sin(math.radians(t)) * -0.11 if pose == 'sentado' else abs(math.sin(math.radians(t))) * -0.1 * (1 if out.y < 0 else -1)) for t in range(0, 181, 45)]
            k.path(pts, 0.013, 4, 'Bone', smooth=False)
        for limb in legs + arms:
            bone(k, limb[0], limb[1], 0.022)
            bone(k, limb[1], limb[2], 0.018)
            k.box(limb[2], (0.06, 0.03, 0.1), 'Bone', bevel=0.01)
        skull(k, head[0], head[1], head[2], rng.uniform(-40, 40), 0 if pose == 'sentado' else 60, rng.uniform(-20, 20))
        if helmet: k.blob((head[0], head[1] + 0.15, head[2] - 0.01), (0.135, 0.1, 0.15), helmet, 1, 0, 1, True, False, 0, -0.02)
        if cloth:
            c = Vector(hip).lerp(Vector(chest), 0.6)
            k.blob(tuple(c + Vector((0, 0.01, 0))), (0.2, 0.1 if pose != 'sentado' else 0.24, 0.27 if pose != 'sentado' else 0.12), cloth, 1, 0.1, seed)


def suitcase(k, x, z, yaw=0, color='ClothRed', lying=True, open_=False, y=None, scale=1.0):
    base = low_ground(x, z, 0.3) if y is None else y
    with k.frame(x, base, z, yaw, 0, 0, scale):
        if open_:
            for s in (0, 1):
                with k.frame(0, 0.02, 0.2 * (1 if s == 0 else -1), 0, 0 if s == 0 else 24):
                    k.box((0, 0.07, 0.02 if s == 0 else -0.05), (0.66, 0.14, 0.42), color, bevel=0.03)
                    k.box((0, 0.145, 0.02 if s == 0 else -0.05), (0.56, 0.02, 0.33), 'Paper')
            k.box((0.12, 0.17, 0.2), (0.26, 0.07, 0.2), 'ClothBlue', (20, 0, 0), 0.02)
            k.box((-0.14, 0.17, 0.24), (0.2, 0.06, 0.24), 'ClothWhite', (-30, 0, 0), 0.02)
        else:
            c = (0, 0.13, 0) if lying else (0, 0.36, 0)
            s = (0.7, 0.24, 0.48) if lying else (0.48, 0.68, 0.24)
            k.box(c, s, color, bevel=0.045)
            for q in (-0.17, 0.17):
                k.box((q, c[1], 0), (0.035, s[1] + 0.012, s[2] + 0.012), 'Leather')
            if lying: k.box((0, 0.13, 0.27), (0.2, 0.035, 0.05), 'CharLeatherDark', bevel=0.01)
            else:
                for q in (-0.08, 0.08): k.box((q, 0.8, 0), (0.02, 0.24, 0.02), 'MetalLight')
                k.box((0, 0.92, 0), (0.2, 0.035, 0.035), 'MetalDark', bevel=0.01)


def dead_tree(k, x, z, h=6.0, lean=0, yaw=0, color='AshBark', seed=1, branches=7, solid=True, snapped=False):
    rng = random.Random(seed)
    base = low_ground(x, z, 0.3)
    top = h * (0.45 if snapped else 1.0)
    with k.frame(x, base - 0.2, z, yaw, lean):
        pts, radii = [], []
        for i in range(6):
            t = i / 5
            pts.append((math.sin(t * 2.4 + seed) * 0.18 * h * 0.14, t * top, math.cos(t * 3.1 + seed) * 0.13 * h * 0.14))
            radii.append((0.055 * h * 0.62) * (1 - t * (0.45 if snapped else 0.86)) + 0.012)
        k.path(pts, radii, 7, color, (True, not snapped), False)
        if snapped:
            for i in range(5):
                a = math.tau * i / 5
                k.tube((pts[-1][0] + math.cos(a) * radii[-1] * 0.7, top - 0.1, pts[-1][2] + math.sin(a) * radii[-1] * 0.7), (pts[-1][0] + math.cos(a) * radii[-1] * 0.9, top + rng.uniform(0.15, 0.6), pts[-1][2] + math.sin(a) * radii[-1] * 0.9), 0.05, 0.003, 4, 'WoodLight')
        for i in range(4):
            a = math.tau * i / 4 + seed
            k.path([(0, 0.35, 0), (math.cos(a) * 0.35, 0.18, math.sin(a) * 0.35), (math.cos(a) * 0.75, 0.02, math.sin(a) * 0.75)], [radii[0] * 0.75, radii[0] * 0.45, 0.02], 5, color, smooth=False)
        for i in range(branches):
            t = rng.uniform(0.38, 0.95)
            p = Vector(pts[0]).lerp(Vector(pts[-1]), t)
            a = i * 2.4 + rng.random()
            length = h * rng.uniform(0.16, 0.32) * (1.25 - t)
            d = Vector((math.cos(a), rng.uniform(0.25, 0.8), math.sin(a))).normalized()
            q = p + d * length
            r = q + Vector((math.cos(a + 0.5), rng.uniform(-0.1, 0.7), math.sin(a + 0.5))).normalized() * length * 0.6
            w = 0.02 * h * 0.35 * (1.2 - t) + 0.012
            k.path([p, q, r], [w, w * 0.6, 0.006], 5, color, smooth=False)
            if rng.random() < 0.7: k.path([q, q + Vector((math.cos(a - 0.9), 0.5, math.sin(a - 0.9))) * length * 0.42], [w * 0.5, 0.005], 4, color, smooth=False)
        if solid: k.solid(k.m, [(math.cos(math.tau * s / 6) * radii[0], y, math.sin(math.tau * s / 6) * radii[0]) for s in range(6) for y in (0, min(top, 3.2))])


def fence(k, a, b, broken=0.0, seed=1, height=2.3, wire=True, solid=True):
    rng = random.Random(seed)
    a, b = Vector((a[0], 0, a[1])), Vector((b[0], 0, b[1]))
    length = (b - a).length
    n = max(1, round(length / 2.6))
    yaw = math.degrees(math.atan2((b - a).x, (b - a).z)) - 90
    leans = [rng.uniform(-6, 6) + (rng.choice((-1, 1)) * 7 if rng.random() < broken else 0) for _ in range(n + 1)]
    out = Vector((math.sin(math.radians(yaw)), 0, math.cos(math.radians(yaw))))
    for i in range(n + 1):
        p = a.lerp(b, i / n)
        lean = leans[i]
        with k.stand(p.x, p.z, yaw, 0.3, lean):
            k.box((0, height / 2 + 0.15, 0), (0.09, height + 0.3, 0.09), 'MetalPlateDark', bevel=0.012)
            if wire: k.tube((0, height + 0.28, 0), (0, height + 0.62, 0.26), 0.022, None, 4, 'MetalPlateDark')
        if i == n: break
        if rng.random() < broken * 0.7: continue
        q = a.lerp(b, (i + 1) / n)
        ya, yb = grid_ground(p.x, p.z), grid_ground(q.x, q.z)
        d = (q - p)
        sag = 0.25 if rng.random() < broken else 0.0

        def pt(t, h, push=0.0):
            tilt = math.radians(leans[i] + (leans[i + 1] - leans[i]) * t)
            tall = h * (1 - sag * math.sin(math.pi * t)) + 0.3
            side = out * (tall * math.sin(tilt) + push * math.cos(tilt))
            return (p.x + d.x * t + side.x, ya + (yb - ya) * t - 0.3 + tall * math.cos(tilt) - push * math.sin(tilt), p.z + d.z * t + side.z)
        for h in (0.12, height):
            k.tube(pt(0, h), pt(1, h), 0.024, None, 4, 'MetalPlate')
        cells = 7
        for c in range(cells):
            t0, t1 = c / cells, (c + 1) / cells
            tear = rng.random() < broken * 0.4
            for s in range(3):
                h0, h1 = 0.12 + (height - 0.12) * s / 3, 0.12 + (height - 0.12) * (s + 1) / 3
                if tear and s < 2: continue
                k.tube(pt(t0, h0), pt(t1, h1), 0.009, None, 3, 'MetalLight', (False, False))
                k.tube(pt(t1, h0), pt(t0, h1), 0.009, None, 3, 'MetalLight', (False, False))
        if wire:
            for w in range(2):
                k.tube(pt(0, height + 0.116 + w * 0.187, 0.104 + w * 0.143), pt(1, height + 0.116 + w * 0.187, 0.104 + w * 0.143), 0.012, None, 3, 'MetalLight', (False, False))
        if solid:
            o = Vector((-d.z, 0, d.x)).normalized() * 0.05
            k.solid(k.m, [Vector(pt(t, h)) + o * s for t in (0, 1) for h in (-0.3, height) for s in (-1, 1)])


def jersey(k, x, z, yaw=0, color='Concrete', length=2.6, stripe=True, tilt=0):
    with k.stand(x, z, yaw, 0.08, 0, tilt, r=0.8):
        profile = [(-0.34, 0), (0.34, 0), (0.34, 0.14), (0.15, 0.4), (0.11, 0.95), (-0.11, 0.95), (-0.15, 0.4), (-0.34, 0.14)]
        k.rings([[(s * length / 2, y, p) for p, y in profile] for s in (-1, 1)], lambda i, s: color)
        if stripe:
            for i in range(5):
                u = -length / 2 + 0.35 + i * (length - 0.7) / 4
                for s in (-1, 1): k.face([(u - 0.16, 0.5, s * 0.146), (u + 0.04, 0.5, s * 0.146), (u + 0.18, 0.82, s * 0.124), (u - 0.02, 0.82, s * 0.124)][::s], 'Hazard', both=False)
        k.solid(k.m, [(sx * length / 2, y, sz * w) for sx in (-1, 1) for y, w in ((0, 0.34), (0.95, 0.12)) for sz in (-1, 1)])


def sandbags(k, a, b, rows=3, color='ClothKhaki', seed=1, y=None):
    rng = random.Random(seed)
    a, b = Vector((a[0], 0, a[1])), Vector((b[0], 0, b[1]))
    d = b - a
    yaw = math.degrees(math.atan2(d.x, d.z)) - 90
    n = max(1, int(d.length / 0.62))
    for r in range(rows):
        for i in range(n - (r % 2)):
            t = (i + 0.5 + 0.5 * (r % 2)) / n
            p = a + d * t
            base = grid_ground(p.x, p.z) if y is None else y
            with k.frame(p.x, base + 0.1 + r * 0.19, p.z, yaw + rng.uniform(-6, 6), 0, rng.uniform(-4, 4)):
                k.blob((0, 0, 0), (0.35, 0.125, 0.22), color if rng.random() < 0.8 else 'ClothOlive', 1, 0.04, rng.randrange(999), True)
    mid = a + d * 0.5
    base = grid_ground(mid.x, mid.z) if y is None else y
    with k.frame(mid.x, base, mid.z, yaw): k.solid(k.m, [(sx * d.length / 2, h, sz * 0.24) for sx in (-1, 1) for h in (-0.1, rows * 0.19 + 0.02) for sz in (-1, 1)])


def mast(k, glow, x, z, yaw=0, h=6.2, lean=0, lit=True, color='Hazard'):
    with k.stand(x, z, yaw, 0.15, lean, 0):
        for s in range(3):
            a = math.tau * s / 3
            k.tube((math.cos(a) * 0.9, 0, math.sin(a) * 0.9), (0, 1.5, 0), 0.04, None, 5, 'MetalDark')
        k.tube((0, 0.3, 0), (0, h, 0), 0.055, 0.045, 7, color)
        k.box((0, h, 0), (1.7, 0.08, 0.1), 'MetalDark', bevel=0.015)
        for s in (-0.62, 0, 0.62):
            with k.frame(s, h + 0.12, 0.08, 0, 24):
                k.box((0, 0, 0), (0.46, 0.34, 0.16), 'MetalPlateDark', bevel=0.03)
                (glow if lit else k).push(k.m)
                (glow if lit else k).box((0, 0, 0.086), (0.38, 0.26, 0.02), 'Flash' if lit else 'Glass')
                (glow if lit else k).stack.pop()
        k.solid(k.m, [(sx * 0.12, y, sz * 0.12) for sx in (-1, 1) for y in (0, h) for sz in (-1, 1)])


def tent(k, x, z, yaw=0, w=4.2, d=5.0, h=2.5, color='LabWhite', trim='Hazard', open_front=True, torn=True):
    with k.stand(x, z, yaw, 0.05, r=2.0):
        n = 9

        def arch(zz, r): return [(math.cos(math.pi * i / (n - 1)) * w / 2 * r, math.sin(math.pi * i / (n - 1)) ** 0.8 * h * r, zz) for i in range(n)]
        segments = 6
        for s in range(segments):
            z0, z1 = -d / 2 + d * s / segments, -d / 2 + d * (s + 1) / segments
            a, b = arch(z0, 1), arch(z1, 1)
            for i in range(n - 1):
                if torn and (s, i) in ((4, 5), (4, 6), (3, 6), (5, 2)): continue
                k.face([a[i], a[i + 1], b[i + 1], b[i]], trim if s in (0, segments - 1) and i in (0, 7) else color, True, True)
        for zz in (-d / 2, -d / 6, d / 6, d / 2): k.path(arch(zz, 1.015), 0.055, 6, trim if abs(zz) > d / 3 else color)
        k.face([p for p in arch(-d / 2, 0.99)], color, False, True)
        for s in (-1, 1): k.solid(k.m, [(s * w / 2 * q, hh, zz) for q, hh in ((1.0, 0), (0.86, h * 0.62), (0.94, 0), (0.8, h * 0.6)) for zz in (-d / 2, d / 2)])
        k.solid(k.m, [(sx * w / 2 * 0.9, hh, -d / 2 + sz * 0.05) for sx in (-1, 1) for hh in (0, h * 0.9) for sz in (-1, 1)])
        k.solid(k.m, [(sx * w * 0.3, hh, zz) for sx in (-1, 1) for hh in (h * 0.86, h * 1.0) for zz in (-d / 2, d / 2)])


def generator(k, x, z, yaw=0):
    with k.stand(x, z, yaw, 0.03, r=0.5):
        k.box((0, 0.5, 0), (1.5, 0.75, 0.85), 'MechaYellow', bevel=0.06, solid=True)
        k.box((0, 0.1, 0), (1.6, 0.16, 0.95), 'MetalDark', bevel=0.03)
        for i in range(5): k.box((-0.4 + i * 0.14, 0.52, 0.43), (0.06, 0.42, 0.02), 'Black')
        k.box((0.5, 0.58, 0.44), (0.34, 0.34, 0.03), 'MetalPlateDark', bevel=0.01)
        k.tube((0.45, 0.85, -0.2), (0.45, 1.25, -0.2), 0.05, None, 7, 'Rust')


def cross(k, x, z, yaw=0, lean=0, color='WoodDark', scale=1.0, helmet=None):
    with k.stand(x, z, yaw, 0.25, lean * 0.6, lean, scale):
        k.box((0, 0.72, 0), (0.1, 1.44, 0.07), color, (0, 0, 1.5), 0.015)
        k.box((0, 1.05, 0.045), (0.68, 0.1, 0.06), color, (0, 0, -3), 0.015)
        if helmet: k.blob((0, 1.5, 0), (0.17, 0.13, 0.19), helmet, 1, 0, 1, True, False, 0, -0.03)
    with k.stand(x, z, yaw, 0.0):
        k.blob((0, 0, 0.85), (0.42, 0.17, 0.85), 'Mud' if theme[0] != 'tundra' else 'Gravel', 1, 0.09, int(abs(x * 13 + z * 7)) + 1)


def tires(k, x, z, n=3, seed=1, y=None):
    rng = random.Random(seed)
    base = low_ground(x, z, 0.3) if y is None else y
    for i in range(n):
        with k.frame(x + rng.uniform(-0.06, 0.06), base + 0.12 + i * 0.23, z + rng.uniform(-0.06, 0.06), rng.random() * 90, 90):
            wheel(k, 0.38, 0.22, rim=False)
    k.solid(Matrix.Translation((x, base, z)), [(math.cos(math.tau * s / 8) * 0.38, h, math.sin(math.tau * s / 8) * 0.38) for s in range(8) for h in (0, n * 0.23)])


def wheel(k, r=0.36, w=0.24, rim=True, color='Rubber'):
    rows = [(-w / 2, r * 0.62), (-w / 2, r * 0.9), (-w * 0.3, r), (w * 0.3, r), (w / 2, r * 0.9), (w / 2, r * 0.62)]
    ring = [[(math.cos(math.tau * s / 14) * q, math.sin(math.tau * s / 14) * q, zz) for s in range(14)] for zz, q in rows]
    k.rings(ring + [[(math.cos(math.tau * s / 14) * r * 0.6, math.sin(math.tau * s / 14) * r * 0.6, zz) for s in range(14)] for zz in (w * 0.3, -w * 0.3)] + [ring[0]], color, (False, False), True)
    if rim:
        k.tube((0, 0, -w * 0.22), (0, 0, w * 0.22), r * 0.61, None, 10, 'MetalPlateDark')
        for s in (-1, 1): k.tube((0, 0, s * w * 0.2), (0, 0, s * w * 0.34), r * 0.2, r * 0.14, 6, 'MetalLight')


def car(k, x, z, yaw=0, color='ClothRed', burnt=False, flipped=False, pitch=0, roll=0, y=None, doors=True, flat_tires=True):
    base = low_ground(x, z, 0.8) if y is None else y
    body = 'Soot' if burnt else color
    dark = 'Rust' if burnt else 'MetalDark'
    with k.frame(x, base + (1.38 if flipped else -0.06), z, yaw, pitch, 180 + roll if flipped else roll):
        side = [(-2.1, 0.34), (-2.12, 0.72), (-1.95, 0.86), (-1.2, 0.92), (-0.72, 1.4), (0.62, 1.42), (1.12, 0.95), (1.92, 0.82), (2.1, 0.66), (2.08, 0.32)]
        lower = [(a, min(b, 0.95)) for a, b in side if b <= 0.96]
        hull = [(-2.1, 0.32), (-2.12, 0.72), (-1.98, 0.86), (-1.1, 0.95), (1.1, 0.95), (1.94, 0.82), (2.1, 0.64), (2.08, 0.32)]
        k.rings([[(s * w, yy, zz) for zz, yy in hull] for s, w in ((-1, 0.8), (-1, 0.86), (1, 0.86), (1, 0.8))], lambda i, j: body, (True, True))
        roof = [(-0.74, 1.4), (0.58, 1.42)]
        for zz, yy in roof: k.box((0, yy, zz), (1.3, 0.05, 0.07), body)
        k.box((0, 1.43, -0.08), (1.36, 0.05, 1.36), body, bevel=0.02)
        for s in (-1, 1):
            k.tube((s * 0.78, 0.93, 1.1), (s * 0.66, 1.42, 0.58), 0.04, None, 4, body)
            k.tube((s * 0.78, 0.93, -1.22), (s * 0.66, 1.41, -0.74), 0.045, None, 4, body)
            k.tube((s * 0.8, 0.93, -0.05), (s * 0.68, 1.42, -0.08), 0.035, None, 4, body)
            for zz in (-1.32, 1.34):
                with k.frame(s * 0.78, 0.33 if not flat_tires else 0.28, zz, 90):
                    wheel(k, 0.33, 0.22, True, 'Soot' if burnt else 'Rubber')
        for s in (-0.38, 0.38): k.box((s, 0.72, 0.1), (0.5, 0.5, 0.16), 'CharLeatherDark' if not burnt else 'Rust', (0, -8, 0), 0.04)
        k.box((0, 0.6, 2.1), (1.5, 0.16, 0.12), 'MetalPlateDark' if not burnt else 'Rust', bevel=0.03)
        k.box((0, 0.6, -2.12), (1.5, 0.16, 0.12), 'MetalPlateDark' if not burnt else 'Rust', bevel=0.03)
        if not burnt:
            for s in (-0.6, 0.6): k.box((s, 0.74, 2.05), (0.26, 0.14, 0.08), 'EyeWhite', bevel=0.02)
        k.solid(k.m, [(sx * 0.86, h, zz) for sx in (-1, 1) for h, zz in ((0.1, -2.1), (0.1, 2.1), (0.9, -2.0), (0.9, 1.95))])
        k.solid(k.m, [(sx * 0.66, h, zz) for sx in (-1, 1) for h, zz in ((0.9, -1.2), (0.9, 1.1), (1.44, -0.76), (1.44, 0.6))])


def crate(k, x, z, yaw=0, s=(1.1, 0.8, 0.8), color='ClothOlive', y=None, tilt=0, stripe='Hazard'):
    base = low_ground(x, z, 0.4) if y is None else y
    with k.frame(x, base - 0.02, z, yaw, tilt):
        k.box((0, s[1] / 2, 0), s, color, bevel=0.04, solid=True)
        for u in (-0.36, 0.36): k.box((u * s[0], s[1] / 2, 0), (0.07, s[1] + 0.02, s[2] + 0.02), 'MetalDark')
        if stripe: k.box((0, s[1] * 0.55, s[2] / 2 + 0.004), (s[0] * 0.46, s[1] * 0.3, 0.012), stripe)


def cable(k, points, r=0.035, color='Rubber', sag=0.0):
    pts = []
    for i in range(len(points) - 1):
        a, b = Vector(points[i]), Vector(points[i + 1])
        for s in range(5):
            t = s / 5
            p = a.lerp(b, t)
            p.y -= math.sin(math.pi * t) * sag
            pts.append(p)
    pts.append(Vector(points[-1]))
    k.path(pts, r, 5, color)


def chair(k, x, y, z, yaw=0, color='ClothBlue', fallen=False):
    with k.frame(x, y + (0.28 if fallen else 0), z, yaw, 0, 90 if fallen else 0):
        k.box((0, 0.45, 0), (0.46, 0.08, 0.46), color, bevel=0.02)
        k.box((0, 0.82, -0.2), (0.44, 0.5, 0.07), color, (0, -8, 0), 0.02)
        k.tube((0, 0.06, 0), (0, 0.42, 0), 0.035, None, 6, 'MetalDark')
        k.box((0, 0.58, -0.22), (0.08, 0.36, 0.03), 'MetalDark', (0, -8, 0))
        for s in range(5): k.tube((0, 0.1, 0), (math.cos(math.tau * s / 5) * 0.27, 0.04, math.sin(math.tau * s / 5) * 0.27), 0.025, 0.02, 4, 'MetalDark')


def shelf(k, x, y, z, yaw=0, w=1.8, h=2.0, color='MetalPlate', full=True, seed=1, solid=True, top=True):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * (w / 2 - 0.03), h / 2, sz * 0.2), (0.05, h, 0.05), 'MetalPlateDark')
        for i in range(4):
            yy = 0.12 + i * (h - 0.16) / 3
            k.box((0, yy, 0), (w, 0.04, 0.46), color)
            if not full or i == 3: continue
            u = -w / 2 + 0.16
            while u < w / 2 - 0.14:
                s = rng.uniform(0.1, 0.26)
                if rng.random() < 0.72:
                    kind = rng.random()
                    if kind < 0.45: k.tube((u, yy + 0.02, rng.uniform(-0.1, 0.1)), (u, yy + 0.02 + rng.uniform(0.14, 0.3), 0), 0.055, None, 7, rng.choice(('Glass', 'LabTeal', 'ToxicDark', 'ClothWhite', 'Brass')))
                    else: k.box((u, yy + 0.02 + s * 0.6, 0), (s, s * 1.2, 0.26), rng.choice(('WoodLight', 'LabWhite', 'ClothNavy', 'Paper', 'Hazard')), (rng.uniform(-14, 14), 0, 0), 0.012)
                u += s + 0.08
        if solid: k.solid(k.m, [(sx * w / 2, hh, sz * 0.24) for sx in (-1, 1) for hh in (0, h) for sz in (-1, 1)])


def table(k, x, y, z, yaw=0, w=1.8, d=0.8, h=0.86, color='LabWhite', solid=True, loot=None):
    with k.frame(x, y, z, yaw):
        k.box((0, h - 0.03, 0), (w, 0.06, d), color, bevel=0.015)
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * (w / 2 - 0.07), h / 2 - 0.03, sz * (d / 2 - 0.07)), (0.05, h - 0.06, 0.05), 'MetalPlateDark')
        if solid: k.solid(k.m, [(sx * w / 2, hh, sz * d / 2) for sx in (-1, 1) for hh in (0, h) for sz in (-1, 1)])
        if loot:
            p = k.m @ Vector((loot, h + 0.001, 0))
            spot('mesa', p.x, p.y, p.z, yaw, (0.7, 0, min(d, 0.6)))


def monitor(k, glow, x, y, z, yaw=0, on=True, color='LabWhite', screen='ToxicGlow'):
    with k.frame(x, y, z, yaw):
        k.box((0, 0.2, 0), (0.46, 0.36, 0.34), color, bevel=0.03)
        k.box((0, 0.21, 0.172), (0.38, 0.27, 0.01), 'Black')
        if on:
            glow.push(k.m)
            for i in range(4): glow.box((-0.04 + (i % 2) * 0.03, 0.29 - i * 0.052, 0.18), (0.24 - (i % 3) * 0.05, 0.018, 0.004), screen)
            glow.stack.pop()
