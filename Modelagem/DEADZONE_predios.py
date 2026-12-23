from DEADZONE_props import *


def wall(k, a, b, height, t=0.4, holes=(), top=None, y0=0.0, col=0.9, colors=('Concrete', 'ConcreteDark'), panel=4, inner=None, glass=None, frame='MetalPlateDark', panes=True, seed=1, solid=True, rebar=True, cap=None):
    rng = random.Random(seed)
    a, b = Vector((a[0], 0, a[1])), Vector((b[0], 0, b[1]))
    d = b - a
    length = d.length
    d.normalize()
    out = Vector((d.z, 0, -d.x))
    n = max(1, int(round(length / col)))
    w = length / n
    yaw = math.degrees(math.atan2(d.x, d.z)) - 90
    spans = []
    for i in range(n):
        u0, u1 = i * w, (i + 1) * w
        um = (u0 + u1) / 2
        h = height if top is None else min(height, top(um / length))
        if top is not None and h < height: h = max(0.0, h + rng.uniform(-0.35, 0.35))
        cuts = sorted((max(0, y), min(h, yy)) for (c, hw, y, yy, *rest) in holes if abs(um - c) < hw)
        y = 0.0
        parts = []
        for lo, hi in cuts:
            if lo > y + 0.02: parts.append((y, lo))
            y = max(y, hi)
        if h > y + 0.02: parts.append((y, h))
        spans.append((u0, u1, parts, h))
    i = 0
    while i < n:
        j = i
        while j + 1 < n and spans[j + 1][2] == spans[i][2] and (j + 1) // panel == i // panel: j += 1
        u0, u1, parts = spans[i][0], spans[j][1], spans[i][2]
        p = a + d * ((u0 + u1) / 2)
        color = colors[(i // panel) % len(colors)]
        for lo, hi in parts:
            with k.frame(p.x, y0 + (lo + hi) / 2, p.z, yaw):
                k.box((0, 0, 0), (u1 - u0 - (0.03 if (j + 1) % panel == 0 else 0), hi - lo, t), color)
                if inner: k.face([(-(u1 - u0) / 2, -(hi - lo) / 2, t / 2 + 0.004), ((u1 - u0) / 2, -(hi - lo) / 2, t / 2 + 0.004), ((u1 - u0) / 2, min(hi - lo, 1.7 - lo) - (hi - lo) / 2, t / 2 + 0.004), (-(u1 - u0) / 2, min(hi - lo, 1.7 - lo) - (hi - lo) / 2, t / 2 + 0.004)], inner) if lo < 0.4 else None
                if solid: k.solid(k.m, [(sx * (u1 - u0) / 2, sy * (hi - lo) / 2, sz * t / 2) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)])
        i = j + 1
    if top is not None and rebar:
        for u0, u1, parts, h in spans:
            if h >= height - 0.05 or h < 0.3 or rng.random() < 0.35 or not parts or parts[-1][1] < h - 0.05: continue
            p = a + d * rng.uniform(u0, u1)
            k.path([(p.x, y0 + h - 0.1, p.z), (p.x + rng.uniform(-0.1, 0.1), y0 + h + 0.3, p.z + rng.uniform(-0.1, 0.1)), (p.x + rng.uniform(-0.35, 0.35), y0 + h + rng.uniform(0.4, 0.9), p.z + rng.uniform(-0.35, 0.35))], 0.022, 4, 'Rust', smooth=False)
    if cap:
        for u0, u1, parts, h in spans:
            if h < height - 0.01: continue
            p = a + d * ((u0 + u1) / 2)
            with k.frame(p.x, y0 + h + 0.06, p.z, yaw): k.box((0, 0, 0), (u1 - u0 + 0.002, 0.12, t + 0.14), cap)
    for (c, hw, y, yy, *rest) in holes:
        kind = rest[0] if rest else 'porta'
        if kind == 'vao': continue
        p = a + d * c
        with k.frame(p.x, y0, p.z, yaw):
            for s in (-1, 1): k.box((s * hw, (y + yy) / 2, 0), (0.1, yy - y, t + 0.08), frame)
            k.box((0, yy, 0), (hw * 2 + 0.1, 0.1, t + 0.08), frame)
            if kind == 'janela':
                k.box((0, y, 0), (hw * 2 + 0.1, 0.1, t + 0.12), frame)
                nx, ny = max(1, round(hw * 2 / 1.1)), max(1, round((yy - y) / 1.1))
                for q in range(1, nx): k.box((-hw + q * 2 * hw / nx, (y + yy) / 2, 0), (0.05, yy - y, 0.06), frame)
                for q in range(1, ny): k.box((0, y + q * (yy - y) / ny, 0), (hw * 2, 0.05, 0.06), frame)
                if glass:
                    glass.push(k.m)
                    for qx in range(nx):
                        for qy in range(ny):
                            if rng.random() < 0.5: continue
                            x0, x1 = -hw + qx * 2 * hw / nx, -hw + (qx + 1) * 2 * hw / nx
                            h0, h1 = y + qy * (yy - y) / ny, y + (qy + 1) * (yy - y) / ny
                            pts = [(x0, h0, 0), (x1, h0, 0), (x1, h1, 0), (x0, h1, 0)]
                            if rng.random() < 0.5: pts = [(x0, h0, 0), (x1, h0, 0), (x1 if rng.random() < 0.5 else (x0 + x1) / 2, h0 + (h1 - h0) * rng.random(), 0), (x0, h1, 0)]
                            glass.face(pts, 'Glass', False, True)
                    glass.stack.pop()


def slab(k, points, y, t, color, solid=True):
    pts = [Vector((p[0], 0, p[1])) for p in points]
    n = len(pts)
    k.rings([[(p.x, y - t, p.z) for p in pts], [(p.x, y, p.z) for p in pts]], color, (True, True))
    if solid: k.solid(k.m, [(p.x, h, p.z) for p in pts for h in (y - t, y)])


def truss(k, a, b, depth=1.0, color='MetalPlateDark', bays=8, r=0.05):
    a, b = Vector(a), Vector(b)
    down = Vector((0, -depth, 0))
    k.tube(a, b, r * 1.4, None, 4, color, smooth=False)
    k.tube(a + down, b + down, r * 1.4, None, 4, color, smooth=False)
    for i in range(bays):
        p, q = a.lerp(b, i / bays), a.lerp(b, (i + 1) / bays)
        k.tube(p, p + down, r, None, 4, color, smooth=False)
        k.tube(p + down if i % 2 else p, q if i % 2 else q + down, r, None, 4, color, smooth=False)
    k.tube(b, b + down, r, None, 4, color, smooth=False)


def pipe(k, points, r, color='MetalPlate', bands='MetalDark', ice=False, seed=1, every=2.4):
    k.path(points, r, 12, color)
    rng = random.Random(seed)
    for i in range(len(points) - 1):
        a, b = Vector(points[i]), Vector(points[i + 1])
        d = (b - a)
        n = int(d.length / every)
        for q in range(n + 1):
            p = a + d * (q / max(1, n))
            u = d.normalized()
            k.tube(p - u * 0.06, p + u * 0.06, r * 1.13, None, 12, bands)
        if ice and abs(d.normalized().y) < 0.5:
            for q in range(int(d.length / 0.7)):
                p = a + d * rng.random()
                L = rng.uniform(0.25, 0.9)
                k.tube((p.x, p.y - r * 0.9, p.z), (p.x, p.y - r - L, p.z), 0.07, 0.004, 5, 'Ice', smooth=False)


def trestle(k, x, z, y, yaw=0, w=1.6, color='MetalPlateDark'):
    base = ground(x, z)
    with k.frame(x, base, z, yaw):
        for s in (-1, 1): k.box((s * w / 2, (y - base) / 2 - 0.2, 0), (0.16, y - base + 0.4, 0.16), color, (0, 0, -s * 3), 0.02, solid=True)
        k.box((0, y - base, 0), (w + 0.5, 0.18, 0.22), color, bevel=0.02)
        k.tube((-w / 2, 0.3, 0), (w / 2, y - base - 0.3, 0), 0.04, None, 4, color)
        k.tube((w / 2, 0.3, 0), (-w / 2, y - base - 0.3, 0), 0.04, None, 4, color)


def drift(k, x, z, r, h, seed=1, color='Snow', y=None):
    base = ground(x, z) if y is None else y
    k.blob((x, base - 0.1, z), (r, h, r * 0.8), color, 1, 0.1, seed, True, False, 0.8, 0.0)


def locker_row(k, x, y, z, yaw, n=5, color='LabTeal', coats=True, seed=1):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        for i in range(n):
            u = (i - (n - 1) / 2) * 0.52
            open_ = rng.random() < 0.35
            k.box((u, 0.98, 0), (0.5, 1.96, 0.5), color if not open_ else 'MetalDark', bevel=0.012)
            with k.frame(u - 0.24, 0.98, 0.255, -70 if open_ else 0): k.box((0.24, 0, 0), (0.46, 1.84, 0.02), color, bevel=0.006)
            if open_ and coats: k.box((u, 1.15, 0.262), (0.3, 0.9, 0.03), 'LabWhite', bevel=0.012)
            if open_: continue
            for q in range(3): k.box((u, 1.65 + q * 0.05, 0.268), (0.2, 0.014, 0.004), 'MetalDark')
        k.solid(k.m, [(sx * n * 0.26, h, sz * 0.26) for sx in (-1, 1) for h in (0, 1.96) for sz in (-1, 1)])


def console(k, glow, x, y, z, yaw, w=3.0, seed=1, color='LabTeal', tall=True, on=0.6):
    rng = random.Random(seed)
    with k.frame(x, y, z, yaw):
        prof = [(-0.45, 0), (0.42, 0), (0.42, 0.68), (0.1, 0.92), (-0.12, 1.0), (-0.45, 1.0)]
        k.rings([[(s * w / 2, h, q) for q, h in prof] for s in (-1, 1)], lambda i, s: 'LabWhite' if s == 2 else color)
        if tall: k.box((0, 1.5, -0.32), (w, 1.0, 0.24), color, bevel=0.02)
        n = int(w / 0.2)
        for i in range(n):
            u = -w / 2 + (i + 0.5) * w / n
            for r in range(3):
                t = 0.22 + r * 0.27
                p = (u, 0.68 + 0.24 * t + 0.012, 0.42 - 0.32 * t)
                live = rng.random() < on * 0.4
                target = glow if live else k
                target.push(k.m)
                target.box(p, (0.07, 0.03, 0.07), rng.choice(('Red', 'ToxicGlow', 'Hazard')) if live else rng.choice(('MetalDark', 'ClothRed', 'Hazard', 'EyeWhite')), (0, 36, 0))
                target.stack.pop()
        if tall:
            m = max(1, int(w / 0.75))
            for i in range(m):
                u = -w / 2 + (i + 0.5) * w / m
                live = rng.random() < on
                k.box((u, 1.55, -0.195), (0.58, 0.44, 0.02), 'Black', bevel=0.02)
                if live:
                    glow.push(k.m)
                    kind = rng.random()
                    if kind < 0.5:
                        for q in range(5): glow.box((u - 0.2 + q * 0.1, 1.44 + 0.1 * rng.random(), -0.182), (0.05, 0.08 + 0.2 * rng.random(), 0.004), rng.choice(('CoreBlue', 'ToxicGlow', 'Hazard')))
                    else: glow.path([(u - 0.24 + q * 0.06, 1.55 + 0.12 * math.sin(q * 1.4 + i), -0.182) for q in range(9)], 0.012, 3, 'ToxicGlow', smooth=False)
                    glow.stack.pop()
                for q in range(4): k.tube((u - 0.2 + q * 0.13, 1.86, -0.2), (u - 0.2 + q * 0.13, 1.86, -0.165), 0.045, None, 8, 'EyeWhite')
        k.solid(k.m, [(s * w / 2, h, q) for s in (-1, 1) for h, q in ((0, 0.42), (0, -0.45), (2.0 if tall else 1.0, -0.45), (0.9, 0.3), (2.0 if tall else 1.0, -0.2))])


def tank(k, x, z, r=3.0, h=4.4, color='MetalPlate', tilt=0, yaw=0, stripe='HullRed', ladder=True, broken=False):
    with k.stand(x, z, yaw, 0.15, tilt, r=r * 0.7):
        ring = lambda y, q: [(math.cos(math.tau * s / 20) * q, y, math.sin(math.tau * s / 20) * q) for s in range(20)]
        k.rings([ring(0, r), ring(h * 0.62, r), ring(h * 0.72, r), ring(h, r), ring(h + 0.5, r * 0.55), ring(h + 0.62, 0.05)], lambda i, s: stripe if i == 1 else color, (True, True), True)
        for y in (h * 0.3, h * 0.62, h): k.rings([ring(y - 0.05, r), ring(y - 0.05, r + 0.06), ring(y + 0.05, r + 0.06), ring(y + 0.05, r)], 'MetalPlateDark', (False, False), True)
        if ladder:
            for s in (-0.22, 0.22): k.tube((s, 0, r + 0.12), (s, h + 0.4, r + 0.12), 0.03, None, 4, 'MetalDark')
            for q in range(int(h / 0.34)): k.tube((-0.22, 0.3 + q * 0.34, r + 0.12), (0.22, 0.3 + q * 0.34, r + 0.12), 0.02, None, 4, 'MetalDark')
        k.solid(k.m, [(math.cos(math.tau * s / 12) * r, y, math.sin(math.tau * s / 12) * r) for s in range(12) for y in (0, h)])


def watchtower(k, x, z, yaw=0, h=6.5, lean=0):
    with k.stand(x, z, yaw, 0.2, 0, lean):
        for sx in (-1, 1):
            for sz in (-1, 1): k.tube((sx * 1.4, 0, sz * 1.4), (sx * 1.05, h, sz * 1.05), 0.09, None, 5, 'MetalPlateDark')
        for q in range(3):
            y0, y1 = h * q / 3, h * (q + 1) / 3
            w0, w1 = 1.4 - 0.35 * q / 3, 1.4 - 0.35 * (q + 1) / 3
            for s in (-1, 1):
                k.tube((-w0, y0, s * w0), (w1, y1, s * w1), 0.04, None, 4, 'MetalPlateDark')
                k.tube((s * w0, y0, w0), (s * w1, y1, -w1), 0.04, None, 4, 'MetalPlateDark')
        k.box((0, h, 0), (3.0, 0.16, 3.0), 'WoodDark', bevel=0.02, solid=True)
        for s in (-1, 1):
            k.box((s * 1.42, h + 0.55, 0), (0.1, 1.0, 2.9), 'MetalPlate', bevel=0.02)
            k.box((0, h + 0.55, s * 1.42), (2.9, 1.0, 0.1), 'MetalPlate', bevel=0.02) if s < 0 else k.box((0.7, h + 0.55, 1.42), (1.4, 1.0, 0.1), 'MetalPlate', bevel=0.02)
            for q in (-1, 1): k.tube((s * 1.35, h, q * 1.35), (s * 1.35, h + 2.3, q * 1.35), 0.05, None, 4, 'MetalPlateDark')
        k.rings([[(sx * 1.8, h + 2.3, sz * 1.8) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [(sx * 0.1, h + 3.1, sz * 0.1) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]], 'RoofSlate')
        for s in (-0.25, 0.25): k.tube((s, 0, 1.62), (s, h + 0.9, 1.52), 0.03, None, 4, 'MetalDark')
        for q in range(int(h / 0.36)): k.tube((-0.25, 0.3 + q * 0.36, 1.6), (0.25, 0.3 + q * 0.36, 1.6), 0.02, None, 4, 'MetalDark')
        k.solid(k.m, [(sx * 1.3, y, sz * 1.3) for sx in (-1, 1) for y in (0, h * 0.9) for sz in (-1, 1)])


def bus(k, x, z, yaw=0, color='PlasterOchre', band='Airliner', tilt=0):
    base = low_ground(x, z, 1.2)
    with k.frame(x, base - 0.1, z, yaw, 0, tilt):
        k.box((0, 0.72, 0), (2.4, 0.5, 8.6), band, bevel=0.06)
        for s in (-1, 1):
            for i in range(7):
                if s > 0 and i in (1, 5): continue
                u = -3.6 + i * 1.2
                k.box((s * 1.17, 1.28, u), (0.06, 0.62, 1.2), color)
                k.box((s * 1.17, 2.0, u + 0.56), (0.07, 0.9, 0.1), color)
            k.box((s * 1.17, 2.55, 0), (0.07, 0.24, 8.4), color)
        for zz in (-4.24, 4.24):
            k.box((0, 1.28, zz), (2.38, 0.7, 0.07), color, bevel=0.02)
            k.box((0, 2.56, zz), (2.38, 0.24, 0.07), color)
            for s in (-1.1, 0, 1.1): k.box((s, 2.0, zz), (0.09, 0.9, 0.07), color)
        k.box((0, 2.72, 0), (2.42, 0.14, 8.6), band, bevel=0.06)
        k.box((0, 0.98, 0), (2.26, 0.04, 8.3), 'MetalDark')
        for i in range(6):
            for s in (-0.72, 0.62):
                if (i, s) in ((1, 0.62), (4, 0.62)): continue
                with k.frame(s, 1.0, -3.2 + i * 1.12):
                    k.box((0, 0.36, 0), (0.86, 0.1, 0.42), 'ClothRed', bevel=0.03)
                    k.box((0, 0.7, -0.2), (0.86, 0.62, 0.09), 'ClothRed', (0, -8, 0), 0.03)
        for s in (-0.8, 0.8): k.box((s, 0.95, 4.3), (0.34, 0.2, 0.05), 'EyeWhite', bevel=0.03)
        for s in (-1, 1):
            for zz in (-2.7, 2.6):
                with k.frame(s * 1.02, 0.42, zz, 90): wheel(k, 0.46, 0.3)
        for zz, yw in ((-2.4, 34), (2.4, -28)):
            with k.frame(1.2, 1.62, zz, yw): k.box((0.0, 0, 0.3), (0.05, 1.5, 0.56), color, bevel=0.01)
        k.solid(k.m, [(sx * 1.2, h, sz * 4.3) for sx in (-1, 1) for h in (0, 2.8) for sz in (-1, 1)])
