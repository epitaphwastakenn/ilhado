from OCOS_kit import *

alturas = (1.05, 1.1, 1.2, 1.32, 1.42, 1.5, 1.54)
larguras = (0.166, 0.168, 0.19, 0.224, 0.218, 0.176, 0.13)
frentes = (0.13, 0.132, 0.16, 0.182, 0.164, 0.122, 0.1)
costas = (0.118, 0.12, 0.134, 0.156, 0.154, 0.128, 0.105)
chama = [(0.04, 1.0), (0.2, 0.62), (0.44, 0.2), (0.52, -0.14), (0.38, -0.5), (0, -0.66), (-0.38, -0.5), (-0.52, -0.14), (-0.4, 0.22), (-0.15, 0.5)]
miolo = [(0.02, 0.32), (0.17, 0.02), (0.2, -0.2), (0, -0.42), (-0.2, -0.2), (-0.14, 0.05)]


def torso(a, y, grow=0.0, square=2.25, keel=0.0, wide=26.0, slim=1.0):
    w, f, k = spl(y, alturas, larguras) * slim + grow, spl(y, alturas, frentes) * slim + grow, spl(y, alturas, costas) * slim + grow
    return corte(a, w, f, k, square, keel, wide) + vec(0, y, 0)


def lat(t): return math.sin(math.radians(t)), math.cos(math.radians(t))


def debrum(pile, spots, radius, tone, bone, sides=4, closed=False): return fio(pile, spots, radius, tone, bone, sides, closed)


def decalque(pile, surface, polygon, tone, bone, lift=0.004, holes=None):
    points = [surface(x, y) for x, y in polygon]
    heart = surface(*np.mean(np.array(polygon), axis=0))
    e = 0.02
    up = np.cross(surface(e, 0) - surface(-e, 0), surface(0, e) - surface(0, -e))
    up = unit(up)
    area = sum(polygon[i][0] * polygon[(i + 1) % len(polygon)][1] - polygon[(i + 1) % len(polygon)][0] * polygon[i][1] for i in range(len(polygon)))
    if area < 0: points = points[::-1]
    normal = unit(np.cross(points[1] - points[0], points[2] - points[1])) if len(points) < 4 else up
    points = [p + normal * lift for p in points] + [heart + normal * lift]
    n = len(points) - 1
    faces = [(n, i, (i + 1) % n) for i in range(n)]
    test = np.cross(points[0] - points[n], points[1] - points[n])
    if test @ normal < 0: faces = [f[::-1] for f in faces]
    return pile.raw(points, faces, tone, bone, 60)


def emblema(pile, surface, tone, inner, bone, lift=0.004, rays=True):
    decalque(pile, surface, chama, tone, bone, lift)
    decalque(pile, surface, miolo, inner, bone, lift * 1.6)
    decalque(pile, surface, [(-0.2, -0.76), (0.2, -0.76), (0.16, -1.02), (-0.16, -1.02)], tone, bone, lift)
    if rays:
        for a in (-68, -34, 34, 68):
            s, c = lat(a)
            tip, base = 1.22, 0.86
            decalque(pile, surface, [(s * base + c * 0.07, c * base - s * 0.07 + 0.05), (s * tip, c * tip + 0.05), (s * base - c * 0.07, c * base + s * 0.07 + 0.05)], tone, bone, lift)
    return pile


def placa_frente(pile, tone, trim, bone='peito', y0=1.09, y1=1.515, grow=0.008, keel=0.012, half=(90, 90, 86, 50), flute=0.0, flutes=5, flange=0.018, thick=0.014, rows=9, cols=15, back=False, point=0.0, hole=None, tint=None, rim=True, square=2.25, dip=0.04):
    grid = []
    ys = np.linspace(0, 1, rows)
    turn = 180 if back else 0
    for i, u in enumerate(ys):
        line = []
        for j in range(cols):
            v = 2 * j / (cols - 1) - 1
            top = y1 - dip * (1 - abs(v) ** 1.6) * (0.4 if back else 1.0)
            low = y0 - point * max(0.0, 1 - abs(v) * 1.7)
            y = low + (top - low) * u
            reach = spl(y, (y0, 1.32, 1.41, y1), half)
            a = v * reach
            f = flute * (j % 2) * math.sin(math.pi * min(1, u * 1.12 + 0.06)) if flute else 0
            p = torso(turn + a if back else a, max(1.05, y), grow + f, square, 0 if back else keel)
            if back: p = p - vec(0, 0, keel * 0.4 * max(0.0, 1 - abs(a) / 14.0))
            if i == 0: p = p + unit(p * vec(1, 0, 1)) * flange - vec(0, flange * 0.55, 0)
            line.append(p)
        grid.append(line)
    paint = tint or (lambda u, v: tone)
    mask = None if hole is None else (lambda i, j: (i, j) not in hole)
    casca(pile, grid, thick, paint, bone, False, mask, 14 if flute else 34, breu, trim)
    if rim:
        debrum(pile, [grid[-1][j] for j in range(cols)], 0.0095, trim, bone, 4)
        for j in (0, cols - 1): debrum(pile, [grid[i][j] for i in range(rows // 2, rows)], 0.0085, trim, bone, 4)
    return grid


def tiras_ombro(pile, tone, trim, wide=0.05, xs=(0.092, 0.142, 0.19), bone='peito'):
    for k, x in enumerate(xs):
        for s in (-1, 1):
            arc_ = [vec(s * x, 1.4 + 0.012 * k, 0.176 - 0.1 * x), vec(s * x, 1.47, 0.15 - 0.12 * x), vec(s * (x + 0.004), 1.522 - 0.16 * x, 0.085), vec(s * (x + 0.006), 1.536 - 0.17 * x, 0.0), vec(s * (x + 0.004), 1.522 - 0.16 * x, -0.085), vec(s * x, 1.47, -0.14 + 0.1 * x), vec(s * x, 1.4 + 0.012 * k, -0.166 + 0.08 * x)]
            rows = [[p - vec(wide / 2, 0.006 * s, 0), p + vec(wide / 2, -0.006 * s, 0)] for p in arc_]
            casca(pile, rows, 0.011, tone if k % 2 else brilhoso, bone, False, None, 50, breu, trim, (0, 1, 0))
            for i in (1, 5): rebite(pile, arc_[i], vec(0, 0.5, arc_[i][2] * 8), 0.0105, latao, bone, 4)
    return pile


def lenco(pile, tone, dark, bone='peito', knot=True):
    ring = lambda k: [corte(a, 0.128 + 0.012 * k, 0.128 + 0.016 * k, None, 2.0) + vec(0, 1.575 - 0.03 * k + 0.008 * math.sin(a * 0.11 + k * 2), 0.004) for a in range(0, 360, 24)]
    for k in range(3): fio(pile, ring(k), [0.022 + 0.003 * math.sin(j * 1.7 + k) for j in range(15)], tone if k != 1 else dark, bone, 5, True)
    if knot:
        pile.sphere((0.02, 1.518, 0.165), (0.03, 0.026, 0.022), tone, bone, None, 4, 7)
        for x, y, tilt in ((-0.02, 1.43, -8), (0.07, 1.4, 14)): strap(pile, [vec(0.02, 1.515, 0.172), vec((0.02 + x) / 2 + 0.01, 1.47, 0.188), vec(x, y, 0.19)], 0.04, tone, bone, 0.01, lambda p: vec(0, 0, 1))
    return pile


def alcas(pile, tone, bone='peito', x=0.115, buckle=latao, wide=0.036):
    for s in (-1, 1):
        path = [vec(s * x, 1.47, 0.142), vec(s * x * 1.02, 1.512, 0.105), vec(s * x * 1.05, 1.532, 0.03), vec(s * x * 1.05, 1.53, -0.05), vec(s * x, 1.485, -0.128)]
        strap(pile, path, wide, tone, bone, 0.011, lambda p: vec(0, 0.6, p[2] * 6))
        pile.block(vec(s * x, 1.488, 0.134), (wide * 1.25, 0.03, 0.014), buckle, bone, 0.003, euler(-38))
    return pile


def gola(pile, tone, trim, wide=0.186, bone='peito', tall=1.578, neck=0.112, tilt=0.012, lames=2):
    rows = [(1.452, wide, 0.158), (1.492, wide * 0.93, 0.15), (1.528, wide * 0.74, 0.132), (1.55, neck * 1.1, neck * 1.08), (tall, neck, neck)]
    grid = [[corte(a, w, d, d * 0.98, 2.1) + vec(0, y + tilt * -math.cos(math.radians(a)) * (0.3 if y > 1.5 else 1.0), 0) for a in range(0, 360, 24)] for y, w, d in rows]
    casca(pile, grid, 0.012, tone, bone, True, None, 36, fundo, trim)
    debrum(pile, grid[-1], 0.0085, trim, bone, 4, True)
    if lames > 1:
        ring = [[corte(a, w, d, d, 2.1) + vec(0, y, 0) for a in range(0, 360, 24)] for y, w, d in ((1.522, neck * 1.4, neck * 1.34), (1.548, neck * 1.22, neck * 1.2))]
        casca(pile, ring, 0.01, tone, bone, True, None, 36, fundo, trim)
    return pile


def ombro(e, tall=1.47, out=0.25, wide=1.0): return vec((-1 if e == 'E' else 1) * out * wide, tall, 0)


def ombreira(pile, b, e, tone, trim, lames=4, size=1.0, reach=(74, 74), rise=-34, fall=100, drop=0.0, point=0.0, rivets=latao, tones=None, back_=0.0, thick=0.012, ridge=0.0, bone=None, cols=9):
    side = -1 if e == 'E' else 1
    bone, c = bone or 'ombreira' + e, ombro(e, 1.462, 0.243, b.wide)
    step = (fall - rise) / lames
    for k in range(lames):
        a0, a1 = rise + step * k - (5 if k else 0), rise + step * (k + 1) + 4
        shrink = 1.0 - 0.045 * k
        grid = []
        for i in range(4):
            phi = math.radians(a0 + (a1 - a0) * i / 3)
            line = []
            for j in range(cols):
                v = 2 * j / (cols - 1) - 1
                psi = math.radians(v * (reach[0] if v > 0 else reach[1]) * (1 - 0.1 * k))
                r = size * shrink * (0.128 + ridge * max(0, 1 - abs(v) * 4) + 0.006 * (i == 3))
                extra = point * (1 - abs(v)) * (i / 3) if k == lames - 1 else 0
                way = vec(side * math.sin(phi), math.cos(phi), 0)
                p = c + way * (r * math.cos(psi) * (1 + extra)) + vec(0, 0, 1) * (math.sin(psi) * size * shrink * 0.142 + back_ * -0.01)
                p[1] -= drop * k
                line.append(p)
            grid.append(line)
        shade = tones[k % len(tones)] if tones else tone
        casca(pile, grid, thick, lambda u, v, shade=shade: trim if u > 0.7 and trim else shade, bone, False, None, 40, breu, trim or shade)
        if rivets:
            for j in (1, cols - 2):
                p, q = grid[1][j], grid[1][j] - c
                rebite(pile, p, unit(q), 0.0085, rivets, bone, 4)
    return pile


def guarda_pescoco(pile, b, e, tone, trim, size=1.0):
    side, bone = -1 if e == 'E' else 1, 'ombreira' + e
    grid = []
    for i, (t, h) in enumerate(((0, 0.0), (0.5, 0.055), (1, 0.105))):
        grid.append([vec(side * (0.168 + 0.028 * t + 0.03 * abs(v) ** 2), 1.552 + h * size * (1 - 0.55 * abs(v) ** 2.2), v * 0.125 * size + 0.006) for v in np.linspace(-1, 1, 9)])
    casca(pile, grid, 0.011, tone, bone, False, None, 40, breu, trim, (side, 0.2, 0))
    debrum(pile, grid[-1], 0.0085, trim, bone, 4)
    return pile


def tubo(pile, a, b, radii, tint, bone, sides=10, thick=0.011, arc=None, front=(0, 0, 1), mask=None, dark=breu, edge=None, smooth_=42, wave=None, square=2.0, ridge=0.0, offset=(0, 0, 0), spin=0.0, dentro=True):
    a, b = vec(*a) + vec(*offset), vec(*b) + vec(*offset)
    axis = unit(b - a)
    f = unit(vec(*front) - axis * (axis @ vec(*front)))
    r = np.cross(f, axis)
    if r[0] < 0: r = -r
    closed = arc is None
    angles = [360.0 * j / sides + spin for j in range(sides)] if closed else list(np.linspace(arc[0], arc[1], sides))
    grid = []
    for i, (t, rx, rz) in enumerate(radii):
        line = []
        for j, ang in enumerate(angles):
            q = corte((ang + 180) % 360 - 180, rx, rz, rz, square, ridge, 24)
            shift = wave(i, j) if wave else 0
            line.append(a + (b - a) * t + r * q[0] + f * q[2] + axis * shift)
        grid.append(line)
    casca(pile, grid, thick, tint, bone, closed, mask, smooth_, dark, edge, None, dentro)
    return grid


def malha_tint(rows, sides, a=malha, b=sombra): return lambda u, v: a if int(u * rows) % 2 else b


def manga(pile, b, e, tones=(malha, sombra), low=0.96, grow=1.0, torn=0):
    a, c = b.at('braco' + e), b.at('antebraco' + e)
    rows, marks = 9, [(-0.12, 0.052, 0.06), (0.05, 0.08, 0.084), (0.3, 0.083, 0.086), (0.55, 0.08, 0.082), (0.78, 0.082, 0.084), (1.0, 0.092, 0.094)]
    ts, xs, zs = [m[0] for m in marks], [m[1] for m in marks], [m[2] for m in marks]
    radii = [(t, float(spl(t, ts, xs)) * grow, float(spl(t, ts, zs)) * grow) for t in np.linspace(-0.12, low, rows)]
    random = sorte.Random(torn + (3 if e == 'E' else 5))
    gone = {(i, j) for i in (rows - 2, rows - 3) for j in range(12) if torn and random.random() < (0.36 if i == rows - 2 else 0.1)}
    return tubo(pile, a, c, radii, malha_tint(rows - 1, 12, *tones), 'braco' + e, 12, 0.01, mask=(lambda i, j: (i, j) not in gone) if torn else None, wave=lambda i, j: 0.015 * (j % 2) if i else 0, smooth_=60)


def cotoveleira(pile, b, e, tone, trim, wing=0.07, spike=0.0, size=1.0):
    side, c = -1 if e == 'E' else 1, b.at('antebraco' + e)
    grid = []
    for i, t in enumerate(np.linspace(0, 1, 5)):
        lat_, r = math.radians(4 + 92 * t), 0.078 * size
        grid.append([c + vec(side * 0.012, 0, 0) + euler(0, side * 14) @ vec(side * math.sin(lat_) * math.cos(a) * r * 0.82 if False else math.cos(lat_) * side * r * 0.92, math.sin(lat_) * math.sin(a) * r * 1.06, math.sin(lat_) * math.cos(a) * r * 1.04) for a in np.linspace(0, math.tau, 11)[:-1]])
    casca(pile, grid, 0.011, lambda u, v: trim if u > 0.78 else tone, 'antebraco' + e, True, None, 38, breu, trim, None)
    if wing:
        frame = euler(0, side * 90)
        leaf = [(-0.5, -0.62), (0.1, -0.86), (0.62, -0.44), (0.8, 0), (0.62, 0.44), (0.1, 0.86), (-0.5, 0.62), (-0.2, 0)]
        pile.slab([(x * wing, y * wing) for x, y in leaf], 0.012, tone, 'antebraco' + e, euler(0, side * 76), c + vec(side * 0.07, 0, 0.012), 0.2)
        rebite(pile, c + vec(side * 0.079, 0, 0.012), (side, 0, 0), 0.014, trim, 'antebraco' + e)
    if spike: pile.spike(c + vec(side * 0.07, 0, -0.012), c + vec(side * (0.07 + spike), 0.012, -0.03), 0.026, trim, 'antebraco' + e, 6)
    return pile


def antebraco(pile, b, e, tone, trim, straps=None, ridge=0.006, grow=1.0):
    a, c = b.at('antebraco' + e), b.at('mao' + e)
    radii = [(0.14, 0.064, 0.066), (0.3, 0.07, 0.072), (0.55, 0.064, 0.066), (0.86, 0.05, 0.052)]
    side = -1 if e == 'E' else 1
    grid = tubo(pile, a, c, [(t, x * grow, z * grow) for t, x, z in radii], lambda u, v: trim if u < 0.16 else tone, 'antebraco' + e, 10, 0.011, ridge=ridge, edge=trim)
    if straps:
        for t in (0.36, 0.66):
            r = spl(t, [q[0] for q in radii], [q[1] for q in radii]) * grow + 0.004
            tubo(pile, a, c, [(t - 0.045, r + 0.003, r * 1.03 + 0.003), (t + 0.045, r + 0.003, r * 1.03 + 0.003)], straps, 'antebraco' + e, 10, 0.006, ridge=ridge, dentro=False)
    return grid


def manopla(pile, b, e, tone, trim, glove=courovelho, cuff=1.0, point=0.0, knuckles=None, hour=True):
    side, bone = -1 if e == 'E' else 1, 'mao' + e
    wrist, elbow, fist = b.at('mao' + e), b.at('antebraco' + e), b.punho(e)
    d = unit(wrist - elbow)
    if hour:
        up = wrist - d * 0.098 * cuff
        tubo(pile, wrist + d * 0.012, up, [(0.0, 0.04, 0.043), (0.42, 0.048, 0.05), (1.0, 0.08, 0.082)], lambda u, v: tone, bone, 9, 0.01, edge=trim, wave=lambda i, j: point * max(0, math.cos(math.tau * j / 9)) if i == 2 else 0)
    z = vec(0, 0, 1)
    f = unit(z - d * (z @ d))
    o = np.cross(d, f)
    if o[0] * side < 0: o = -o
    P = lambda out, down, fore: fist + o * out + d * down + f * fore
    grid = [[P(0.026 + 0.026 * math.cos(math.radians(v * 74)) + (0.006 if i == 1 else 0), -0.066 + 0.054 * i, v * 0.052 * (1 - 0.06 * (i == 0))) for v in np.linspace(-1, 1, 6)] for i in range(3)]
    casca(pile, grid, 0.012, lambda u, v: tone, bone, False, None, 40, courovelho, trim, o)
    pile.block(P(0.006, -0.03, 0), (0.056, 0.07, 0.092), glove, bone, 0.016, np.stack([o, -d, f], axis=1))
    for k in range(4):
        fore = 0.0385 - 0.0257 * k
        r, w = 0.041 - 0.002 * abs(k - 1.4), 0.0118
        fio(pile, [P(math.cos(math.radians(t)) * r, math.sin(math.radians(t)) * r + 0.004, fore) for t in (30, 98, 150, 196)], [w * 1.18, w * 1.12, w * 1.02, w * 0.72], glove, bone, 4, False, 1.15, f, 60)
        lame = [[P(math.cos(math.radians(t)) * (r + q), math.sin(math.radians(t)) * (r + q) + 0.004, fore + s * 0.0125) for s in (-1, 1)] for t, q in ((-8, 0.012), (34, 0.016), (62, 0.013), (90, 0.013))]
        mid = unit(o * math.cos(math.radians(40)) + d * math.sin(math.radians(40)))
        casca(pile, lame, 0.007, lambda u, v: trim if 0.3 < u < 0.7 and knuckles is None else tone, bone, False, None, 30, tone, tone, mid, False)
        if knuckles: rebite(pile, P(math.cos(0.42) * (r + 0.017), math.sin(0.42) * (r + 0.017), fore), o + d * 0.4, 0.0105, knuckles, bone, 4, 1.1)
    thumb = [P(-0.002, -0.05, 0.05), P(-0.03, -0.026, 0.062), P(-0.047, 0.004, 0.044), P(-0.04, 0.03, 0.02)]
    fio(pile, thumb, [0.017, 0.0165, 0.0145, 0.009], glove, bone, 5, False, 1.0, (0, 1, 0), 60)
    pile.block(P(-0.038, -0.018, 0.062), (0.024, 0.036, 0.022), tone, bone, 0.006, np.stack([o, -d, f], axis=1) @ euler(0, 30, 30))
    return pile


def coxote(pile, b, e, tone, trim, arc=(-112, 112), top=0.2, straps=courovelho, ridge=0.008, tint=None, rows=5):
    a, c = b.at('coxa' + e), b.at('canela' + e)
    radii = [(top, 0.098, 0.1), (top + (0.9 - top) * 0.3, 0.103, 0.104), (top + (0.9 - top) * 0.65, 0.094, 0.095), (0.9, 0.084, 0.086)]
    grid = tubo(pile, a, c, radii, tint or (lambda u, v: trim if u < 0.2 else tone), 'coxa' + e, 11, 0.012, arc, ridge=ridge, edge=trim)
    if straps:
        for t in (top + 0.18, 0.76):
            r = float(spl(t, [q[0] for q in radii], [q[1] for q in radii])) - 0.004
            tubo(pile, a, c, [(t - 0.035, r, r), (t + 0.035, r, r)], straps, 'coxa' + e, 6, 0.006, (arc[1] - 10, 370 + arc[0]))
    return grid


def calca(pile, b, e, tone=malha, other_=None, knee=True, grow=1.0):
    a, c, d = b.at('coxa' + e), b.at('canela' + e), b.at('pe' + e)
    tint = malha_tint(4, 10, tone, other_) if other_ else tone
    tubo(pile, a, c, [(-0.02, 0.094 * grow, 0.1 * grow), (0.3, 0.094 * grow, 0.096 * grow), (0.65, 0.082 * grow, 0.084 * grow), (0.97, 0.07 * grow, 0.072 * grow)], tint, 'coxa' + e, 10, 0.012)
    if knee: tubo(pile, c, d, [(-0.04, 0.066, 0.068), (0.12, 0.066, 0.07), (0.3, 0.07, 0.076)], tint if not other_ else tone, 'canela' + e, 10, 0.012)
    return pile


def joelheira(pile, b, e, tone, trim, wing=0.058, spike=0.0, size=1.0):
    side, c = -1 if e == 'E' else 1, b.at('canela' + e) + vec(0, 0.004, 0.012)
    grid = []
    for t in (0.02, 0.4, 0.74, 1.0):
        l, r = math.radians(3 + 92 * t), 0.082 * size
        grid.append([c + vec(math.sin(l) * math.cos(a) * r * 1.02, math.sin(l) * math.sin(a) * r * 1.1, 0.02 + math.cos(l) * r * (1.0 + 0.16 * max(0, math.cos(a * 2)))) for a in np.linspace(0, math.tau, 11)[:-1]])
    casca(pile, grid, 0.011, lambda u, v: trim if u > 0.7 else tone, 'canela' + e, True, None, 38, breu, trim, None)
    for dy, tilt in ((0.078, -14), (-0.078, 14)):
        lame = [[c + vec(math.sin(math.radians(v)) * 0.088, dy + s * 0.024 + 0.01 * math.cos(math.radians(v)) * (1 if dy < 0 else -1), -0.008 + math.cos(math.radians(v)) * 0.09) for v in np.linspace(-84, 84, 8)] for s in (-1, 1)]
        casca(pile, lame, 0.01, tone, 'canela' + e, False, None, 40, breu, trim, (0, 0, 1))
    if wing:
        leaf = [(-0.62, -0.5), (0.0, -0.9), (0.66, -0.5), (0.4, 0), (0.66, 0.5), (0.0, 0.9), (-0.62, 0.5)]
        pile.slab([(x * wing, y * wing) for x, y in leaf], 0.012, tone, 'canela' + e, euler(0, side * 84), c + vec(side * 0.088, 0, -0.012), 0.2)
        rebite(pile, c + vec(side * 0.097, 0, -0.012), (side, 0, 0), 0.012, trim, 'canela' + e)
    if spike: pile.spike(c + vec(0, 0, 0.09), c + vec(0, 0.008, 0.09 + spike), 0.03, trim, 'canela' + e, 6)
    return pile


def greva(pile, b, e, tone, trim, arc=None, ridge=0.008, straps=None, tint=None, low=0.98):
    a, c = b.at('canela' + e), b.at('pe' + e)
    radii = [(0.14, 0.072, 0.074), (0.32, 0.081, 0.086), (0.58, 0.074, 0.077), (0.84, 0.058, 0.061), (low, 0.063, 0.068)]
    grid = tubo(pile, a, c, radii, tint or (lambda u, v: trim if u < 0.14 else tone), 'canela' + e, 10, 0.012, arc, ridge=ridge, edge=trim)
    if straps and arc:
        for t in (0.38, 0.7):
            r = float(spl(t, [q[0] for q in radii], [q[1] for q in radii])) - 0.004
            tubo(pile, a, c, [(t - 0.035, r, r * 1.05), (t + 0.035, r, r * 1.05)], straps, 'canela' + e, 6, 0.006, (arc[1] - 10, 370 + arc[0]))
    return grid


def sapato(pile, b, e, tone, trim, point=0.05, sole=courovelho, lames=5, wide=1.0, bend_=0.0):
    side, c, bone = -1 if e == 'E' else 1, b.at('pe' + e), 'pe' + e
    x, z0, z1 = c[0], c[2] - 0.075, c[2] + 0.21
    shape = [(0.0, 0.042, 0.075), (0.16, 0.055, 0.118), (0.34, 0.057, 0.122), (0.55, 0.062, 0.084), (0.76, 0.06, 0.062), (0.92, 0.042, 0.046), (1.0, 0.014, 0.03)]
    ts, ws, hs = [s[0] for s in shape], [s[1] for s in shape], [s[2] for s in shape]
    spot = lambda t, v, grow=0.0: vec(x + side * 0.03 * t * t + math.sin(math.radians(v * 90)) * (spl(t, ts, ws) * wide + grow), 0.012 + abs(math.cos(math.radians(v * 90))) ** 0.8 * (spl(t, ts, hs) + grow) + bend_ * max(0, t - 0.8) * 0.4, z0 + (z1 - z0) * t + point * max(0, t - 0.7) / 0.3)
    vs = np.linspace(-1, 1, 8)
    casca(pile, [[spot(t, v) for v in vs] for t in (0.0, 0.12, 0.36)], 0.012, tone, bone, False, None, 44, breu, trim, (0, 1, 0))
    span = 0.66 / lames
    for k in range(lames):
        t0, t1 = 0.33 + span * k, min(1.0, 0.33 + span * (k + 1) + 0.035)
        casca(pile, [[spot(t, v, 0.007 * (1 - i)) for v in vs] for i, t in enumerate((t0, t1))], 0.009, tone, bone, False, None, 44, breu, trim if k == 0 else tone, (0, 1, 0), k == 0)
    outline = [spot(t, 1) * vec(1, 0, 1) for t in (0, 0.2, 0.5, 0.8, 1.0)] + [spot(t, -1) * vec(1, 0, 1) for t in (0.92, 0.7, 0.45, 0.15)]
    pile.slab([(p[0], -p[2]) for p in outline], 0.02, sole, bone, euler(-90), vec(0, 0.011, 0), 0.02)
    return pile


def saia(pile, bones=('fraldaE', 'fraldaD'), y0=1.07, y1=0.68, tones=(malha, sombra), flare=1.3, rows=10, cols=18, jag=0.018, torn=0, split=0.0, thick=0.011, grow=0.0):
    grid, random = [], sorte.Random(torn + 1)
    drops = [random.uniform(0, 0.05) * (1 if torn else 0) for _ in range(cols)]
    for i in range(rows):
        t = i / (rows - 1)
        k = 1 + (flare - 1) * t ** 0.8
        w, f, h = 0.166 + grow, 0.132 + grow, 0.12 + grow
        line = []
        for j in range(cols):
            a = 360.0 * j / cols
            p = corte((a + 180) % 360 - 180, w * k, f * k * 1.02, h * k * 1.08, 2.2)
            line.append(p + vec(0, y0 + (y1 - y0) * t + (jag * (j % 2) if i else 0) - (drops[j] if i == rows - 1 else 0), 0))
        grid.append(line)

    def pele(points):
        d = np.clip(points[:, 0] / 0.07 * 0.5 + 0.5, 0, 1)
        up = np.clip((y0 - points[:, 1]) / 0.12, 0, 1)
        return {'quadril': 1 - up, bones[0]: up * (1 - d), bones[1]: up * d}

    gone = {(rows - 2, j) for j in range(cols) if torn and random.random() < 0.24} | ({(i, j) for i in range(2, rows - 1) for j in (0, cols - 1)} if split else set())
    casca(pile, grid, thick, malha_tint(rows - 1, cols, *tones), pele, True, lambda i, j: (i, j) not in gone, 50)
    return pile


def escarcelas(pile, e, tone, trim, plates=3, size=1.0, bone=None, y=1.03):
    side, bone = -1 if e == 'E' else 1, bone or 'fralda' + e
    for k in range(plates):
        t0, t1 = k / plates, (k + 1) / plates + 0.06
        grid = []
        for t in (t0, (t0 + t1) / 2, t1):
            line = []
            for v in np.linspace(-1, 1, 8):
                a = side * (46 + v * 40)
                p = corte(a, 0.2 + 0.042 * t, 0.172 + 0.05 * t, None, 2.2)
                line.append(p * vec(1, 0, 1) * (1.0 - 0.012 * k) + vec(0, y - 0.3 * size * t - (0.03 * (1 - abs(v)) if k == plates - 1 and t == t1 else 0), 0))
            grid.append(line)
        casca(pile, grid, 0.012, tone, bone, False, None, 40, breu, trim, (side, 0.2, 0.9))
        for q in (1, 6): rebite(pile, grid[0][q] - vec(0, 0.014, 0), grid[0][q] * vec(1, 0, 1), 0.008, trim, bone, 4)
    return pile


def aros_cintura(pile, tone, trim, count=3, y=1.09, tall=0.05, bone='quadril', grow=0.012):
    for k in range(count):
        y0 = y - (tall - 0.008) * k
        k0, k1 = 1 + 0.055 * k, 1 + 0.055 * (k + 1) + 0.02
        grid = [[corte(a, 0.168 * q + grow, 0.134 * q + grow, 0.122 * q + grow, 2.2) + vec(0, h, 0) for a in range(-180, 180, 20)] for q, h in ((k0, y0), (k1, y0 - tall))]
        casca(pile, grid, 0.011, lambda u, v: tone, 'tronco' if k == 0 else bone, True, None, 40, breu, trim)
    return pile


def cinto(pile, tone=couro, buckle=latao, y=1.075, wide=0.05, grow=0.02, tilt=0.0, bone='quadril', drop=True):
    path = [corte(a, 0.168 + grow, 0.134 + grow, 0.122 + grow, 2.2) + vec(0, y + tilt * math.sin(math.radians(a)), 0) for a in range(-180, 181, 18)]
    rows = [[p - vec(0, wide / 2, 0), p + vec(0, wide / 2, 0)] for p in path]
    casca(pile, rows, 0.012, tone, bone, False, None, 60, tone)
    front = vec(0, y, 0.134 + grow)
    pile.block(front, (wide * 1.3, wide * 1.3, 0.016), buckle, bone, 0.004)
    pile.block(front + vec(0, 0, 0.006), (wide * 0.7, wide * 0.7, 0.012), tone, bone, 0.002)
    if drop:
        strap(pile, [front + vec(0.03, -0.01, 0.006), front + vec(0.044, -0.07, 0.014), front + vec(0.05, -0.15, 0.01)], 0.032, tone, bone, 0.009, lambda p: vec(0, 0, 1))
        pile.block(front + vec(0.051, -0.165, 0.01), (0.036, 0.03, 0.014), buckle, bone, 0.003)
    return pile


def pano_grade(pile, tops, falls, tint, bones, limits, rows=7, torn=0.05, seed=1, thick=0.012, out=(0, 0, 1), dark=None, edge=None, wave=0.0, curl=0.0, notch=0.35):
    random, cols = sorte.Random(seed), len(tops)
    grid = []
    drops = [random.uniform(-1, 0.6) * torn for _ in range(cols)]
    for i in range(rows):
        t = i / (rows - 1)
        line = []
        for j in range(cols):
            p = mix(tops[j], falls[j], t)
            p = p + vec(*out) * (wave * math.sin(j * 2.1 + seed) * t + curl * math.sin(math.pi * t))
            p[1] += drops[j] * t ** 3
            line.append(p)
        grid.append(line)
    gone = {(rows - 2, j) for j in range(cols - 1) if random.random() < notch}
    gone |= {(rows - 3, j) for (i, j) in list(gone) if random.random() < 0.3}

    def pele(points):
        y = points[:, 1]
        marks = list(limits)
        table = {}
        for k, name in enumerate(bones):
            up = np.ones(len(points)) if k == 0 else np.clip((marks[k - 1] + 0.045 - y) / 0.09, 0, 1)
            down = np.zeros(len(points)) if k == len(bones) - 1 else np.clip((marks[k] + 0.045 - y) / 0.09, 0, 1)
            table[name] = up - down if k else 1 - down
        return {k: np.clip(v, 0, 1) for k, v in table.items()}

    casca(pile, grid, thick, tint, pele, False, lambda i, j: (i, j) not in gone, 55, dark or tint, edge, out)
    return grid


def suja(pile, before, tone, dark, y, seed=1, tall=0.16, size=0.11):
    n = ruido(size, seed)
    return mancha(pile, before, lambda p: (y - p[:, 1]) / tall + n(p) * 0.55 - 0.2, dark, (tone,))


def tabardo(pile, tone=pano, dark=panoescuro, trim=ouro, front=('tabF1', 'tabF2'), back=('tabT1', 'tabT2'), low=(0.52, 0.56), chest=True, seed=3, wide=0.15, emblem=True, sash=None):
    if chest:
        for back_ in (False, True):
            grid = []
            for y in np.linspace(1.075, 1.515, 7):
                half = spl(y, (1.075, 1.3, 1.42, 1.515), (74, 60, 46, 58))
                line = [torso((180 if back_ else 0) + v * half, y - (0.03 * (1 - abs(v)) if y > 1.5 else 0), 0.026) for v in np.linspace(-1, 1, 11)]
                grid.append(line)
            casca(pile, grid, 0.012, lambda u, v: trim if abs(v - 0.5) > 0.41 else tone, 'peito', False, None, 50, dark, trim)
        if emblem:
            face = lambda x, y: torso(x * 30, 1.315 + y * 0.095, 0.03)
            emblema(pile, face, trim, dark, 'peito', 0.004)
        for s in (-1, 1): strap(pile, [vec(s * 0.12, 1.5, 0.128), vec(s * 0.125, 1.545, 0.07), vec(s * 0.128, 1.555, 0.0), vec(s * 0.125, 1.54, -0.07), vec(s * 0.12, 1.5, -0.132)], 0.085, tone, 'peito', 0.011, lambda p: vec(0, 0.7, p[2] * 5))
    for back_, bones, y1 in ((False, front, low[0]), (True, back, low[1])):
        q = -1 if back_ else 1
        tops = [vec(x, 1.06, q * (0.153 if not back_ else 0.141) * (1 - 1.2 * x * x / 0.05 * 0.12)) for x in np.linspace(-wide * 0.92, wide * 0.92, 8)]
        falls = [vec(x * 1.22, y1, q * (0.215 - 0.5 * x * x)) for x in np.linspace(-wide * 0.92, wide * 0.92, 8)]
        before = len(pile.faces)
        pano_grade(pile, tops, falls, lambda u, v: trim if abs(v - 0.5) > 0.43 else tone, ('quadril',) + bones, (1.02, 0.8), 8, 0.06, seed + back_, 0.012, (0, 0, q), lambda u, v: dark, dark, 0.012)
        suja(pile, before, tone, dark, 0.74, seed + back_)
    return pile


def capa(pile, bones, tone, dark, trim=None, y0=1.5, y1=0.62, wide=(0.17, 0.32), seed=5, torn=0.09, cols=10, side=0.0, notch=0.45, depth=0.165):
    tops = [vec(side + x, y0 + 0.01 * math.cos(x * 9), -depth + 0.9 * x * x) for x in np.linspace(-wide[0], wide[0], cols)]
    falls = [vec(side * 1.1 + x, y1, -depth - 0.075 + 0.35 * x * x) for x in np.linspace(-wide[1], wide[1], cols)]
    marks = np.linspace(y0 - 0.08, y1 + 0.16, len(bones))
    return pano_grade(pile, tops, falls, lambda u, v: trim if trim and (abs(v - 0.5) > 0.44) else tone, ('peito',) + tuple(bones), marks, 10, torn, seed, 0.012, (0, 0, -1), lambda u, v: dark, dark, 0.018, 0.03, notch)


def corrente_solta(pile, path, bones, tone, links=9, size=0.017):
    path = [vec(*p) for p in path]
    for i in range(links):
        t = i / (links - 1) * (len(path) - 1)
        k = min(int(t), len(path) - 2)
        c, way = mix(path[k], path[k + 1], t - k), unit(path[k + 1] - path[k])
        bone = bones if isinstance(bones, str) else bones[min(len(bones) - 1, int(i / links * len(bones)))]
        side = facing(way, (0, 0, 1) if i % 2 else (1, 0, 0.1))
        ring = [c + side @ vec(math.cos(a) * size * 0.72, 0, math.sin(a) * size * 1.25) for a in np.linspace(0, math.tau, 7)[:-1]]
        fio(pile, ring, size * 0.3, tone, bone, 4, True)
    return pile
