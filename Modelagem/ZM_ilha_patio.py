from ZM_ilha_terreo import *

piso_ = 0.06
cantos_ = {}
aventais = {
    'frente': [(-38.0, 36.0), (-26.0, 47.0), (-18.0, 52.4), (18.0, 52.4), (26.0, 47.0), (38.0, 36.0), (10.0, 36.0), (10.0, 38.5), (-21.0, 38.5), (-21.0, 36.0)],
    'oeste': [(-45.5, -11.0), (-53.6, -11.0), (-55.2, -2.0), (-55.2, 7.0), (-53.6, 14.6), (-45.5, 14.6)],
    'sul': [(3.0, -36.0), (3.0, -54.4), (13.0, -53.8), (23.0, -50.0), (31.0, -44.8), (37.6, -36.0)],
    'leste_a': [(45.5, 9.5), (54.8, 9.5), (53.2, 15.6), (50.4, 21.8), (45.5, 21.8)],
    'leste_b': [(50.5, 9.5), (50.5, -12.5), (53.6, -12.5), (55.3, -5.0), (55.3, 4.0), (54.8, 9.5)]}
convexos = {'frente': ([(-38.0, 36.0), (-26.0, 47.0), (-18.0, 52.4), (-21.0, 38.5), (-21.0, 36.0)], [(-21.0, 38.5), (-18.0, 52.4), (18.0, 52.4), (10.0, 38.5)], [(10.0, 36.0), (10.0, 38.5), (18.0, 52.4), (26.0, 47.0), (38.0, 36.0)])}


def anti(pts):
    area = sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(pts, pts[1:] + pts[:1]))
    return pts if area < 0 else pts[::-1]


def avental(k, nome, seed):
    rng = random.Random(seed)
    pts = anti(aventais[nome])
    for q in convexos.get(nome, (aventais[nome],)):
        k.face([(x, piso_, z) for x, z in anti(q)], 'Asphalt')
        k.solid(k.m, [(x, h, z) for x, z in q for h in (-0.2, piso_)])
    n = len(pts)
    for i, ((ax, az), (bx, bz)) in enumerate(zip(pts, pts[1:] + pts[:1])):
        if min(math.hypot(ax, az), math.hypot(bx, bz)) < 44 and nome in ('frente', 'sul') or abs(ax) <= 50.5 and abs(bx) <= 50.5 and ax == bx and nome not in ('frente', 'sul') or nome.startswith('leste') and az == 9.5 == bz: continue
        dx, dz = bx - ax, bz - az
        l = math.hypot(dx, dz)
        ux, uz = dx / l, dz / l
        fx, fz = -uz, ux
        if fx * ax + fz * az < 0: fx, fz = -fx, -fz
        for c in ((ax, az), (bx, bz)): cantos_.setdefault(c, []).append((fx, fz))
        m = max(1, round(l / 1.7))
        beira = [(ax + dx * j / m + fx * (0.0 if j in (0, m) else rng.uniform(-0.35, 0.3)), az + dz * j / m + fz * (0.0 if j in (0, m) else rng.uniform(-0.35, 0.3))) for j in range(m + 1)]
        for (px, pz), (qx, qz) in zip(beira, beira[1:]):
            lim = lambda x, z, e: (x + fx * e, z + fz * e) if math.hypot(x + fx * e, z + fz * e) < 55.9 else (x * 55.9 / math.hypot(x, z), z * 55.9 / math.hypot(x, z))
            r0, r1 = lim(px, pz, 0.85), lim(qx, qz, 0.85)
            f = k.face([(px - fx * 0.5, piso_ + 0.026, pz - fz * 0.5), (qx - fx * 0.5, piso_ + 0.026, qz - fz * 0.5), (qx, piso_ + 0.026, qz), (px, piso_ + 0.026, pz)], 'Gravel')
            g = k.face([(px, piso_ + 0.026, pz), (qx, piso_ + 0.026, qz), (r1[0], -0.03, r1[1]), (r0[0], -0.03, r0[1])], 'Gravel')
            for h in (f, g):
                h.normal_update()
                if h.normal.y < 0: h.normal_flip()
            if rng.random() < 0.5 and math.hypot((px + qx) / 2 + fx * 0.3, (pz + qz) / 2 + fz * 0.3) < 55.4: capim(k, (px + qx) / 2 + fx * 0.3, (pz + qz) / 2 + fz * 0.3, 4, seed * 50 + i * 9 + round(px), y=0.02)


def guia(k, ax, az, bx, bz, falhas=(), seed=1):
    rng = random.Random(seed)
    l = math.hypot(bx - ax, bz - az)
    yaw = math.degrees(math.atan2(bx - ax, bz - az))
    n = max(1, round(l / 1.5))
    for i in range(n):
        if i in falhas: continue
        t = (i + 0.5) / n
        k.box((ax + (bx - ax) * t, piso_ + 0.05, az + (bz - az) * t), (0.2, 0.18, l / n - 0.03), 'Concrete' if rng.random() < 0.7 else 'ConcreteDark', (yaw, 0, rng.choice((0, 0, 0, 5))))


def risco(k, a, b, w=0.12, cor='PlasterCream', falha=0.0, seed=1, alto=0.0125):
    rng = random.Random(seed)
    ax, az, bx, bz = *a, *b
    l = math.hypot(bx - ax, bz - az)
    ux, uz = (bx - ax) / l, (bz - az) / l
    n = max(1, round(l / 0.9))
    for i in range(n):
        if rng.random() < falha: continue
        p, q = l * i / n, l * (i + 1) / n
        pts = [(ax + ux * t - uz * s * w / 2, piso_ + alto, az + uz * t + ux * s * w / 2) for t, s in ((p, -1), (p, 1), (q, 1), (q, -1))]
        f = k.face(pts, cor)
        f.normal_update()
        if f.normal.y < 0: f.normal_flip()


def pneus(k, pontos, bitola=1.5, w=0.2, cor='BasaltDark', alto=0.019):
    pts = []
    c = [Vector((p[0], 0, p[1])) for p in pontos]
    for i in range(len(c) - 1):
        a, b, d, e = c[max(0, i - 1)], c[i], c[i + 1], c[min(len(c) - 1, i + 2)]
        for j in range(6):
            t = j / 6
            pts.append(0.5 * ((2 * b) + (d - a) * t + (2 * a - 5 * b + 4 * d - e) * t * t + (3 * b - a - 3 * d + e) * t * t * t))
    pts.append(c[-1])
    for i, (a, b) in enumerate(zip(pts, pts[1:])):
        if i % 7 == 6: continue
        na = (pts[min(i + 1, len(pts) - 1)] - pts[max(0, i - 1)]).normalized()
        nb = (pts[min(i + 2, len(pts) - 1)] - pts[i]).normalized()
        for s in (-1, 1):
            la, lb = Vector((na.z, 0, -na.x)), Vector((nb.z, 0, -nb.x))
            q = [a + la * (s * bitola / 2 - w / 2), a + la * (s * bitola / 2 + w / 2), b + lb * (s * bitola / 2 + w / 2), b + lb * (s * bitola / 2 - w / 2)]
            f = k.face([(p.x, piso_ + alto, p.z) for p in q], cor)
            f.normal_update()
            if f.normal.y < 0: f.normal_flip()


def remendo(k, x, z, r, seed=1, cor='BasaltDark', alto=0.006):
    a = seed * 1.7
    n = 14
    k.face([(x + math.sin(math.tau * i / n) * r * (1 + 0.24 * math.sin(2 * math.tau * i / n + a) + 0.12 * math.sin(5 * math.tau * i / n + a)), piso_ + alto, z + math.cos(math.tau * i / n) * r * (1 + 0.24 * math.sin(2 * math.tau * i / n + a) + 0.12 * math.sin(5 * math.tau * i / n + a))) for i in range(n)], cor)


def poste_rua(k, g, x, z, yaw=0, h=5.4, aceso=False, torto=0.0):
    with k.frame(x, piso_ - 0.06, z, yaw, 0, torto):
        k.tube((0, -0.1, 0), (0, 0.35, 0), 0.15, 0.1, 8, 'ConcreteDark')
        k.tube((0, 0.35, 0), (0, h, 0), 0.075, 0.05, 7, 'MetalPlateDark')
        k.path([(0, h - 0.05, 0), (0, h + 0.25, 0.35), (0, h + 0.3, 1.1)], 0.04, 6, 'MetalPlateDark')
        k.box((0, h + 0.29, 1.35), (0.24, 0.12, 0.7), 'MetalDark', bevel=0.02)
        alvo = g if aceso else k
        alvo.push(k.m)
        alvo.box((0, h + 0.222, 1.38), (0.17, 0.02, 0.56), 'Flash' if aceso else 'EyeWhite')
        alvo.stack.pop()
        k.solid(k.m, [(sx * 0.1, y, sz * 0.1) for sx in (-1, 1) for sz in (-1, 1) for y in (0, 3)])


def mastro(k, x, z, yaw=0, h=7.4, pano=None):
    with k.frame(x, 0.1, z, yaw):
        k.tube((0, 0, 0), (0, 0.16, 0), 0.24, 0.2, 10, 'ConcreteDark')
        k.tube((0, 0.16, 0), (0, h, 0), 0.05, 0.035, 7, 'MetalLight')
        k.blob((0, h + 0.05, 0), 0.08, 'Brass', 0)
        if not pano: return
        f = lambda u, v: (0.04 + 1.5 * u, h - 0.12 - 0.95 * v - 0.95 * u * u, 0.14 * math.sin(u * 7 + v * 1.5))
        for i in range(6):
            fim = 1.0 if i < 4 else (0.62 if i == 4 else 0.3)
            for (v0, v1, cor) in ((0.0, 0.5, pano), (0.5, 1.0, 'EyeWhite')):
                pts = [f(i / 6, v0 * fim), f((i + 1) / 6, v0 * fim), f((i + 1) / 6, v1 * fim), f(i / 6, v1 * fim)]
                for l in (1, -1): k.face(pts[::l], cor)


def ponto_de_onibus(k, x, z, yaw=0):
    with k.frame(x, piso_, z, yaw):
        k.box((0, 0.05, 0), (3.6, 0.1, 1.7), 'Concrete')
        for s in (-1, 1):
            k.box((s * 1.55, 1.25, -0.62), (0.1, 2.3, 0.1), 'MetalPlateDark')
            k.box((s * 1.55, 1.25, 0.5), (0.1, 2.3, 0.1), 'MetalPlateDark')
            k.box((s * 1.55, 1.3, -0.06), (0.04, 1.5, 1.0), 'SteelGrayLight')
        k.box((0, 1.4, -0.62), (2.98, 1.3, 0.05), 'LabTeal')
        k.box((0, 1.72, -0.588), (1.5, 0.6, 0.02), 'EyeWhite')
        k.box((0, 2.46, -0.02), (3.6, 0.12, 1.7), 'AirlinerTeal', bevel=0.03)
        k.box((0, 0.52, -0.32), (2.6, 0.06, 0.42), 'WoodLight', bevel=0.01)
        for s in (-1, 1): k.box((s * 1.05, 0.3, -0.32), (0.08, 0.4, 0.34), 'MetalPlateDark')
        k.solid(k.m, [(sx * 1.62, y, sz) for sx in (-1, 1) for y in (0, 2.4) for sz in (-0.68, -0.1)])
        q = k.m @ Vector((0, 1.72, -0.578))
    letras_parede(k, 'NÃO PASSA', q.x, q.y, q.z, yaw, 0.2, 'HullRed', 1.35, 0.008)


def cofre_carga(k, x, y, z, yaw=0, cor='HullRed', comp=6.0, texto=None):
    with k.frame(x, y, z, yaw):
        w, h = 1.2, 2.55
        k.box((0, h / 2 + 0.03, 0), (2 * w - 0.12, h - 0.16, comp - 0.12), cor)
        for sx in (-1, 1):
            for sz in (-1, 1): k.box((sx * (w - 0.06), h / 2, sz * (comp / 2 - 0.06)), (0.14, h, 0.14), 'MetalPlateDark')
            for yy in (0.08, h - 0.07): k.box((sx * (w - 0.05), yy, 0), (0.13, 0.15, comp - 0.24), 'MetalPlateDark')
            for i in range(6): k.box((sx * (w - 0.045), h / 2, -comp / 2 + 0.6 + i * (comp - 1.2) / 5), (0.05, h - 0.42, 0.42), cor)
        for sz in (-1, 1):
            for yy in (0.08, h - 0.07): k.box((0, yy, sz * (comp / 2 - 0.05)), (2 * w - 0.26, 0.15, 0.13), 'MetalPlateDark')
        for u in (-0.85, -0.3, 0.3, 0.85): k.tube((u, 0.18, comp / 2 + 0.0), (u, h - 0.16, comp / 2 + 0.0), 0.025, None, 5, 'MetalLight')
        k.box((0, h / 2, comp / 2 - 0.045), (0.03, h - 0.3, 0.05), 'Black')
        k.solid(k.m, [(sx * w, yy, sz * comp / 2) for sx in (-1, 1) for yy in (0, h) for sz in (-1, 1)])
        q = k.m @ Vector((w - 0.0, h * 0.62, 0))
    if texto: letras_parede(k, texto, q.x, q.y, q.z, yaw + 90, 0.5, 'EyeWhite', 3.4, 0.012)


def roda(k, x, y, z, r=0.38, w=0.24, lado=1, murcho=0.0):
    k.tube((x - w / 2, y + r - murcho, z), (x + w / 2, y + r - murcho, z), r, None, 14, 'Rubber')
    fora_ = x + lado * w / 2
    k.tube((fora_ - lado * 0.01, y + r - murcho, z), (fora_ + lado * 0.012, y + r - murcho, z), r * 0.6, None, 10, 'MetalLight')
    k.tube((fora_ + lado * 0.012, y + r - murcho, z), (fora_ + lado * 0.04, y + r - murcho, z), r * 0.2, None, 6, 'MetalPlateDark')


def chapa(k, pts, cor):
    f = k.face(pts, cor)
    f.normal_update()
    return f


def painel(k, pts, fora_, cor, e=0.012):
    n = Vector(fora_).normalized() * e
    f = k.face([Vector(p) + n for p in pts], cor)
    f.normal_update()
    if f.normal.dot(k.m.to_3x3() @ Vector(fora_)) < 0: f.normal_flip()


def furgao(k, x, z, yaw=0, cor='EyeWhite', faixa='HullRed', vidro_='IceDark', cruz=True):
    with k.frame(x, piso_, z, yaw):
        for sx in (-1, 1):
            for zz, m in ((-1.62, 0.07 if sx > 0 else 0.0), (1.6, 0.0)): roda(k, sx * 0.84, 0, zz, 0.36, 0.22, sx, m)
        with k.frame(0, 0, 0, 0, -0.6, 0.9):
            b, t = 1.0, 0.9
            k.hull([(s_ * b, 0.42, q) for s_ in (-1, 1) for q in (-2.58, 1.86)] + [(s_ * b, 1.32, q) for s_ in (-1, 1) for q in (-2.6, 1.8)] + [(s_ * t, 2.3, q) for s_ in (-1, 1) for q in (-2.52, 0.86)], cor)
            k.hull([(s_ * b * 0.99, h, q) for s_ in (-1, 1) for h, q in ((0.42, 1.8), (1.3, 1.8), (1.12, 2.5), (0.98, 2.62), (0.42, 2.62))], cor)
            for zz in (-1.62, 1.6):
                for s_ in (-1, 1): painel(k, [(s_ * 1.0, 0.42 + math.sin(math.pi * i / 8) * 0.44, zz + math.cos(math.pi * i / 8) * 0.47) for i in range(9)], (s_, 0, 0), 'Black', 0.008)
            painel(k, [(-0.82, 1.4, 1.728), (0.82, 1.4, 1.728), (0.76, 2.14, 1.014), (-0.76, 2.14, 1.014)], (0, 0.69, 0.72), vidro_)
            for s_ in (-1, 1):
                painel(k, [(s_ * 0.985, 1.4, 1.46), (s_ * 0.985, 1.4, 0.42), (s_ * 0.925, 2.06, 0.42), (s_ * 0.925, 2.06, 0.92)], (s_, 0.09, 0), vidro_)
                painel(k, [(s_ * 1.0, 0.92, -2.5), (s_ * 1.0, 0.92, 1.7), (s_ * 1.0, 1.12, 1.7), (s_ * 1.0, 1.12, -2.5)], (s_, 0, 0), faixa, 0.007)
                k.box((s_ * 1.005, 1.2, 0.3), (0.02, 0.05, 0.16), 'MetalDark')
                k.box((s_ * 1.13, 1.5, 1.42), (0.2, 0.24, 0.07), 'Black', bevel=0.01)
                k.box((s_ * 0.74, 0.86, 2.62), (0.34, 0.2, 0.04), 'Flash')
                k.box((s_ * 0.88, 1.2, -2.6), (0.14, 0.36, 0.05), 'HullRed')
                painel(k, [(s_ * 0.07, 1.46, -2.6), (s_ * 0.76, 1.46, -2.6), (s_ * 0.72, 2.06, -2.54), (s_ * 0.07, 2.06, -2.54)], (0, 0.1, -1), vidro_)
                if cruz:
                    painel(k, [(s_ * 0.982, 1.5, -1.2), (s_ * 0.982, 1.5, -0.98), (s_ * 0.919, 2.12, -0.98), (s_ * 0.919, 2.12, -1.2)], (s_, 0.09, 0), faixa, 0.012)
                    painel(k, [(s_ * 0.962, 1.7, -1.4), (s_ * 0.962, 1.7, -0.78), (s_ * 0.94, 1.92, -0.78), (s_ * 0.94, 1.92, -1.4)], (s_, 0.09, 0), faixa, 0.02)
            k.box((0, 0.5, 2.66), (1.94, 0.2, 0.12), 'MetalPlateDark', bevel=0.02)
            k.box((0, 0.5, -2.64), (1.94, 0.18, 0.12), 'MetalPlateDark', bevel=0.02)
            k.box((0, 0.84, 2.625), (0.94, 0.2, 0.03), 'Black')
            k.box((0, 1.3, -2.61), (0.02, 1.6, 0.02), 'MetalDark')
            if cruz:
                k.box((0, 2.35, 0.5), (1.3, 0.1, 0.24), 'MetalPlateDark')
                for s_ in (-1, 1): k.box((s_ * 0.4, 2.45, 0.5), (0.46, 0.12, 0.2), 'HullRed', bevel=0.02)
        k.solid(k.m, [(s_ * 1.0, h, q) for s_ in (-1, 1) for h, q in ((0.1, -2.65), (0.1, 2.65), (1.1, 2.65), (1.35, 1.8), (2.3, 0.86), (2.3, -2.6))])


def carreta(k, x, z, yaw=0, cor='MechaYellow', carga=True, seed=1):
    rng = random.Random(seed)
    with k.frame(x, piso_, z, yaw):
        for sx in (-1, 1):
            for zz in (2.55, -1.9, -3.0): roda(k, sx * 0.92, 0, zz, 0.48, 0.3, sx, 0.06 if (sx, zz) == (1, 2.55) else 0.0)
        for s_ in (-1, 1): k.box((s_ * 0.42, 0.86, -0.4), (0.14, 0.22, 7.0), 'MetalDark')
        k.box((0, 1.05, -1.45), (2.3, 0.14, 5.5), 'WoodDark')
        k.box((0, 0.99, -1.45), (2.34, 0.16, 5.44), 'MetalPlateDark')
        k.box((0, 1.62, 1.22), (2.26, 1.1, 0.09), cor)
        for s_ in (-1, 1):
            for q in range(4): k.box((s_ * 1.13, 1.42, -3.9 + q * 1.55), (0.08, 0.66, 0.1), cor)
            k.box((s_ * 0.73, 0.62, 0.35), (0.52, 0.42, 1.1), 'MetalPlate', bevel=0.03)
            k.box((s_ * 0.95, 0.88, -4.22), (0.26, 0.12, 0.05), 'HullRed')
        k.hull([(s_ * 1.12, h, q) for s_ in (-1, 1) for h, q in ((0.72, 1.62), (0.72, 3.5), (1.5, 3.54), (1.5, 1.6))] + [(s_ * 1.02, 2.68, q) for s_ in (-1, 1) for q in (1.66, 3.18)], cor)
        for s_ in (-1, 1): painel(k, [(s_ * 1.12, 0.72 + math.sin(math.pi * i / 8) * 0.34, 2.55 + math.cos(math.pi * i / 8) * 0.6) for i in range(9)], (s_, 0, 0), 'Black', 0.008)
        painel(k, [(-0.95, 1.58, 3.518), (0.95, 1.58, 3.518), (0.88, 2.5, 3.235), (-0.88, 2.5, 3.235)], (0, 0.29, 0.95), 'IceDark')
        for s_ in (-1, 1):
            painel(k, [(s_ * 1.112, 1.58, 3.3), (s_ * 1.112, 1.58, 2.1), (s_ * 1.042, 2.42, 2.1), (s_ * 1.042, 2.42, 3.1)], (s_, 0.08, 0), 'IceDark')
            k.box((s_ * 1.125, 1.36, 2.2), (0.02, 0.05, 0.18), 'MetalDark')
            k.box((s_ * 1.3, 1.9, 3.36), (0.24, 0.42, 0.08), 'Black', bevel=0.01)
            k.box((s_ * 0.86, 0.98, 3.53), (0.3, 0.2, 0.05), 'Flash')
        for q in range(4): k.box((0, 0.94 + q * 0.13, 3.535), (1.2, 0.06, 0.04), 'Black')
        k.box((0, 0.6, 3.56), (2.3, 0.26, 0.16), 'MetalPlateDark', bevel=0.02)
        k.tube((-0.95, 0.9, 1.55), (-0.95, 3.0, 1.55), 0.06, None, 8, 'Rust')
        if carga:
            for c in range(2):
                for i in range(6 - c):
                    h, u = 1.2 + c * 0.165, -0.5 + 0.1 * c + i * 0.2
                    d = rng.uniform(-0.15, 0.15)
                    k.tube((u, h, -4.5 + d), (u, h, 1.1), 0.088, None, 6, 'Rust' if rng.random() < 0.3 else 'SteelGrayDark', (True, False))
            for q in (-3.2, -0.6): k.box((0, 1.47, q), (1.36, 0.03, 0.09), 'HullRed')
        k.solid(k.m, [(s_ * 1.16, h, q) for s_ in (-1, 1) for h in (0.1, 1.45) for q in (-4.3, 1.3)])
        k.solid(k.m, [(s_ * 1.12, h, q) for s_ in (-1, 1) for h, q in ((0.1, 1.3), (0.1, 3.62), (1.5, 3.55), (2.68, 3.18), (2.68, 1.62))])


def emendas(k):
    for (x, z), normais in cantos_.items():
        if len(normais) != 2: continue
        pts = [(x, piso_ + 0.026, z)]
        for fx, fz in normais:
            ex, ez = x + fx * 0.85, z + fz * 0.85
            e = min(1.0, 55.9 / math.hypot(ex, ez))
            pts.append((ex * e, -0.03, ez * e))
        if math.dist(pts[1], pts[2]) < 0.01: continue
        f = k.face(pts, 'Gravel')
        f.normal_update()
        if f.normal.y < 0: f.normal_flip()


def patio_novo(o):
    k, g, v, c = Kit('malha;patio_b'), Kit('brilho;patio_b'), Kit('vidro;patio_b'), Kit('cristal;patio_b')
    usar(k, g, v, c)
    cantos_.clear()
    for i, nome in enumerate(aventais): avental(k, nome, i + 3)
    emendas(k)
    y = piso_
    guia(k, -20.9, 38.62, -3.2, 38.62, (4,), 1)
    guia(k, 3.2, 38.62, 9.9, 38.62, (), 2)
    guia(k, 10.4, 36.12, 37.4, 36.12, (7, 13), 3)
    guia(k, -37.4, 36.12, -21.2, 36.12, (3,), 4)
    guia(k, -45.62, -10.8, -45.62, -0.6, (2,), 5)
    guia(k, -45.62, 6.4, -45.62, 14.4, (), 6)
    for i in range(6): risco(k, (0, 39.6 + i * 2.2), (0, 40.9 + i * 2.2), 0.14, 'Hazard', 0.0, i)
    for s in (-1, 1): risco(k, (s * 3.5, 39.2), (s * 3.5, 51.7), 0.12, 'PlasterCream', 0.22, 11 + s)
    for i in range(7): risco(k, (9.6 + i * 2.75, 37.0 + (1.9 if i == 0 else 0)), (9.6 + i * 2.75, 42.2), 0.12, 'PlasterCream', 0.2, 20 + i)
    risco(k, (9.6, 42.2), (26.1, 42.2), 0.12, 'PlasterCream', 0.2, 31)
    carro_queimado(11.0, y, 39.8, 183, 6, modelo='carro', queimado=False, cor='ClothBlue', batida=0.1, detalhe=0.4)
    pneus(k, [(-1.6, 51.6), (-2.6, 47.4), (-7.0, 43.8), (-13.0, 43.0), (-18.6, 43.6)], 1.7, 0.24)
    carreta(k, -20.8, 43.9, 281, 'AirlinerTeal', False, 3)
    pneus(k, [(1.6, 51.8), (2.2, 47.4), (7.4, 44.4), (17.0, 45.0), (19.0, 42.8)], 1.4, 0.18)
    ponto_de_onibus(k, -8.6, 41.6, 0)
    mala(-7.2, y + 0.0, 43.1, 14, 3, cor='ClothNavy')
    mala(-9.5, y + 0.0, 43.3, 100, 5, cor='ClothBrown', estado='aberta')
    furgao(k, 19.2, 39.8, 176, 'ClothOlive', 'EyeWhite', cruz=False)
    for i, x in enumerate((5.0, 6.5, 8.0)): mastro(k, x, 37.5, 24 + 12 * i, 7.4 - 0.2 * i, (None, 'AirlinerTeal', None)[i])
    for x, z, a, on, t in ((-4.6, 45.6, 90, False, 0), (4.6, 41.2, 270, True, 0), (4.6, 50.2, 270, False, 4), (28.4, 42.4, 200, False, 0), (-28.0, 43.0, 150, False, -3)): poste_rua(k, g, x, z, a, 5.4, on, t)
    cofre_carga(k, -31.2, y, 39.2, 118, 'ClothBlue')
    for i, (x, z, r) in enumerate(((-5.4, 48.8, 1.3), (12.6, 47.6, 1.7), (-14.6, 48.2, 1.2), (21.6, 44.8, 0.9), (1.9, 43.4, 0.8), (-24.0, 40.4, 1.1))): remendo(k, x, z, r, i + 2)
    for x, z, r, s in ((-3.0, 44.4, 1.0, 5), (8.9, 46.0, 1.25, 8), (29.8, 38.6, 0.9, 11)): poca_fora(x, z, r, s)
    risco(k, (-46.4, 0.4), (-54.3, -0.6), 0.14, 'Hazard', 0.2, 41)
    risco(k, (-46.4, 5.8), (-54.3, 6.6), 0.14, 'Hazard', 0.2, 42)
    pneus(k, [(-54.2, 3.4), (-51.0, 3.2), (-48.2, 5.4), (-47.6, 9.2)], 1.6, 0.22)
    furgao(k, -48.9, 10.7, 12)
    placa(-46.4, y, -2.0, 270, 3, texto='AMBULÂNCIA', simbolo='cruz', cor='HullRed', montagem='poste')
    poste_rua(k, g, -47.2, -6.4, 250, 5.4, False, 2)
    cofre_carga(k, -50.4, y, -8.0, 84, 'EyeWhite')
    for i, (x, z, r) in enumerate(((-51.6, 1.0, 1.0), (-48.4, -4.4, 1.2), (-52.0, 8.4, 0.8))): remendo(k, x, z, r, i + 9)
    poca_fora(-49.4, -2.2, 1.1, 14)
    for s in (-1, 1): risco(k, (12.0 + s * 3.1, -37.0), (12.0 + s * 3.4, -51.9), 0.14, 'Hazard', 0.18, 50 + s)
    pneus(k, [(12.4, -52.7), (12.0, -46.0), (11.8, -37.0)], 1.8, 0.24)
    pneus(k, [(13.0, -52.4), (14.6, -47.0), (18.0, -43.6), (20.4, -42.8)], 1.8, 0.24)
    carreta(k, 22.6, -41.9, 72, 'MechaYellow', True, 5)
    cavalete_de_fora(k, 30.4, y, -39.4, 90, 6.0, 21, 3, 2.2)
    feixe_hastes(k, 6.2, y, -43.6, 90, 8.0, 6, 2, seed=11)
    cofre_carga(k, 5.6, y, -51.0, 8, 'LabTeal', texto='BROCAS')
    poste_rua(k, g, 17.4, -38.0, 330, 5.4, False, 0)
    for i, (x, z, r) in enumerate(((16.4, -49.0, 1.3), (9.6, -40.2, 1.0), (26.6, -44.0, 1.1))): remendo(k, x, z, r, i + 15)
    poca_fora(14.2, -41.8, 1.2, 17)
    poca_fora(8.2, -47.6, 0.9, 19)
    pneus(k, [(53.3, 10.7), (50.0, 11.2), (46.0, 10.8)], 1.7, 0.22)
    pneus(k, [(54.1, -2.2), (52.6, -1.8), (50.8, -1.5)], 1.7, 0.22)
    for s, x in ((-1, 7.6), (1, 14.0)): risco(k, (46.0, x), (52.8, x), 0.14, 'Hazard', 0.2, 60 + s) if s > 0 else None
    cofre_carga(k, 47.9, y, 18.4, 4, 'ClothOlive')
    for i in range(3): wheel_pilha(k, 51.0, y + i * 0.24, 16.4)
    wheel_pilha(k, 51.7, y, 15.7)
    poste_rua(k, g, 52.0, 6.8, 250, 5.4, False, 0)
    placa(51.4, y, -6.6, 90, 4, texto='RAMPA DE CARGA', simbolo='atencao', cor='Hazard', letra='Black', montagem='poste')
    barreira_concreto(52.8, y, -8.6, 78, 6, quebrada=True)
    for i, (x, z, r) in enumerate(((53.2, 1.6, 1.0), (48.6, 13.0, 0.9))): remendo(k, x, z, r, i + 19)
    poca_fora(53.0, -5.2, 0.8, 23)
    rng = random.Random(29)
    for x, z in ((-23.6, 46.0), (8.4, 50.6), (25.0, 45.6), (-52.4, 12.4), (4.2, -46.6), (27.6, -45.2), (50.9, 17.6), (53.8, 7.6), (-16.4, 50.0), (18.2, 49.6)):
        for q in range(4): capim(k, x + rng.uniform(-0.7, 0.7), z + rng.uniform(-0.7, 0.7), 4, rng.randrange(999), y=piso_)
    k.bake(34)
    g.bake()
    v.bake()
    c.bake(34)


def poca_fora(x, z, r, seed):
    a = Kit('agua;patio_b.poca_%d' % seed)
    n = 20
    raio = lambda t: r * (1 + 0.2 * math.sin(2 * t + seed) + 0.11 * math.sin(3 * t + seed * 2.3))
    a.face([(x + math.sin(math.tau * i / n) * raio(math.tau * i / n), piso_ + 0.034, z + math.cos(math.tau * i / n) * raio(math.tau * i / n)) for i in range(n)], 'Black')
    a.bake()


def cavalete_de_fora(*a):
    from ZM_ilha_denso import cavalete
    cavalete(*a)
