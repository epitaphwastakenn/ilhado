from OCOS_elmos import *

de_lado = euler(0, -90)


def cabo(pile, z0, z1, r, tone, bone='arma', wrap=None, turns=9, sides=8, flat=1.15):
    pile.tube([(0, 0, z0), (0, 0, (z0 + z1) / 2), (0, 0, z1)], [(r * 0.94, r * flat * 0.94), (r * 1.06, r * flat * 1.06), (r * 0.94, r * flat * 0.94)], tone, bone, sides, 60)
    if wrap:
        path = [(math.cos(a) * r * 1.03, math.sin(a) * r * flat * 1.03, z0 + 0.008 + (z1 - z0 - 0.016) * a / (math.tau * turns)) for a in np.linspace(0, math.tau * turns, turns * 6 + 1)]
        fio(pile, path, r * 0.2, wrap, bone, 3)
    return pile


def contorno(pile, points, thick, tone, bone, normal=(1, 0, 0), bevel=0.2, center=(0, 0, 0), dome=0.0):
    n = unit(vec(*normal))
    frame = np.stack([vec(0, 1, 0), vec(0, 0, 1), n], axis=1) if abs(n[0]) > 0.7 else np.eye(3)
    return pile.slab(points, thick, tone, bone, frame, center, bevel, 30, False, None, dome)


def fio_de_luz(glow, path, wide, bone='arma', tone=luz, thick=0.0045, sides_=(-1, 1)):
    for s in sides_:
        spots = [vec(*p) + vec(0, s * w, 0) for p, w in zip(path, wide)]
        fio(glow, spots, thick, tone, bone, 4, False, 1.0, (1, 0, 0))
    return glow


def gume(z, wide, notches, seed):
    random = sorte.Random(seed)
    return [w * (1 - (random.uniform(0.1, 0.2) if k in notches else 0)) for k, w in enumerate(wide)]


def espada(pile, edge, blade=0.8, wide=0.032, guard=0.115, tone='SteelGrayLight', trim=ouro, grip=courovelho, pommel='disco', seed=1, tip=0.13, sulco=sombra, curve_=0.0, notches=(3, 6), long_=0.0, quillon=0.0):
    zs = list(np.linspace(0.082, 0.082 + blade - tip, 9)) + [0.082 + blade - tip * 0.45, 0.082 + blade]
    ws = gume(zs, [wide * (1 - 0.3 * i / 8) for i in range(9)] + [wide * 0.4, 0.002], notches, seed)
    hs = [0.0075 * (1 - 0.35 * i / 8) for i in range(9)] + [0.004, 0.001]
    path = [vec(0, curve_ * ((z - 0.08) / blade) ** 2, z) for z in zs]
    lamina(pile, path, ws, hs, tone, brilhoso, 'arma', (1, 0, 0), sulco)
    fio_de_luz(edge, path[:-1] + [path[-1]], [w + 0.001 for w in ws])
    for s in (-1, 1):
        arm = [vec(0, 0, 0.066), vec(0, s * guard * 0.5, 0.068), vec(0, s * guard * 0.86, 0.072 + quillon * 0.5), vec(0, s * guard, 0.08 + quillon)]
        fio(pile, arm, [0.0155, 0.0125, 0.0115, 0.0165], trim, 'arma', 6, False, 1.0, (1, 0, 0))
    pile.block((0, 0, 0.068), (0.04, 0.05, 0.034), trim, 'arma', 0.008)
    cabo(pile, -0.062 - long_, 0.056, 0.0155, grip, 'arma', courovelho if grip != courovelho else 'CharLeatherDark', 8)
    end = -0.09 - long_
    if pommel == 'disco':
        pile.slab([(math.cos(a) * 0.034, math.sin(a) * 0.034) for a in np.linspace(0, math.tau, 11)[:-1]], 0.03, trim, 'arma', euler(0, 90), (0, 0, end), 0.35)
        pile.slab([(math.cos(a) * 0.014, math.sin(a) * 0.014) for a in np.linspace(0, math.tau, 7)[:-1]], 0.037, pano, 'arma', euler(0, 90), (0, 0, end), 0.3)
    elif pommel == 'gota': pile.tube([(0, 0, end + 0.03), (0, 0, end + 0.012), (0, 0, end - 0.012), (0, 0, end - 0.034)], [0.013, 0.027, 0.029, 0.009], trim, 'arma', 8, 40)
    else: pile.sphere((0, 0, end), (0.027, 0.027, 0.027), trim, 'arma', None, 5, 8, smooth=30)
    return pile


def gladio(pile, edge, seed=2): return espada(pile, edge, 0.66, 0.036, 0.062, 'SteelGrayLight', latao, 'OldBone', 'bola', seed, 0.19, sombra, 0, (2, 5))


def alabarda(pile, edge, trim=ouro, wood='GhostWoodDark', tone=aco, tassel=(pano, panoescuro), kind='alabarda', seed=3):
    fio(pile, [(0, 0, -0.74), (0, 0, 0.2), (0, 0, 1.2), (0, 0, 1.62)], [0.0165, 0.018, 0.0175, 0.0165], wood, 'arma', 7, False, 1.12, (1, 0, 0))
    pile.tube([(0, 0, -0.78), (0, 0, -0.75), (0, 0, -0.66)], [0.006, 0.021, 0.021], sombra, 'arma', 7, 40)
    for z0, z1 in ((-0.07, 0.075), (0.56, 0.74)): cabo(pile, z0, z1, 0.0205, courovelho, 'arma', couro, 7)
    for s in (-1, 1): pile.block((s * 0.016, 0, 1.36), (0.007, 0.024, 0.36), sombra, 'arma', 0.002)
    for z in (1.22, 1.33, 1.45): pile.tube([(0, 0, z - 0.012), (0, 0, z + 0.012)], [0.024, 0.024], trim, 'arma', 8, 40)
    if kind == 'alabarda':
        pile.block((0, 0, 1.6), (0.04, 0.052, 0.17), sombra, 'arma', 0.01)
        axe = [(-0.024, 1.53), (-0.07, 1.545), (-0.13, 1.49), (-0.155, 1.455), (-0.205, 1.5), (-0.226, 1.58), (-0.222, 1.655), (-0.19, 1.735), (-0.14, 1.7), (-0.075, 1.655), (-0.024, 1.67)]
        contorno(pile, axe, 0.016, tone, 'arma', (1, 0, 0), 0.14)
        rim = [(-0.158, 1.452), (-0.208, 1.5), (-0.23, 1.58), (-0.226, 1.657), (-0.192, 1.74)]
        inner = [(-0.17, 1.5), (-0.196, 1.585), (-0.19, 1.65), (-0.17, 1.69)]
        contorno(pile, rim + inner[::-1], 0.012, brilhoso, 'arma', (1, 0, 0), 0.02)
        for s in (-1, 1): contorno(pile, [(-0.05, 1.575), (-0.105, 1.545), (-0.15, 1.6), (-0.105, 1.648), (-0.05, 1.625)], 0.003, sombra, 'arma', (1, 0, 0), 0.1, (s * 0.009, 0, 0))
        fio(edge, [(0, y - 0.002, z) for y, z in rim], 0.005, luz, 'arma', 4, False, 1.0, (1, 0, 0))
        hook = [vec(0, 0.02, 1.62), vec(0, 0.075, 1.628), vec(0, 0.128, 1.61), vec(0, 0.165, 1.565), vec(0, 0.176, 1.51)]
        fio(pile, hook, [0.028, 0.024, 0.018, 0.012, 0.002], tone, 'arma', 4, False, 0.45, (1, 0, 0))
        zs, ws, hs = [1.67, 1.7, 1.76, 1.88, 2.0, 2.08], [0.016, 0.022, 0.028, 0.021, 0.012, 0.001], [0.013, 0.012, 0.01, 0.008, 0.005, 0.001]
        lamina(pile, [vec(0, 0, z) for z in zs], ws, hs, tone, brilhoso, 'arma', (1, 0, 0))
        fio_de_luz(edge, [vec(0, 0, z) for z in zs[2:]], [w + 0.001 for w in ws[2:]])
    elif kind == 'glaive':
        zs = [1.5, 1.56, 1.66, 1.8, 1.92, 2.02, 2.1]
        low, high = [-0.03, -0.055, -0.078, -0.085, -0.074, -0.036, 0.05], [0.026, 0.03, 0.03, 0.036, 0.046, 0.06, 0.066]
        outline = [(l, z) for l, z in zip(low, zs)] + [(h, z) for h, z in zip(high[::-1], zs[::-1])]
        contorno(pile, outline, 0.017, tone, 'arma', (1, 0, 0), 0.12)
        cut = [(l - 0.004, z) for l, z in zip(low[1:], zs[1:])]
        contorno(pile, cut + [(l + 0.022, z) for l, z in zip(low[1:-1], zs[1:-1])][::-1], 0.012, brilhoso, 'arma', (1, 0, 0), 0.02)
        fio(edge, [(0, y - 0.003, z) for y, z in cut], 0.005, luz, 'arma', 4, False, 1.0, (1, 0, 0))
        pile.spike((0, 0.03, 1.72), (0, 0.115, 1.79), 0.022, tone, 'arma', 4, (0, 0, -0.012), 40, False, 3, 0.4, 0.06, (1, 0, 0))
        pile.block((0, 0, 1.53), (0.036, 0.058, 0.09), trim, 'arma', 0.01)
        pile.slab([(math.cos(a) * 0.02, math.sin(a) * 0.02) for a in np.linspace(0, math.tau, 7)[:-1]], 0.03, 'LumeTeal', 'arma', euler(0, 90), (0, 0.0, 1.64), 0.3)
    else:
        zs, ws = [1.52, 1.6, 1.68, 1.78, 1.9, 2.02, 2.12], [0.03, 0.062, 0.052, 0.045, 0.034, 0.018, 0.001]
        lamina(pile, [vec(0, 0, z) for z in zs], ws, [0.014, 0.012, 0.011, 0.01, 0.008, 0.005, 0.001], tone, brilhoso, 'arma', (1, 0, 0), sombra)
        for s in (-1, 1): fio(pile, [vec(0, s * 0.03, 1.56), vec(0, s * 0.1, 1.585), vec(0, s * 0.145, 1.64), vec(0, s * 0.135, 1.7)], [0.022, 0.018, 0.012, 0.002], tone, 'arma', 4, False, 0.45, (1, 0, 0))
        fio_de_luz(edge, [vec(0, 0, z) for z in zs[1:]], [w + 0.001 for w in ws[1:]])
    if tassel:
        for k in range(8):
            a = math.tau * k / 8
            out = vec(math.cos(a), math.sin(a), 0)
            pile.tube([out * 0.018 + (0, 0, 1.465), out * 0.036 + (0, 0, 1.42), out * 0.034 + (0, 0, 1.345 - 0.02 * (k % 2))], [0.008, 0.014, 0.003], tassel[k % 2], 'arma', 4, 60)
    return pile


def tremor(rows, cols, seed, amount=0.42, wrap=False):
    random = sorte.Random(seed)
    n, m, table = len(rows), len(cols), {}
    for i in range(n):
        for j in range(m):
            inner_ = 0 < i < n - 1 and (wrap or 0 < j < m - 1)
            du = (rows[min(n - 1, i + 1)] - rows[max(0, i - 1)]) / 2 * random.uniform(-amount, amount) if inner_ else 0
            dv = (cols[min(m - 1, j + 1)] - cols[j]) * random.uniform(-amount, amount) if inner_ else 0
            table[i, j] = (du, dv)
    return table


def gasto(pile, before, tone, de, seed=1, amount=0.72, size=0.16, edge=None):
    n = ruido(size, seed)
    return mancha(pile, before, lambda p: n(p) - amount + (edge(p) if edge else 0), tone, de)


def escudo_base(pile, spot, rows, cols, tint, rim, thick, mask=None, bone='escudo', back='PlankDark', outline=None, rim_r=0.0125, smooth_=50, tremor_=None):
    grid = [[spot(u + (tremor_[i, j][0] if tremor_ else 0), v + (tremor_[i, j][1] if tremor_ else 0)) for j, v in enumerate(cols)] for i, u in enumerate(rows)]
    casca(pile, grid, thick, tint, bone, False, mask, smooth_, back, 'PlankDark', (0, 0, 1))
    if outline: fio(pile, outline, rim_r, rim, bone, 5, True)
    return grid


def correias(pile, bone='escudo', y=0.0, tone=couro):
    for x, tilt in ((-0.13, 0), (0.05, 0)):
        path = [vec(x, y - 0.05, -0.018), vec(x, y - 0.045, -0.07), vec(x, y, -0.09), vec(x, y + 0.045, -0.07), vec(x, y + 0.05, -0.018)]
        strap(pile, path, 0.036, tone, bone, 0.009, lambda p: vec(0, p[1] - y, p[2] + 0.02))
    return pile


def triangular(whole, broken, field=(pano, panoescuro), rim=brilhoso, mark=ouro, seed=1, wide=0.285, top=0.36, low=-0.46):
    half = lambda v: wide * (1 - max(0.0, (v - 0.3) / 0.7) ** 1.9) ** 0.72
    spot = lambda v, s, lift=0.0: vec(s * half(v), top + (low - top) * v + 0.02 * s * s * (1 - v), 0.03 + lift - 0.62 * (s * half(v)) ** 2 - 0.05 * v * v)
    rows, cols = [0, 0.1, 0.22, 0.34, 0.46, 0.58, 0.7, 0.81, 0.91, 0.985], np.linspace(-1, 1, 9)
    borda = lambda p: 1.5 * np.maximum(0, np.abs(p[:, 0]) / 0.27 - 0.72) + 1.1 * np.maximum(0, -p[:, 1] / 0.44 - 0.7)
    face = lambda x, y: spot(0.36 - y * 0.24, x * 0.42 * 0.285 / half(max(0, 0.36 - y * 0.24)))
    outline = [spot(v, -1) for v in rows] + [spot(v, 1) for v in rows[::-1]] + [spot(0, s) for s in np.linspace(1, -1, 7)[1:-1]]

    def tint(u, v):
        return field[0] if (u < 0.4) == (v < 0.5) else field[1]

    escudo_base(whole, spot, rows, cols, tint, rim, 0.022, None, 'escudo', 'PlankDark', outline)
    gasto(whole, 0, 'PlankLight', field, seed + 2, 1.05, 0.17, borda)
    riscos(whole, 0, [(spot(0.3, -0.7), spot(0.52, -0.2)), (spot(0.36, -0.75), spot(0.58, -0.3)), (spot(0.62, 0.7), spot(0.5, 0.15)), (spot(0.12, 0.3), spot(0.2, 0.85))], 'PlankLight', field)
    emblema(whole, face, mark, field[1], 'escudo', 0.005, True)
    for v, s in ((0.05, -0.86), (0.05, 0.86), (0.05, 0), (0.42, -0.9), (0.42, 0.9), (0.72, -0.86), (0.72, 0.86), (0.93, 0)): rebite(whole, spot(v, s, 0.002), (s * 0.3, 0, 1), 0.012, mark, 'escudo')
    correias(whole)
    gone = {(0, 6), (0, 7), (1, 6), (1, 7), (2, 7), (0, 5), (7, 0), (7, 1), (8, 0), (8, 1), (8, 2), (6, 0), (3, 7), (8, 3), (7, 2)}
    left = [spot(v, -1) for v in rows[:7]] + [spot(0, s) for s in np.linspace(0.2, -1, 5)][::-1]
    escudo_base(broken, spot, rows, cols, tint, rim, 0.022, lambda i, j: (i, j) not in gone, 'escudo', 'PlankDark', tremor_=tremor(rows, cols, seed))
    gasto(broken, 0, 'PlankLight', field, seed + 3, 0.7, 0.15, borda)
    fio(broken, [spot(v, -1) for v in rows[6::-1]] + [spot(0, s) for s in np.linspace(-1, 0.25, 6)[1:]], 0.0125, rim, 'escudo', 5)
    fio(broken, [spot(v, 1) for v in rows[4:]], 0.0125, rim, 'escudo', 5)
    emblema(broken, face, mark, field[1], 'escudo', 0.005, False)
    for a, b in (((0.1, 0.25), (0.42, 0.62)), ((0.72, -0.5), (0.52, -0.1)), ((0.42, 0.62), (0.6, 0.35))): fio(broken, [spot(a[0], a[1], 0.004), spot((a[0] + b[0]) / 2 + 0.02, (a[1] + b[1]) / 2, 0.004), spot(b[0], b[1], 0.004)], [0.007, 0.005, 0.001], breu, 'escudo', 3)
    correias(broken)
    return spot


def torre(whole, broken, field=(pano, panoescuro), rim=latao, mark=ouro, seed=2, wide=0.315, tall=0.52):
    spot = lambda v, s, lift=0.0: vec(math.sin(s * 0.92) * wide / math.sin(0.92), tall - 2 * tall * v, 0.07 + lift - (1 - math.cos(s * 0.92)) * wide * 0.92)
    rows, cols = np.linspace(0, 1, 9), np.linspace(-1, 1, 11)
    borda = lambda p: 1.6 * np.maximum(0, np.abs(p[:, 1]) / tall - 0.76) + 1.2 * np.maximum(0, np.abs(p[:, 0]) / wide - 0.8)
    tint = lambda u, v: field[1] if u < 0.125 or u > 0.875 or v < 0.1 or v > 0.9 else field[0]
    outline = [spot(v, -1) for v in rows] + [spot(1, s) for s in cols[1:]] + [spot(v, 1) for v in rows[::-1][1:]] + [spot(0, s) for s in cols[::-1][1:-1]]
    face = lambda x, y: spot(0.5 - y * 0.5, x)

    def marks(pile, full):
        for sx in (-1, 1):
            for sy in (-1, 1):
                if not full and (sx, sy) in ((1, 1), (-1, -1)): continue
                decalque(pile, face, [(sx * 0.2, sy * 0.24), (sx * 0.34, sy * 0.34), (sx * 0.78, sy * 0.66), (sx * 0.66, sy * 0.4), (sx * 0.8, sy * 0.34), (sx * 0.6, sy * 0.2), (sx * 0.68, sy * 0.1), (sx * 0.3, sy * 0.1)], mark, 'escudo', 0.005)
            decalque(pile, face, [(sx * 0.05, 0.3), (0, 0.78), (-sx * 0.05, 0.3)] if sx > 0 else [(0.05, -0.3), (0, -0.78), (-0.05, -0.3)], mark, 'escudo', 0.005)
        c = spot(0.5, 0)
        pile.sphere(c - vec(0, 0, 0.02), (0.088, 0.088, 0.085), rim, 'escudo', euler(90), 5, 12, False, 0.0, 0.5, 0.0, 40)
        fio(pile, [c + vec(math.cos(a) * 0.1, math.sin(a) * 0.1, 0.006 - 0.4 * (math.cos(a) * 0.1) ** 2 * 4) for a in np.linspace(0, math.tau, 13)[:-1]], 0.013, rim, 'escudo', 4, True)

    escudo_base(whole, spot, rows, cols, tint, rim, 0.022, None, 'escudo', 'PlankDark', outline, 0.0135)
    gasto(whole, 0, 'PlankLight', field, seed + 2, 1.0, 0.2, borda)
    riscos(whole, 0, [(spot(0.2, -0.7), spot(0.36, -0.25)), (spot(0.62, 0.2), spot(0.8, 0.75)), (spot(0.7, 0.15), spot(0.86, 0.6)), (spot(0.45, -0.85), spot(0.62, -0.5))], 'PlankLight', field)
    marks(whole, True)
    correias(whole)
    gone = {(0, 7), (0, 8), (0, 9), (1, 8), (1, 9), (2, 9), (0, 6), (7, 0), (7, 1), (7, 2), (6, 0), (6, 1), (5, 0), (7, 3), (1, 7), (3, 9)}
    escudo_base(broken, spot, rows, cols, tint, rim, 0.022, lambda i, j: (i, j) not in gone, 'escudo', 'PlankDark', tremor_=tremor(rows, cols, seed))
    gasto(broken, 0, 'PlankLight', field, seed + 3, 0.66, 0.17, borda)
    fio(broken, [spot(v, -1) for v in rows[4::-1]] + [spot(0, s) for s in cols[1:7]], 0.0135, rim, 'escudo', 5)
    fio(broken, [spot(v, 1) for v in rows[4:]] + [spot(1, s) for s in cols[::-1][1:7]], 0.0135, rim, 'escudo', 5)
    marks(broken, False)
    correias(broken)
    return spot


def redondo(whole, broken, field=('GhostWood', 'PlankDark', pano), rim=sombra, mark=latao, seed=3, r=0.39):
    def spot(k, a, lift=0.0): return vec(math.cos(a) * r * k, math.sin(a) * r * k, 0.05 + lift - 0.09 * k * k)
    rings, turn = [0.0, 0.2, 0.42, 0.62, 0.82, 1.0], np.linspace(0, math.tau, 17)[:-1]
    grid = [[spot(k, a) for a in turn] for k in rings]

    def tint(u, v):
        return field[2] if int(v * 8) % 2 else field[0]

    boss = lambda pile: (pile.sphere((0, 0, 0.035), (0.092, 0.092, 0.09), aco, 'escudo', euler(90), 5, 12, False, 0.0, 0.5, 0.0, 40), fio(pile, [vec(math.cos(a) * 0.105, math.sin(a) * 0.105, 0.05) for a in np.linspace(0, math.tau, 13)[:-1]], 0.013, mark, 'escudo', 4, True), pile.spike((0, 0, 0.115), (0, 0, 0.165), 0.022, mark, 'escudo', 6))
    borda = lambda p: 1.7 * np.maximum(0, np.hypot(p[:, 0], p[:, 1]) / r - 0.72)
    casca(whole, grid, 0.02, tint, 'escudo', True, None, 50, 'PlankDark', 'PlankDark', (0, 0, 1))
    gasto(whole, 0, 'PlankLight', field[2:], seed + 2, 0.9, 0.17, borda)
    fio(whole, grid[-1], 0.0145, rim, 'escudo', 5, True)
    for a in turn[::2]: rebite(whole, spot(0.9, a, 0.002), (0, 0, 1), 0.012, mark, 'escudo')
    boss(whole)
    correias(whole)
    gone = {(4, 1), (4, 2), (4, 3), (3, 2), (4, 9), (4, 10), (3, 10), (3, 9), (4, 11), (2, 10), (4, 0)}
    shake = sorte.Random(seed)
    loose = [[spot(min(1, k + (shake.uniform(-0.07, 0.07) if 0 < i < 5 else 0)), a + (shake.uniform(-0.15, 0.15) if 0 < i < 5 else 0)) for a in turn] for i, k in enumerate(rings)]
    casca(broken, loose, 0.02, tint, 'escudo', True, lambda i, j: (i, j) not in gone, 50, 'PlankDark', 'PlankDark', (0, 0, 1))
    gasto(broken, 0, 'PlankLight', field[2:], seed + 3, 0.6, 0.15, borda)
    fio(broken, [grid[-1][j] for j in range(4, 10)], 0.0145, rim, 'escudo', 5)
    fio(broken, [grid[-1][j] for j in (12, 13, 14, 15, 0)], 0.0145, rim, 'escudo', 5)
    boss(broken)
    correias(broken)
    return spot


def gota(whole, broken, field=(aco, sombra), rim=ouro, mark=ouro, seed=4, wide=0.27, top=0.34, low=-0.6):
    def half(v): return wide * (min(1.0, math.sqrt(max(0.0, 1 - (1 - min(1, v / 0.24)) ** 2)) * 0.98 + 0.02) if v < 0.24 else (1 - ((v - 0.24) / 0.76) ** 1.7) ** 0.85)
    spot = lambda v, s, lift=0.0: vec(s * half(v), top + (low - top) * v, 0.035 + lift - 0.75 * (s * half(v)) ** 2 + 0.018 * max(0, 1 - abs(s) * 4) - 0.05 * v * v)
    rows, cols = [0.0, 0.05, 0.13, 0.24, 0.36, 0.48, 0.6, 0.72, 0.83, 0.92, 0.985], np.linspace(-1, 1, 9)
    tint = lambda u, v: field[0] if (int(v * 8) in (0, 2, 5, 7)) else field[1]
    outline = [spot(v, -1) for v in rows] + [spot(v, 1) for v in rows[::-1][:-1]]
    face = lambda x, y: spot(0.33 - y * 0.17, x * 0.42)
    escudo_base(whole, spot, rows, cols, tint, rim, 0.018, None, 'escudo', sombra, outline, 0.0125, 30)
    riscos(whole, 0, [(spot(0.2, -0.7), spot(0.42, -0.2)), (spot(0.26, -0.75), spot(0.5, -0.25)), (spot(0.7, 0.6), spot(0.55, 0.1)), (spot(0.12, 0.3), spot(0.22, 0.85))], brilhoso, field)
    emblema(whole, face, mark, breu, 'escudo', 0.006, True)
    correias(whole)
    gone = {(0, 5), (0, 6), (0, 7), (1, 6), (1, 7), (2, 7), (9, 0), (9, 1), (8, 0), (8, 1), (9, 2), (7, 0), (9, 3)}
    escudo_base(broken, spot, rows, cols, tint, rim, 0.018, lambda i, j: (i, j) not in gone, 'escudo', sombra, None, 0.0125, 30, tremor(rows, cols, seed))
    riscos(broken, 0, [(spot(0.2, -0.7), spot(0.42, -0.2)), (spot(0.7, 0.6), spot(0.55, 0.1)), (spot(0.3, 0.3), spot(0.45, 0.8)), (spot(0.6, -0.6), spot(0.72, 0.2))], brilhoso, field)
    fio(broken, [spot(v, -1) for v in rows[7:0:-1]] + [spot(0, s) for s in (-0.6, 0)], 0.0125, rim, 'escudo', 5)
    fio(broken, [spot(v, 1) for v in rows[3:]], 0.0125, rim, 'escudo', 5)
    emblema(broken, face, mark, breu, 'escudo', 0.006, False)
    for a, b in (((0.2, 0.7), (0.42, 0.1)), ((0.8, -0.5), (0.6, 0.1))): fio(broken, [spot(a[0], a[1], 0.004), spot((a[0] + b[0]) / 2 + 0.03, (a[1] + b[1]) / 2, 0.004), spot(b[0], b[1], 0.004)], [0.007, 0.005, 0.001], breu, 'escudo', 3)
    correias(broken)
    return spot


def arco(pile, glow, tone='GhostWoodDark', trim=ouro, tall=0.86, horn='OldBone', recurve=0.07):
    for s, bone in ((1, 'arcoC'), (-1, 'arcoB')):
        path, r = [], []
        for t in np.linspace(0, 1, 8):
            z = s * (0.05 + (tall - 0.05) * t)
            y = 0.13 * t ** 1.6 - recurve * max(0, t - 0.74) / 0.26 * 0.9
            path.append(vec(0, y, z))
            r.append(0.0185 * (1 - 0.62 * t))
        fio(pile, path, r, tone, bone, 6, False, 0.7, (1, 0, 0))
        tip = path[-1]
        fio(pile, [path[-2], tip, tip + vec(0, -0.028, s * 0.03)], [0.0085, 0.0105, 0.004], horn, bone, 5, False, 1.0, (1, 0, 0))
        for t in (0.16, 0.5, 0.78):
            p = path[int(round(t * 7))]
            pile.tube([p - vec(0, 0, 0.016), p + vec(0, 0.004, 0.016)], [0.0205 * (1 - 0.45 * t)] * 2, trim, bone, 6, 40)
    cabo(pile, -0.062, 0.062, 0.0195, courovelho, 'arco', couro, 6)
    ends = [vec(0, 0.13 - recurve * 0.9, z) for z in (tall, -tall)]
    nock = vec(0, 0.17, 0)

    def pele(points):
        t = np.abs(points[:, 2]) / tall
        return {'corda': 1 - t, 'arcoC': np.where(points[:, 2] > 0, t, 0), 'arcoB': np.where(points[:, 2] <= 0, t, 0)}

    fio(glow, [ends[0], mix(ends[0], nock, 0.5), nock, mix(nock, ends[1], 0.5), ends[1]], 0.0042, luz, pele, 4)
    return ends, nock


def flecha(pile, glow, length=0.78, bone='flecha', tone='GhostWood', fletch=pano, head=brilhoso, r=0.0062):
    pile.tube([(0, 0, 0), (0, 0, length)], [r, r], tone, bone, 5, 60)
    for k in range(3):
        a = math.tau * k / 3 + 0.4
        out = vec(math.cos(a), math.sin(a), 0)
        side = np.cross(out, vec(0, 0, 1))
        pile.slab([(0.02, 0.004), (0.05, 0.034), (0.13, 0.034), (0.17, 0.004)], 0.004, fletch, bone, np.stack([vec(0, 0, 1), out, side], axis=1), (0, 0, 0), 0.05)
    glow.crystal((0, 0, length - 0.02), (0, 0, length + 0.1), 0.021, luz, bone, 4, 0.34)
    return pile


def aljava(pile, glow, bone='peito', center=(0.09, 1.3, -0.2), tilt=(-10, 0, 24), tone=couro, trim=ouro, count=6, fletch=pano):
    frame, c = euler(*tilt), vec(*center)
    P = lambda x, y, z: c + frame @ vec(x, y, z)
    ring = lambda r, y: [P(math.cos(a) * r, y, math.sin(a) * r * 0.8) for a in np.linspace(0, math.tau, 9)[:-1]]
    grid = [ring(0.045, -0.26), ring(0.056, -0.1), ring(0.062, 0.08), ring(0.07, 0.2)]
    casca(pile, grid, 0.01, lambda u, v: trim if u > 0.86 or u < 0.1 else tone, bone, True, None, 45, breu, trim)
    pile.raw(grid[0] + [P(0, -0.265, 0)], [(8, (i + 1) % 8, i) for i in range(8)] + [(8, i, (i + 1) % 8) for i in range(8)], tone, bone)
    for i in range(count):
        a = math.tau * i / count
        x, z, up = math.cos(a) * 0.034, math.sin(a) * 0.026, 0.3 + 0.03 * (i % 3)
        pile.tube([P(x * 0.6, 0.0, z * 0.6), P(x, up, z)], [0.006, 0.006], 'GhostWood', bone, 4)
        for k in range(3):
            b = math.tau * k / 3 + i
            out = frame @ vec(math.cos(b), 0, math.sin(b))
            up_ = frame @ vec(0, 1, 0)
            pile.slab([(-0.1, 0.004), (-0.085, 0.028), (-0.02, 0.03), (0, 0.004)], 0.004, fletch if i % 2 else 'OldBone', bone, np.stack([up_, out, np.cross(up_, out)], axis=1), P(x, up, z), 0.05)
    strap(pile, [vec(0.17, 1.46, -0.14), vec(0.15, 1.53, -0.03), vec(0.09, 1.46, 0.15), vec(-0.03, 1.32, 0.196), vec(-0.15, 1.17, 0.15), vec(-0.196, 1.1, 0.03)], 0.04, tone, bone, 0.01, lambda p: vec(p[0], max(0, p[1] - 1.45) * 4, p[2]))
    return pile


def besta(pile, glow, edge, wood='GhostWoodDark', tone=aco, trim=ouro, tall=0.36):
    fio(pile, [(0, 0.0, -0.34), (0, 0.012, -0.12), (0, 0.022, 0.1), (0, 0.028, 0.5)], [0.034, 0.024, 0.025, 0.027], wood, 'arma', 6, False, 1.35, (1, 0, 0))
    pile.block((0, 0.004, -0.34), (0.046, 0.1, 0.05), trim, 'arma', 0.01)
    pile.block((0, 0.058, 0.27), (0.02, 0.012, 0.48), sombra, 'arma', 0.003)
    pile.block((0, 0.055, 0.03), (0.05, 0.034, 0.075), trim, 'arma', 0.007)
    fio(pile, [(0, -0.02, 0.05), (0, -0.075, -0.02), (0, -0.085, -0.15)], [0.008, 0.008, 0.006], tone, 'arma', 4)
    for s, bone in ((-1, 'arcoB'), (1, 'arcoC')):
        path = [vec(s * x, 0.045, 0.47 - 0.42 * x * x * 2.2) for x in np.linspace(0.02, tall, 6)]
        fio(pile, path, [0.024, 0.0225, 0.02, 0.017, 0.013, 0.009], tone, bone, 5, False, 0.62, (0, 1, 0))
        pile.sphere(path[-1], 0.015, trim, bone, None, 4, 6)
    ends = [vec(s * tall, 0.045, 0.47 - 0.42 * tall * tall * 2.2) for s in (-1, 1)]
    nock = vec(0, 0.066, ends[0][2] - 0.02)

    def pele(points):
        t = np.clip(np.abs(points[:, 0]) / tall, 0, 1)
        return {'corda': 1 - t, 'arcoB': np.where(points[:, 0] < 0, t, 0), 'arcoC': np.where(points[:, 0] >= 0, t, 0)}

    fio(glow, [ends[0], mix(ends[0], nock, 0.5), nock, mix(nock, ends[1], 0.5), ends[1]], 0.0045, luz, pele, 4, False, 1.0, (0, 1, 0))
    fio(pile, [vec(math.cos(a) * 0.055, 0.045 + math.sin(a) * 0.012, 0.565 + math.sin(a) * 0.05) for a in np.linspace(0, math.tau, 9)[:-1]], 0.008, tone, 'arma', 4, True)
    pile.block((0, 0.045, 0.485), (0.075, 0.05, 0.03), trim, 'arma', 0.006)
    return ends, nock


def virote(pile, glow, bone='flecha'):
    pile.tube([(0, 0, 0), (0, 0, 0.36)], [0.0085, 0.0085], 'GhostWood', bone, 5, 60)
    for s in (-1, 1): pile.slab([(0.01, 0), (0.03, 0.03), (0.1, 0.03), (0.13, 0)], 0.004, pano, bone, np.stack([vec(0, 0, 1), vec(s, 0, 0), vec(0, s, 0)], axis=1), (0, 0, 0), 0.05)
    glow.crystal((0, 0, 0.34), (0, 0, 0.45), 0.024, luz, bone, 4, 0.34)
    return pile


def estandarte(pile, glow, bones=('pano1', 'pano2', 'pano3', 'pano4'), tone=pano, dark=panoescuro, trim=ouro, wood='GhostWoodDark', bone='haste', wide=0.36, long_=1.02, top=1.72):
    fio(pile, [(0, 0, -1.12), (0, 0, 0.3), (0, 0, top + 0.06)], [0.021, 0.0225, 0.019], wood, bone, 7)
    pile.tube([(0, 0, -1.2), (0, 0, -1.14), (0, 0, -1.02)], [0.005, 0.027, 0.027], sombra, bone, 7, 40)
    for z in (-0.98, -0.3, 0.6, 1.2): pile.tube([(0, 0, z - 0.012), (0, 0, z + 0.012)], [0.028, 0.028], trim, bone, 8, 40)
    cabo(pile, -0.1, 0.1, 0.0255, courovelho, bone, couro, 8)
    fio(pile, [(-wide - 0.05, 0.028, top), (0, 0.034, top), (wide + 0.05, 0.028, top)], [0.013, 0.018, 0.013], wood, bone, 6, False, 1.0, (0, 0, 1))
    for s in (-1, 1):
        pile.sphere((s * (wide + 0.065), 0.028, top), 0.026, trim, bone, None, 5, 8, smooth=30)
        pile.tube([(s * wide * 0.94, 0.03, top), (s * wide * 0.55, 0.016, top + 0.09), (0, 0.0, top + 0.12)], [0.005, 0.005, 0.005], trim, bone, 4)
    for k in range(3):
        a = math.radians(-42 + 42 * k)
        pile.tube([(0, 0, top + 0.08), (math.sin(a) * 0.05, 0, top + 0.08 + math.cos(a) * 0.05), (math.sin(a) * 0.075, 0, top + 0.13 + 0.035 * math.cos(a))], [0.012, 0.011, 0.003], trim, bone, 5)
    glow.crystal((0, 0, top + 0.1), (0, 0, top + 0.34), 0.038, luz, bone, 5, 0.36)
    glow.crystal((0.0, 0, top + 0.16), (0, 0, top + 0.02), 0.03, 'LumeCyan', bone, 5, 0.4)
    y0, rows, cols = 0.055, 12, np.linspace(-1, 1, 11)
    fall = [0.0 if abs(s) > 0.98 else -0.16 * (1 - abs(abs(s) - 0.5) / 0.5) for s in cols]
    grid = [[vec(s * wide * (1 - 0.05 * t), y0 + 0.022 * math.sin(s * 6.5) * t, top - 0.02 - long_ * t + fall[j] * t ** 2.2) for j, s in enumerate(cols)] for t in np.linspace(0, 1, rows)]
    limits = np.linspace(top - 0.02, top - 0.02 - long_ * 0.86, len(bones) + 1)

    def pele(points):
        z = points[:, 2]
        at = np.clip((limits[0] - z) / (limits[0] - limits[-1]) * len(bones), 0, len(bones) - 0.001)
        table = {name: np.clip(1 - np.abs(at - (k + 0.5)), 0, 1) for k, name in enumerate(bones)}
        table[bone] = np.clip(0.5 - at, 0, 1) * 1.6
        total = sum(table.values())
        return {k: v / np.maximum(total, 1e-9) for k, v in table.items()}

    random = sorte.Random(11)
    gone = {(rows - 2, 2), (rows - 2, 7), (rows - 3, 7), (rows - 2, 8), (5, 0), (6, 0), (7, 9)}
    casca(pile, grid, 0.012, lambda u, v: trim if abs(v - 0.5) > 0.41 or u < 0.05 else tone if abs(v - 0.5) > 0.14 or u > 0.72 else dark, pele, False, lambda i, j: (i, j) not in gone, 55, dark, trim, (0, 1, 0))

    def face(x, y):
        u, s = 0.42 - y * 0.27, x * 0.62
        return vec(s * wide, y0 + 0.022 * math.sin(s * 6.5) * u + 0.001, top - 0.02 - long_ * u)

    emblema(pile, face, trim, dark, pele, 0.007)
    face2 = lambda x, y: face(-x, y) - vec(0, 0.013, 0)
    emblema(pile, face2, trim, tone, pele, 0.007)
    for s in (-1, -0.5, 0, 0.5, 1): pile.tube([(s * wide * 0.94, 0.03, top + 0.016), (s * wide * 0.94, 0.055, top - 0.03)], [0.017, 0.017], trim, bone, 5)
    return pile
