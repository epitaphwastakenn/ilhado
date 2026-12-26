from OCOS_pecas import *

base = 1.585
angulos = (0,)
colunas = [10, 24, 38, 52, 66, 90, 116, 142, 168]
volta = sorted([-a for a in colunas] + colunas)


def topo(p): return vec(p[0], p[1] + base, p[2])


def superficie(ys, ws, fs, bs, square=2.0, keel=None, wide=20, shift=None):
    def spot(a, y, grow=0.0):
        k = spl(y, ys, keel) if keel is not None else 0.0
        p = corte(a, spl(y, ys, ws) + grow, spl(y, ys, fs) + grow, spl(y, ys, bs) + grow, square, k, wide)
        return topo(p + vec(0, y, spl(y, ys, shift) if shift is not None else 0))
    return spot


def concha(pile, spot, ys, angles, tone, trim=None, closed=True, mask=None, thick=0.011, bone='cabeca', low=None, dark=fundo, edge=None, smooth_=36, tint=None):
    grid = [[spot(a, y + (low(a) if low and i == 0 else 0)) for a in angles] for i, y in enumerate(ys)]
    casca(pile, grid, thick, tint or tone, bone, closed, mask, smooth_, dark, edge or trim or tone)
    return grid


def faixa(pile, spot, path, wide, tone, lift=0.006, bone='cabeca', thick=0.01, across=None):
    rows = []
    for i, (a, y) in enumerate(path):
        p, q = path[max(0, i - 1)], path[min(len(path) - 1, i + 1)]
        w = wide if np.isscalar(wide) else wide[i]
        way = spot(*q) - spot(*p)
        c = spot(a, y)
        n = unit(np.cross(spot(a + 2, y) - spot(a - 2, y), spot(a, y + 0.01) - spot(a, y - 0.01)))
        if n @ (c - topo((0, y, 0))) < 0: n = -n
        s = unit(np.cross(n, way))
        rows.append([c + n * lift - s * w / 2, c + n * (lift + 0.002), c + n * lift + s * w / 2])
    mid = np.mean([r[1] for r in rows], axis=0) - topo((0, path[len(path) // 2][1], 0))
    casca(pile, rows, thick, tone, bone, False, None, 40, tone, tone, mid)
    return pile


def olhos_faixa(glow, spot, y0, y1, a0=-68, a1=68, inset=0.02, tone=luz, bone='chama', core=alva):
    grid = [[spot(a, y, -inset) for a in np.linspace(a0, a1, 11)] for y in (y0, y1)]
    casca(glow, grid, 0.004, tone, bone, False, None, 60, tone, tone, (0, 0, 1))
    return glow


def rosto(glow, center=(0, 0.17, 0.02), size=1.0, eyes=0.05, bone='chama', tilt=18, drop=True, tall=1.0):
    c = topo(center)

    def lingua(at, rings, lean, sides=7):
        grid = [[at + vec(math.sin(a) * r + lean[0] * (h / rings[-1][0]) ** 2, h * tall, math.cos(a) * r * 0.78 + lean[1] * (h / rings[-1][0]) ** 2) * vec(size, size, size) for a in np.linspace(0, math.tau, sides + 1)[:-1]] for h, r in rings]
        casca(glow, [[c + q for q in line] for line in grid], 0.003, lambda u, v: 'LumeBlue' if u > 0.7 else luz, bone, True, None, 38, luz, luz)

    if drop:
        lingua(vec(0, -0.07, 0), [(0.0, 0.006), (0.022, 0.034), (0.06, 0.05), (0.105, 0.044), (0.15, 0.028), (0.2, 0.013), (0.262, 0.0015)], (0.016, -0.03))
        lingua(vec(-0.034, -0.05, -0.004), [(0.0, 0.008), (0.03, 0.026), (0.075, 0.02), (0.12, 0.009), (0.165, 0.001)], (-0.03, -0.012), 5)
        lingua(vec(0.036, -0.045, -0.006), [(0.0, 0.008), (0.026, 0.024), (0.06, 0.017), (0.095, 0.007), (0.128, 0.001)], (0.028, -0.012), 5)
    if eyes:
        for s in (-1, 1):
            shape = [(-1, 0.16), (-0.35, 0.6), (0.5, 0.42), (1, -0.1), (0.3, -0.5), (-0.5, -0.36)]
            glow.slab([(x * 0.03 * size, y * 0.016 * size) for x, y in shape], 0.01 * size, alva, bone, euler(0, s * 22, s * -tilt), c + vec(s * eyes * 0.82 * size, 0.012 * size, 0.043 * size), 0.3, 60, False, None, 0.004)
    return glow


def respiros(pile, spot, holes, tone=breu, r=0.0062, bone='cabeca', lift=0.002):
    for a, y in holes:
        c = spot(a, y)
        n = unit(np.cross(spot(a + 2, y) - spot(a - 2, y), spot(a, y + 0.01) - spot(a, y - 0.01)))
        if n @ (c - topo((0, y, 0))) < 0: n = -n
        f = facing(n, (0.1, 1, 0))
        ring = [c + n * lift + f @ vec(math.cos(t) * r, math.sin(t) * r, 0) for t in np.linspace(0, math.tau, 7)[:-1]]
        pile.raw(ring + [c + n * lift], [(6, i, (i + 1) % 6) for i in range(6)], tone, bone, 60)
        face = pile.faces[-1]
        flat = np.cross(pile.points[face[1]] - pile.points[face[0]], pile.points[face[2]] - pile.points[face[0]])
        if flat @ n < 0:
            pile.faces[-6:] = pile.faces[-6:][:, ::-1]
            pile.normals[-6:] = -pile.normals[-6:][:, ::-1]
    return pile


def coifa(pile, glow, tones=(malha, sombra), open_=(44, -0.02, 0.2), low=-0.135, wide=0.225, top=0.2, trim=couro):
    ys = [low, (low - 0.09) / 2, -0.09, -0.066, -0.042, -0.015, 0.02, 0.056, 0.092, 0.128, 0.165, top + 0.03]
    spot = superficie([low, -0.09, -0.045, -0.015, 0.03, 0.08, 0.125, 0.165, top + 0.03], [wide, 0.17, 0.138, 0.134, 0.142, 0.15, 0.154, 0.154, 0.146], [wide * 0.86, 0.15, 0.13, 0.13, 0.146, 0.158, 0.164, 0.166, 0.158], [wide * 0.84, 0.155, 0.14, 0.142, 0.156, 0.165, 0.168, 0.168, 0.16])
    grid = [[spot(a, y - (0.016 * (j % 2) if i < len(ys) - 1 else 0)) for j, a in enumerate(volta)] for i, y in enumerate(ys)]
    before = len(pile.faces)
    casca(pile, grid, 0.012, malha_tint(len(ys) - 1, len(volta), *tones), 'cabeca', True, None, 60, fundo, malha)
    campo, path = oval(open_[0], open_[1], open_[2] + 0.05, 2.3)
    recorta(pile, before, campo)
    fio(pile, [spot(a, y, -0.003) for a, y in path if y < top + 0.02], 0.0095, trim, 'cabeca', 4, False)
    return spot


def elmo_grande(pile, glow, tone=aco, trim=ouro, worn=None):
    ys = [-0.03, 0.03, 0.1, 0.165, 0.187, 0.216, 0.262, 0.325]
    spot = superficie([-0.08, 0.03, 0.1, 0.2, 0.26, 0.325, 0.345], [0.14, 0.15, 0.157, 0.163, 0.161, 0.152, 0.14], [0.172, 0.183, 0.19, 0.19, 0.184, 0.17, 0.155], [0.15, 0.158, 0.166, 0.174, 0.173, 0.163, 0.15], 2.15, [0.014, 0.016, 0.016, 0.012, 0.008, 0.002, 0], 26)
    slit = lambda i, j: not (i == 4 and 10 <= min(abs(volta[j]), abs(volta[(j + 1) % len(volta)])) and max(abs(volta[j]), abs(volta[(j + 1) % len(volta)])) <= 66)
    grid = concha(pile, spot, ys, volta, tone, trim, True, slit, 0.012, low=lambda a: -0.042 * max(0, 1 - abs(a) / 95))
    rim, inner = grid[-1], [topo((0, 0.34, -0.004)) + (p - topo((0, 0.325, -0.004))) * vec(0.93, 1, 0.93) for p in grid[-1]]
    top_ = [topo((0, 0.356, -0.004)) + (p - topo((0, 0.325, -0.004))) * vec(0.45, 1, 0.45) for p in grid[-1]]
    casca(pile, [rim, inner, top_, [topo((0, 0.361, -0.004))] * len(rim)], 0.01, lambda u, v: brilhoso if u < 0.34 else tone, 'cabeca', True, None, 28, fundo, tone, (0, 1, 0))
    faixa(pile, spot, [(0, y) for y in (0.322, 0.262, 0.2, 0.13, 0.05, -0.02, -0.066)], [0.05, 0.036, 0.034, 0.034, 0.036, 0.044, 0.058], trim, 0.004)
    for y, w in ((0.232, 0.026), (0.171, 0.026)): faixa(pile, spot, [(a, y) for a in (-78, -66, -52, -38, -24, -10, 0, 10, 24, 38, 52, 66, 78)], [w * 1.9] + [w] * 11 + [w * 1.9], trim, 0.003)
    for a in (-60, -35, 35, 60): rebite(pile, spot(a, 0.232, 0.012), spot(a, 0.232, 1) - spot(a, 0.232), 0.0075, ourovelho, 'cabeca', 4)
    for a in (-150, -110, -70, 70, 110, 150): rebite(pile, spot(a, 0.306, 0.0), spot(a, 0.306, 1) - spot(a, 0.306), 0.008, brilhoso, 'cabeca', 4)
    holes = [(a, y) for a in (22, 31, 40, 49) for y in (0.115, 0.085, 0.055)]
    respiros(pile, spot, holes)
    respiros(pile, spot, [(-a, y) for a, y in holes if y != 0.055 or a in (31, 40)])
    olhos_faixa(glow, spot, 0.18, 0.222, -70, 70, 0.026)
    rosto(glow, (0, 0.14, 0.0), 0.85, 0)
    return spot


def barbuta(pile, glow, tone=latao, trim=bronze, crest=True, eyes=True, plume=None):
    ys = [-0.06, 0.0, 0.06, 0.115, 0.158, 0.232, 0.288, 0.335, 0.374, 0.396]
    spot = superficie(ys, [0.143, 0.147, 0.151, 0.156, 0.159, 0.159, 0.147, 0.119, 0.074, 0.02], [0.176, 0.184, 0.187, 0.187, 0.186, 0.182, 0.164, 0.13, 0.08, 0.02], [0.14, 0.15, 0.163, 0.172, 0.177, 0.177, 0.165, 0.135, 0.085, 0.02], 2.05, [0.014, 0.016, 0.014, 0.01, 0.006, 0.004, 0.004, 0.003, 0, 0], 24)
    pair = lambda j: (abs(volta[j]), abs(volta[(j + 1) % len(volta)]))
    def slot(i, j):
        near, far = min(pair(j)), max(pair(j))
        if volta[j] > volta[(j + 1) % len(volta)]: return True
        if i == 4: return far > 52
        return not (i < 4 and far <= 10)
    low = lambda a: 0.03 * max(0, 1 - abs(abs(a) - 90) / 60) - 0.035 * max(0, 1 - abs(abs(a) - 22) / 26)
    grid = concha(pile, spot, ys, volta, tone, trim, True, slot, 0.012, low=low)
    edge = [(-10, -0.092), (-10, 0.0), (-10, 0.08), (-10, 0.15), (-14, 0.158), (-32, 0.156), (-50, 0.158), (-54, 0.176), (-54, 0.214), (-50, 0.234), (-30, 0.238), (0, 0.236), (30, 0.238), (50, 0.234), (54, 0.214), (54, 0.176), (50, 0.158), (32, 0.156), (14, 0.158), (10, 0.15), (10, 0.08), (10, 0.0), (10, -0.092)]
    fio(pile, [spot(a, y, 0.001) for a, y in edge], 0.0095, trim, 'cabeca', 4)
    fio(pile, [grid[0][j] for j in range(len(volta))], 0.0085, trim, 'cabeca', 4, True)
    if crest:
        spine = [spot(0, y) for y in (0.25, 0.3, 0.345, 0.38)] + [topo((0, 0.4, -0.01))] + [spot(180, y) for y in (0.37, 0.32, 0.25, 0.17, 0.1)]
        rows = []
        for i, p in enumerate(spine):
            t = i / (len(spine) - 1)
            d = unit(p - topo((0, 0.17, 0)))
            rows.append([p - d * 0.01, p + d * (0.012 + 0.034 * math.sin(math.pi * min(1, t * 1.15 + 0.04)))])
        casca(pile, [[r[0] for r in rows], [r[1] for r in rows]], 0.012, trim, 'cabeca', False, None, 50, trim, trim, (1, 0, 0))
    if plume:
        rail = [spot(0, 0.33, 0.004), spot(0, 0.375, 0.008), topo((0, 0.412, 0)), spot(180, 0.375, 0.008), spot(180, 0.32, 0.006), spot(180, 0.24, 0.004)]
        fio(pile, rail, [0.012, 0.017, 0.019, 0.018, 0.016, 0.012], trim, 'cabeca', 5, False, 0.8, (1, 0, 0))
        spine = [topo((0, 0.392, 0.115)), topo((0, 0.43, 0.04)), topo((0, 0.436, -0.04)), topo((0, 0.4, -0.125)), topo((0, 0.32, -0.19)), topo((0, 0.2, -0.222)), topo((0, 0.06, -0.235)), topo((0, -0.06, -0.25))]
        pelugem(pile, spine, [0.05, 0.1, 0.125, 0.125, 0.115, 0.105, 0.09, 0.03], plume, ('cabeca', 'pluma1', 'pluma2'), (0, 0, 1), 0.042, 2, topo((0, 0.17, -0.02)))
    if eyes: rosto(glow, (0, 0.17, 0.03), 1.0, 0.055)
    return spot


def pelugem(pile, spine, talls, tones, bones, fore, thick=0.034, tufts=3, center=None):
    spine = [vec(*p) for p in spine]
    n = len(spine)
    ts = np.linspace(0, n - 1, (n - 1) * tufts + 1)
    at = lambda t: spl(t, range(n), spine)
    tall = lambda t: float(spl(t, range(n), talls))
    grid_a = []
    for i, t in enumerate(ts):
        p, way = at(t), unit(at(min(n - 1, t + 0.1)) - at(max(0, t - 0.1)))
        across = vec(1, 0, 0) if abs(way[0]) < 0.8 else vec(0, 0, 1)
        up = unit(np.cross(across, way))
        if center is not None and up @ (p - vec(*center)) < 0: up = -up
        if center is None and up[1] < -0.2: up = -up
        if center is None and abs(up[1]) <= 0.2 and up[2] > 0: up = -up
        h = tall(t) * (1.0 if i % 2 else 0.8)
        grid_a.append([p - up * 0.004 - across * thick * 0.5, p + up * h * 0.45 - across * thick * 0.62, p + up * h, p + up * h * 0.45 + across * thick * 0.62, p - up * 0.004 + across * thick * 0.5])
    points = [q for row in grid_a for q in row]
    faces, colors = [], []
    m = 5
    for i in range(len(grid_a) - 1):
        for j in range(m):
            a, b, c, d = i * m + j, i * m + (j + 1) % m, (i + 1) * m + j, (i + 1) * m + (j + 1) % m
            faces += [(a, c, d), (a, d, b)]
            colors += [tones[i % len(tones)]] * 2
    for k in (0, len(grid_a) - 1):
        ring = [k * m + j for j in range(m)]
        faces += [(ring[0], ring[j], ring[j + 1]) for j in range(1, m - 1)]
        colors += [tones[0]] * (m - 2)
    points, faces = np.array(points), np.array(faces)
    heart = points.reshape(-1, m, 3).mean(axis=1)
    for f in range(len(faces)):
        c = points[faces[f]].mean(axis=0)
        near = heart[np.argmin(np.linalg.norm(heart - c, axis=1))]
        if np.cross(points[faces[f][1]] - points[faces[f][0]], points[faces[f][2]] - points[faces[f][0]]) @ (c - near) < 0: faces[f] = faces[f][::-1]
    if isinstance(bones, str): skin = bones
    else:
        first, last = spine[0], spine[-1]

        def skin(q):
            d = np.stack([np.linalg.norm(q - p, axis=1) for p in spine], axis=1)
            t = np.clip((d.argmin(axis=1) / (n - 1) - 0.34) / 0.66, 0, 1) * (len(bones) - 1)
            table = {name: np.clip(1 - np.abs(t - k), 0, 1) for k, name in enumerate(bones)}
            total = sum(table.values())
            return {name: w / np.maximum(total, 1e-9) for name, w in table.items()}
    return pinta(pile, points, faces, colors, skin, 35)


def bacinete(pile, glow, tone=aco, trim=latao, snout=0.115, mail=(malha, sombra)):
    ys = [0.0, 0.07, 0.15, 0.23, 0.3, 0.355, 0.4, 0.435]
    spot = superficie(ys, [0.146, 0.152, 0.157, 0.156, 0.142, 0.112, 0.07, 0.012], [0.13, 0.15, 0.162, 0.164, 0.15, 0.115, 0.07, 0.012], [0.158, 0.166, 0.172, 0.172, 0.162, 0.138, 0.095, 0.02], 2.0, None, 20, [0, 0, 0, 0, -0.004, -0.014, -0.03, -0.048])
    front = lambda i, j: not (i < 3 and max(abs(volta[j]), abs(volta[(j + 1) % len(volta)])) <= 66 and volta[j] < volta[(j + 1) % len(volta)])
    concha(pile, spot, ys, volta, tone, trim, True, front, 0.012)
    aven = superficie([-0.155, -0.1, -0.04, 0.02, 0.05], [0.245, 0.215, 0.165, 0.156, 0.158], [0.2, 0.19, 0.16, 0.16, 0.165], [0.2, 0.185, 0.165, 0.17, 0.174])
    rows = [-0.155, -0.128, -0.1, -0.07, -0.04, -0.01, 0.02, 0.045]
    casca(pile, [[aven(a, y - (0.02 * (j % 2) if i < len(rows) - 2 else 0)) for j, a in enumerate(volta)] for i, y in enumerate(rows)], 0.012, lambda u, v: trim if u > 1 - 1 / (len(rows) - 1) else malha_tint(len(rows) - 1, len(volta), *mail)(u, v), 'cabeca', True, None, 60, fundo, malha)
    angles = [-86, -70, -54, -40, -26, -12, 0, 12, 26, 40, 54, 70, 86]
    vys = [-0.02, 0.03, 0.075, 0.105, 0.14, 0.175, 0.192, 0.212, 0.23, 0.262]

    def rosto_(a, y, grow=0.0):
        c = max(0, math.cos(math.radians(a)))
        nose = snout * math.exp(-((y - 0.098) / 0.07) ** 2) * c ** 2.4
        lip = 0.012 * (math.exp(-((y - 0.186) / 0.011) ** 2) + math.exp(-((y - 0.219) / 0.011) ** 2)) * (1 if abs(a) < 58 else 0)
        p = corte(a, 0.166 + grow, 0.172 + grow, None, 2.0) * (1 + 0)
        return topo(vec(p[0], y, p[2] + nose + lip + 0.012 * c))

    cut = lambda i, j: not (i == 6 and 12 <= min(abs(angles[j]), abs(angles[j + 1])) and max(abs(angles[j]), abs(angles[j + 1])) <= 54)
    grid = [[rosto_(a, y) for a in angles] for y in vys]
    casca(pile, grid, 0.011, lambda u, v: tone, 'viseira', False, cut, 34, fundo, trim, (0, 0, 1))
    fio(pile, [grid[-1][j] for j in range(len(angles))], 0.008, trim, 'viseira', 4)
    fio(pile, [grid[0][j] for j in range(len(angles))], 0.008, trim, 'viseira', 4)
    fio(pile, [rosto_(0, y, 0.001) for y in vys[:6]], 0.006, trim, 'viseira', 4)
    holes = [(a, y) for a, y in ((20, 0.125), (28, 0.1), (20, 0.075), (36, 0.125), (44, 0.1), (36, 0.075))]
    respiros(pile, rosto_, holes + [(-a, y) for a, y in holes], breu, 0.0068, 'viseira')
    for s in (-1, 1):
        c = topo((s * 0.17, 0.2, 0.0))
        pile.slab([(math.cos(a) * 0.027, math.sin(a) * 0.027) for a in np.linspace(0, math.tau, 9)[:-1]], 0.014, trim, 'viseira', euler(0, s * 90), c, 0.25)
    glow_grid = [[rosto_(a, y, -0.03) for a in np.linspace(-60, 60, 9)] for y in (0.186, 0.219)]
    casca(glow, glow_grid, 0.004, luz, 'chama', False, None, 60, luz, luz, (0, 0, 1))
    rosto(glow, (0, 0.15, -0.01), 0.8, 0)
    return spot


def salada(pile, glow, tone=aco, trim=aco, tail=0.13, bevor=True, stripe=None):
    front = [0.172, 0.193, 0.213, 0.252, 0.3, 0.345, 0.38, 0.398]
    behind = [0.035, 0.085, 0.14, 0.2, 0.27, 0.33, 0.375, 0.398]
    dome = superficie([0.0, 0.14, 0.2, 0.25, 0.3, 0.345, 0.38, 0.398], [0.166, 0.166, 0.166, 0.162, 0.148, 0.118, 0.07, 0.012], [0.196, 0.196, 0.194, 0.186, 0.166, 0.13, 0.078, 0.012], [0.182, 0.182, 0.182, 0.178, 0.164, 0.134, 0.08, 0.012], 2.0, [0.014] * 5 + [0.01, 0.006, 0], 26)

    def spot(a, k, grow=0.0):
        t = smooth((abs(a) - 58) / 66)
        y = front[k] + (behind[k] - front[k]) * t
        p = dome(a, y, grow)
        flare = tail * smooth((abs(a) - 78) / 90) * max(0.0, (0.2 - y) / 0.17) ** 1.25
        return p + unit((p - topo((0, y, 0))) * vec(0.35, 0, 1)) * flare

    ring = volta
    mask = lambda i, j: not (i == 1 and ring[j] < ring[(j + 1) % len(ring)] and max(abs(ring[j]), abs(ring[(j + 1) % len(ring)])) <= 52)
    grid = [[spot(a, k) for a in ring] for k in range(8)]
    casca(pile, grid, 0.012, (lambda u, v: stripe if stripe and 0.44 < v < 0.56 else tone), 'cabeca', True, mask, 34, fundo, trim)
    fio(pile, [grid[0][j] for j in range(len(ring))], 0.008, trim, 'cabeca', 4, True)
    crest = [spot(0, k, 0.002) for k in range(3, 8)] + [spot(180, k, 0.002) for k in (6, 5, 4, 3)]
    fio(pile, crest, 0.009, trim, 'cabeca', 4)
    slit = [[dome(a, y, -0.024) for a in np.linspace(-56, 56, 9)] for y in (0.186, 0.22)]
    casca(glow, slit, 0.004, luz, 'chama', False, None, 60, luz, luz, (0, 0, 1))
    rosto(glow, (0, 0.13, 0.0), 0.8, 0)
    for a in (-100, -72, 72, 100): rebite(pile, spot(a, 3, 0.0), spot(a, 3, 1) - spot(a, 3), 0.008, brilhoso, 'cabeca', 4)
    if bevor:
        chin = superficie([-0.09, -0.03, 0.04, 0.1, 0.132], [0.142, 0.13, 0.15, 0.157, 0.156], [0.16, 0.15, 0.186, 0.194, 0.188], [0.14, 0.13, 0.15, 0.15, 0.15], 2.0, [0.02, 0.022, 0.024, 0.018, 0.012], 28)
        angles = np.linspace(-84, 84, 13)
        casca(pile, [[chin(a, y) for a in angles] for y in (-0.09, -0.03, 0.04, 0.1, 0.132)], 0.012, tone, 'cabeca', False, None, 36, fundo, trim, (0, 0, 1))
        fio(pile, [chin(a, 0.132) for a in angles], 0.008, trim, 'cabeca', 4)
    return spot


def nasal(pile, glow, tone=aco, bands=ourovelho, broken=False, coif=(malha, sombra), flame=1.0):
    ys = [0.165, 0.2, 0.25, 0.31, 0.37, 0.425, 0.455]
    spot = superficie(ys, [0.165, 0.165, 0.158, 0.137, 0.1, 0.05, 0.008], [0.182, 0.182, 0.172, 0.148, 0.106, 0.052, 0.008], [0.18, 0.18, 0.17, 0.148, 0.108, 0.054, 0.008], 2.0)
    gone = lambda i, j: not (broken and (i, j) in {(3, 4), (3, 5), (4, 4), (2, 4)})
    concha(pile, spot, ys, volta, tone, None, True, gone, 0.012, edge=tone)
    rows = [[spot(a, y, 0.006) for a in volta] for y in (0.163, 0.205)]
    casca(pile, rows, 0.012, bands, 'cabeca', True, None, 40, bands, bands)
    for a in (0, 90, 180, -90): faixa(pile, spot, [(a, y) for y in (0.205, 0.25, 0.31, 0.37, 0.42, 0.45)], [0.036, 0.034, 0.03, 0.026, 0.02, 0.012], bands, 0.003)
    for a in (-142, -52, -24, 24, 52, 142): rebite(pile, spot(a, 0.184, 0.009), spot(a, 0.184, 1) - spot(a, 0.184), 0.008, brilhoso, 'cabeca', 4)
    pile.slab([(-0.017, 0.07), (0.017, 0.07), (0.021, -0.045), (0.028, -0.072), (0, -0.09), (-0.028, -0.072), (-0.021, -0.045)], 0.014, bands, 'cabeca', euler(4), topo((0, 0.135, 0.193)), 0.2)
    pile.spike(topo((0, 0.45, 0)), topo((0, 0.5, 0)), 0.014, bands, 'cabeca', 6)
    coifa(pile, glow, coif)
    rosto(glow, (0, 0.085, 0.04), flame, 0.05)
    return spot


def chapeu(pile, glow, tone=aco, trim=aco, tilt=7, brim=0.305, coif=(malha, sombra), hood=None):
    frame, pivot = euler(tilt), topo((0, 0.18, 0))
    turn = lambda p: pivot + frame @ (p - pivot)
    ys = [0.142, 0.178, 0.192, 0.24, 0.295, 0.34, 0.368, 0.378]
    raw = superficie(ys, [brim, 0.22, 0.168, 0.163, 0.147, 0.112, 0.06, 0.01], [brim * 1.04, 0.24, 0.186, 0.178, 0.158, 0.12, 0.064, 0.01], [brim * 1.0, 0.236, 0.182, 0.175, 0.157, 0.12, 0.064, 0.01], 2.0)
    spot = lambda a, y, grow=0.0: turn(raw(a, y, grow))
    grid = [[spot(a, y) for a in volta] for y in ys]
    casca(pile, grid, 0.011, tone, 'cabeca', True, None, 34, fundo, trim)
    fio(pile, grid[0], 0.0085, trim, 'cabeca', 4, True)
    for a in (0, 90, 180, -90): faixa(pile, spot, [(a, y) for y in (0.195, 0.24, 0.295, 0.34, 0.366)], [0.03, 0.027, 0.024, 0.018, 0.01], trim, 0.002)
    for a in range(-160, 180, 40): rebite(pile, spot(a, 0.205, 0.004), spot(a, 0.205, 1) - spot(a, 0.205), 0.0075, brilhoso, 'cabeca', 4)
    if hood is None: coifa(pile, glow, coif, top=0.17)
    rosto(glow, (0, 0.085, 0.045), 1.0, 0.05)
    return spot


def morriao(pile, glow, tone=aco, trim=ouro, flame=1.25, comb=0.085):
    def spot(a, k, grow=0.0):
        s, c = abs(math.sin(math.radians(a))), math.cos(math.radians(a))
        if k == 0:
            y = 0.17 + 0.135 * abs(c) ** 2.6
            p = corte(a, 0.222, 0.335, 0.32, 1.72)
        elif k == 1:
            y = 0.166 + 0.058 * abs(c) ** 2.4
            p = corte(a, 0.186, 0.236, 0.23, 1.9)
        else:
            y = (0.182, 0.235, 0.29, 0.34, 0.378, 0.394)[k - 2]
            w = (0.158, 0.158, 0.146, 0.114, 0.062, 0.01)[k - 2]
            p = corte(a, w + grow, w * 1.16 + grow, w * 1.14 + grow, 2.0)
        return topo(p + vec(0, y, 0))
    grid = [[spot(a, k) for a in volta] for k in range(8)]
    casca(pile, grid, 0.011, tone, 'cabeca', True, None, 36, fundo, trim)
    fio(pile, grid[0], 0.009, trim, 'cabeca', 4, True)
    spine = [spot(0, k) for k in (3, 4, 5, 6)] + [topo((0, 0.396, 0))] + [spot(180, k) for k in (6, 5, 4, 3)]
    rows = [[], []]
    for i, p in enumerate(spine):
        t = i / (len(spine) - 1)
        d = unit(p - topo((0, 0.2, 0)))
        rows[0].append(p - d * 0.01)
        rows[1].append(p + d * comb * math.sin(math.pi * (t * 0.94 + 0.03)) ** 0.7)
    casca(pile, rows, 0.014, tone, 'cabeca', False, None, 50, tone, trim, (1, 0, 0))
    fio(pile, rows[1], 0.0085, trim, 'cabeca', 4)
    for a in range(-160, 180, 40): rebite(pile, spot(a, 3, 0.0) - vec(0, 0.028, 0), spot(a, 3, 1) - spot(a, 3), 0.011, trim, 'cabeca', 5)
    rosto(glow, (0, 0.078, 0.025), flame, 0.05, tall=0.86)
    return spot


def armete(pile, glow, tone=aco, trim=ouro, tones=(pano, panoescuro), crest=True, wings=False):
    ys = [-0.075, -0.02, 0.05, 0.11, 0.165, 0.187, 0.214, 0.262, 0.315, 0.36, 0.392, 0.406]
    spot = superficie(ys, [0.138, 0.13, 0.148, 0.158, 0.163, 0.164, 0.164, 0.161, 0.147, 0.115, 0.062, 0.01], [0.158, 0.158, 0.19, 0.206, 0.206, 0.198, 0.194, 0.186, 0.166, 0.128, 0.068, 0.01], [0.142, 0.138, 0.154, 0.168, 0.177, 0.179, 0.18, 0.177, 0.163, 0.13, 0.072, 0.01], 2.0, [0.012, 0.02, 0.036, 0.044, 0.034, 0.022, 0.014, 0.01, 0.008, 0.005, 0, 0], 26)
    cut = lambda i, j: not (i == 5 and volta[j] < volta[(j + 1) % len(volta)] and 10 <= min(abs(volta[j]), abs(volta[(j + 1) % len(volta)])) and max(abs(volta[j]), abs(volta[(j + 1) % len(volta)])) <= 52)
    grid = concha(pile, spot, ys, volta, tone, trim, True, cut, 0.012, low=lambda a: -0.02 * max(0, 1 - abs(a) / 80))
    fio(pile, grid[0], 0.0095, trim, 'cabeca', 4, True)
    faixa(pile, spot, [(a, 0.236) for a in (-168, -142, -116, -90, -66, -52, -38, -24, -10, 0, 10, 24, 38, 52, 66, 90, 116, 142, 168)], 0.022, trim, 0.003)
    faixa(pile, spot, [(a, 0.17 - 0.0011 * abs(a) + 0.0) for a in (-88, -66, -52, -38, -24, -10, 0, 10, 24, 38, 52, 66, 88)], 0.018, trim, 0.003)
    faixa(pile, spot, [(0, y) for y in (0.16, 0.11, 0.05, -0.02, -0.07)], [0.014, 0.018, 0.018, 0.016, 0.02], trim, 0.002)
    for s in (-1, 1):
        for k in range(4): faixa(pile, spot, [(s * (22 + 9 * k), 0.128 - 0.006 * k), (s * (20 + 9 * k), 0.04 + 0.006 * k)], 0.0085, breu, 0.0012, thick=0.002)
        c = spot(s * 90, 0.2, 0.004)
        pile.slab([(math.cos(a) * 0.032, math.sin(a) * 0.032) for a in np.linspace(0, math.tau, 9)[:-1]], 0.018, trim, 'cabeca', euler(0, s * 90), c, 0.3)
        if wings:
            for k in range(4):
                a0, long = 26 + 20 * k, 0.3 - 0.045 * k
                d = euler(0, 0, -s * (a0 - 8)) @ vec(0, 1, 0)
                back = vec(0, 0, -0.35 - 0.18 * k)
                way = unit(d + back * 0.8)
                side = unit(np.cross(way, vec(s, 0, 0.2)))
                b0 = c + vec(s * 0.01, 0.0 - 0.012 * k, -0.01 - 0.012 * k)
                leaf = [(0, -0.018), (0.1, -0.034), (0.62, -0.036), (0.9, -0.018), (1, 0.006), (0.84, 0.022), (0.4, 0.026), (0.05, 0.016)]
                normal = np.cross(way, side)
                pile.slab([(u * long, v * 1.15) for u, v in leaf], 0.012, trim if k % 2 == 0 else ourovelho, 'cabeca', np.stack([way, side, normal], axis=1), b0 + vec(s * 0.006 * k, 0, 0), 0.25)
    slit = [[spot(a, y, -0.026) for a in np.linspace(-56, 56, 9)] for y in (0.18, 0.221)]
    casca(glow, slit, 0.004, luz, 'chama', False, None, 60, luz, luz, (0, 0, 1))
    rosto(glow, (0, 0.13, 0.0), 0.8, 0)
    if crest:
        spine = [topo((math.sin(a) * 0.17, 0.225 + math.cos(a) * 0.178, -0.012)) for a in np.radians([-96, -72, -48, -24, 0, 24, 48, 72, 96])]
        rail = [p + unit(p - topo((0, 0.225, -0.012))) * 0.006 for p in spine]
        fio(pile, rail, 0.016, trim, 'cabeca', 5, False, 0.8)
        outer = [p + unit(p - topo((0, 0.225, -0.012))) * 0.012 for p in spine]
        leque(pile, outer, topo((0, 0.2, -0.012)), [0.07, 0.11, 0.135, 0.15, 0.155, 0.15, 0.135, 0.11, 0.07], tones)
    return spot


def leque(pile, spine, center, talls, tones, thick=0.03, tufts=4, bones=('pluma1', 'pluma2')):
    n = len(spine)
    ts = np.linspace(0, n - 1, (n - 1) * tufts + 1)
    points, faces, colors, m = [], [], [], 6
    for i, t in enumerate(ts):
        p, h = spl(t, range(n), spine), float(spl(t, range(n), talls)) * (1.0 if i % 2 else 0.84)
        d = unit(p - center)
        z = vec(0, 0, 1)
        points += [p - z * thick * 0.4, p + d * h * 0.5 - z * thick * 0.72, p + d * h - z * (thick * 0.1 + 0.02 * h / 0.15), p + d * h + z * thick * 0.1 - z * 0.02 * h / 0.15, p + d * h * 0.5 + z * thick * 0.6, p + z * thick * 0.4]
    points = np.array(points)
    for i in range(len(ts) - 1):
        for j in range(m):
            a, b, c, d = i * m + j, i * m + (j + 1) % m, (i + 1) * m + j, (i + 1) * m + (j + 1) % m
            faces += [(a, c, d), (a, d, b)]
            colors += [tones[(i // 2) % 2]] * 2
    for k in (0, len(ts) - 1):
        faces += [(k * m, k * m + j, k * m + j + 1) for j in range(1, m - 1)]
        colors += [tones[1]] * (m - 2)
    faces = np.array(faces)
    heart = points.reshape(-1, m, 3).mean(axis=1)
    for f in range(len(faces)):
        c = points[faces[f]].mean(axis=0)
        near = heart[min(len(heart) - 1, int(faces[f].min() // m))]
        if np.cross(points[faces[f][1]] - points[faces[f][0]], points[faces[f][2]] - points[faces[f][0]]) @ (c - near) < 0: faces[f] = faces[f][::-1]
    reach = np.array(center)

    def skin(q):
        r = np.linalg.norm(q - reach, axis=1)
        t = np.clip((r - 0.2) / 0.13, 0, 1)
        return {'cabeca': 1 - t, bones[0]: t} if bones else {'cabeca': np.ones(len(q))}

    return pinta(pile, points, faces, colors, skin, 35)


def oval(a0, y0, y1, power=2.0):
    middle, half = (y0 + y1) / 2, (y1 - y0) / 2

    def campo(p):
        q = p - topo((0, 0, 0))
        a = np.degrees(np.arctan2(q[:, 0], q[:, 2]))
        return np.where(np.abs(a) < 88, 1 - np.abs(a / a0) ** power - np.abs((q[:, 1] - middle) / half) ** power, -1.0)

    path = []
    for t in np.linspace(0, math.tau, 25)[:-1]:
        s, c = math.sin(t), math.cos(t)
        path.append((math.copysign(abs(s) ** (2 / power), s) * a0, middle + math.copysign(abs(c) ** (2 / power), c) * half))
    return campo, path


def capuz(pile, glow, tone, dark, trim=None, tail=True, flame=1.0, cap=None):
    ys = [-0.17, -0.12, -0.07, -0.025, 0.03, 0.09, 0.15, 0.21, 0.27, 0.33, 0.38, 0.41]
    ws = [0.262, 0.225, 0.17, 0.142, 0.152, 0.166, 0.174, 0.174, 0.164, 0.136, 0.088, 0.02]
    fs = [0.212, 0.19, 0.158, 0.15, 0.17, 0.186, 0.197, 0.206, 0.208, 0.186, 0.13, 0.03]
    bs = [0.222, 0.198, 0.168, 0.158, 0.172, 0.186, 0.196, 0.206, 0.214, 0.212, 0.18, 0.06]
    spot = superficie(ys, ws, fs, bs, 2.0, None, 20, [0, 0, 0, 0, 0, 0, 0, 0, 0, -0.008, -0.03, -0.075])
    grid = [[spot(a, y - (0.02 * (j % 2) if i == 0 else 0)) for j, a in enumerate(volta)] for i, y in enumerate(ys)]
    before = len(pile.faces)
    casca(pile, grid, 0.014, tone, 'cabeca', True, None, 60, fundo, trim or dark)
    campo, path = oval(49, -0.03, 0.315, 2.2)
    recorta(pile, before, campo)
    patina(pile, before, dark, (tone,), 0.5, 0.17, 3, lambda q: 0.5 * np.maximum(0, (0.02 - (q[:, 1] - base)) / 0.15))
    fio(pile, [spot(a, y, -0.004) for a, y in path], 0.012, trim or dark, 'cabeca', 5, True)
    if tail:
        path = [topo((0, 0.4, -0.09)), topo((0.015, 0.37, -0.2)), topo((0.03, 0.27, -0.27)), topo((0.035, 0.14, -0.285)), topo((0.03, 0.02, -0.28))]
        soft = lambda q: {'cabeca': np.clip(1 - (base + 0.4 - q[:, 1]) / 0.12, 0, 1), 'pluma1': np.clip(1 - np.abs((base + 0.24 - q[:, 1]) / 0.14), 0, 1) + 1e-3, 'pluma2': np.clip((base + 0.22 - q[:, 1]) / 0.12, 0, 1)}
        skin = lambda q: (lambda t: {k: v / sum(t.values()) for k, v in t.items()})(soft(np.asarray(q)))
        fio(pile, path, [0.075, 0.052, 0.036, 0.028, 0.012], tone, skin, 6)
        pile.sphere(path[-1], 0.022, trim or dark, 'pluma2', None, 4, 6)
    if cap:
        dome = superficie([0.24, 0.3, 0.36, 0.4, 0.425], [0.176, 0.158, 0.118, 0.07, 0.01], [0.214, 0.196, 0.15, 0.09, 0.01], [0.222, 0.214, 0.178, 0.11, 0.01], 2.0, None, 20, [0, -0.004, -0.02, -0.034, -0.045])
        concha(pile, dome, [0.24, 0.3, 0.36, 0.4, 0.425], volta, cap, trim, True, None, 0.012, edge=trim or cap)
        fio(pile, [dome(a, 0.24) for a in volta], 0.0095, trim or cap, 'cabeca', 4, True)
    rosto(glow, (0, 0.13, 0.055), flame, 0.052)
    return spot
