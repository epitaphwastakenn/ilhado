from BICHOS_fera import *

escala = 5.0
branco, sombra, meio, escuro, breu, casco = 'BorealFur', 'BorealFurDark', 'CavernRockLight', 'CavernRockDark', 'DeepBlack', 'DeepBlack'
luz, rosa, gelo = 'BorealGreen', 'BorealPink', 'LumeCyan'
rapido = '-rapido' in sys.argv

f = Fera('cervo_boreal')
f.root = 'corpo'
f.bone('corpo', (0, 1.24, -0.06))
f.bone('quadril', (0, 1.27, -0.34), 'corpo')
f.bone('peito', (0, 1.27, 0.2), 'corpo')
f.bone('pescoco1', (0, 1.42, 0.33), 'peito')
f.bone('pescoco2', (0, 1.73, 0.54), 'pescoco1')
f.bone('cabeca', (0, 2.09, 0.735), 'pescoco2')
f.bone('mandibula', (0, 2.03, 0.83), 'cabeca')
f.bone('galhada', (0, 2.19, 0.755), 'cabeca')
f.bone('orelhaE', (-0.075, 2.17, 0.7), 'cabeca', True)
f.bone('cauda', (0, 1.36, -0.66), 'quadril')
f.bone('ombroFE', (-0.15, 1.2, 0.4), 'peito', True)
f.bone('bracoFE', (-0.165, 0.95, 0.27), 'ombroFE', True)
f.bone('canelaFE', (-0.155, 0.545, 0.335), 'bracoFE', True)
f.bone('cascoFE', (-0.155, 0.135, 0.31), 'canelaFE', True)
f.bone('ombroTE', (-0.13, 1.28, -0.42), 'quadril', True)
f.bone('bracoTE', (-0.17, 0.98, -0.26), 'ombroTE', True)
f.bone('canelaTE', (-0.15, 0.64, -0.62), 'bracoTE', True)
f.bone('cascoTE', (-0.15, 0.135, -0.55), 'canelaTE', True)
for s, e in lados:
    f.leg('F' + e, 'ombroF' + e, 'bracoF' + e, 'canelaF' + e, (s * 0.155, 0, 0.35))
    f.leg('T' + e, 'ombroT' + e, 'bracoT' + e, 'canelaT' + e, (s * 0.15, 0, -0.51))

m = Massa(0.0135, 0.05)
m.on('pele', branco)
m.ball((0, 1.24, 0.2), (0.178, 0.285, 0.285), 'peito', 0.08)
m.ball((0, 1.42, 0.13), (0.092, 0.125, 0.23), 'peito', 0.12)
m.ball((0.1, 1.24, 0.27), (0.095, 0.225, 0.16), 'peito', 0.07, None, True)
m.ball((0, 1.265, -0.08), (0.165, 0.212, 0.34), 'corpo', 0.14)
m.ball((0, 1.325, -0.32), (0.136, 0.155, 0.26), 'corpo', 0.12)
m.ball((0, 1.325, -0.47), (0.152, 0.172, 0.205), 'quadril', 0.1)
m.ball((0.075, 1.32, -0.5), (0.1, 0.165, 0.165), 'quadril', 0.07, None, True)
m.chain([(0, 1.36, 0.27), (0, 1.55, 0.425), (0, 1.74, 0.545)], [0.162, 0.116, 0.088], ['pescoco1', 'pescoco1'], 0.13)
m.chain([(0, 1.74, 0.545), (0, 1.93, 0.645), (0, 2.1, 0.735)], [0.088, 0.073, 0.07], ['pescoco2', 'pescoco2'], 0.06)
for s, e in lados:
    m.ball((s * 0.135, 1.18, 0.33), (0.07, 0.18, 0.12), 'ombroF' + e, 0.06, euler(-16))
    m.cone((s * 0.152, 1.1, 0.32), (s * 0.163, 0.95, 0.265), 0.088, 0.068, 'ombroF' + e, 0.05)
    m.cone((s * 0.163, 0.95, 0.265), (s * 0.158, 0.74, 0.308), 0.07, 0.043, 'bracoF' + e, 0.03)
    m.cone((s * 0.158, 0.74, 0.308), (s * 0.155, 0.565, 0.328), 0.043, 0.034, 'bracoF' + e, 0.02)
    m.ball((s * 0.155, 0.54, 0.335), (0.038, 0.05, 0.042), 'canelaF' + e, 0.022)
    m.cone((s * 0.155, 0.51, 0.325), (s * 0.155, 0.17, 0.302), 0.028, 0.0245, 'canelaF' + e, 0.018)
    m.ball((s * 0.155, 0.145, 0.298), (0.033, 0.036, 0.037), 'cascoF' + e, 0.016)
    m.cone((s * 0.155, 0.135, 0.302), (s * 0.155, 0.07, 0.335), 0.029, 0.031, 'cascoF' + e, 0.012)
    m.ball((s * 0.128, 1.18, -0.42), (0.098, 0.205, 0.165), 'ombroT' + e, 0.06, euler(14))
    m.cone((s * 0.14, 1.16, -0.4), (s * 0.165, 0.99, -0.29), 0.122, 0.078, 'ombroT' + e, 0.06)
    m.cone((s * 0.166, 0.98, -0.285), (s * 0.158, 0.82, -0.45), 0.08, 0.052, 'bracoT' + e, 0.04)
    m.cone((s * 0.158, 0.82, -0.45), (s * 0.15, 0.66, -0.605), 0.052, 0.032, 'bracoT' + e, 0.02)
    m.cone((s * 0.152, 0.83, -0.52), (s * 0.15, 0.665, -0.645), 0.025, 0.023, 'bracoT' + e, 0.03)
    m.ball((s * 0.15, 0.635, -0.622), (0.033, 0.048, 0.043), 'canelaT' + e, 0.02)
    m.cone((s * 0.15, 0.61, -0.612), (s * 0.15, 0.17, -0.556), 0.0315, 0.0255, 'canelaT' + e, 0.018)
    m.ball((s * 0.15, 0.145, -0.553), (0.034, 0.036, 0.038), 'cascoT' + e, 0.016)
    m.cone((s * 0.15, 0.135, -0.55), (s * 0.15, 0.07, -0.515), 0.03, 0.032, 'cascoT' + e, 0.012)
m.cone((0, 1.37, -0.62), (0, 1.29, -0.74), 0.05, 0.03, 'cauda', 0.05)

claro = 'SnowShadow'
altura = lambda p: p[:, 1] + 0.1 * np.clip(-p[:, 2], 0, 1)
m.stain('pele', claro, ragged(lambda p: 1.215 - altura(p) + 0.5 * np.clip(p[:, 2] - 0.3, 0, 1), 5, 0.17, 0.05))
m.stain('pele', sombra, ragged(lambda p: 1.055 - altura(p), 9, 0.13, 0.04))
m.stain('pele', meio, ragged(lambda p: 0.885 - altura(p), 3, 0.1, 0.05))
m.stain('pele', escuro, ragged(lambda p: 0.735 - altura(p), 4, 0.1, 0.05))
skin = m.mesh(4600 if rapido else 5600, fine=7)
pele = follow(m)


def mecha(pile, base, out, way, length, width, tone, bend=0.25, thick=0.34, tip=None, steps=4, lift=0.16):
    base, out, way = vec(*base), unit(vec(*out)), unit(vec(*way))
    side = unit(np.cross(out, way))
    points, faces = [], []
    p, d = base, unit(way + out * lift)
    for i in range(steps):
        t = i / steps
        w = width * (0.62 + 1.1 * t) if t < 0.34 else width * (1.0 - ((t - 0.34) / 0.66) ** 1.5)
        n = unit(np.cross(d, side))
        if n @ out < 0: n = -n
        points += [p - side * w * 0.5, p + n * w * thick, p + side * w * 0.5]
        p = p + d * length / steps
        d = unit(d - out * bend / steps * 1.4 + vec(0, -0.12 / steps, 0))
    points.append(p)
    for i in range(steps - 1):
        for s in range(3):
            a, b_ = i * 3 + s, i * 3 + (s + 1) % 3
            faces += [(a, b_, b_ + 3), (a, b_ + 3, a + 3)]
    last = (steps - 1) * 3
    for s in range(3): faces.append((last + s, last + (s + 1) % 3, last + 3))
    points, faces = np.array(points), np.array(faces)
    if np.cross(points[1] - points[0], points[3] - points[0]) @ (points[0] + points[1] + points[4] - points[2] * 3) < 0: faces = faces[:, ::-1]
    weight = pele(base[None])
    pile.raw(points, faces, tone, lambda q: {name: np.repeat(value, len(q)) for name, value in weight.items()}, 24)
    if tip:
        count = 3 + 6
        pile.colors[-count:] = tip
    return pile


pelos = Pile()
random = sorte.Random(8)
nuca, peitoral = vec(0, 2.08, 0.725), vec(0, 1.3, 0.25)
espinha = [vec(0, 2.05, 0.715), vec(0, 1.93, 0.645), vec(0, 1.82, 0.59), vec(0, 1.71, 0.528), vec(0, 1.6, 0.46), vec(0, 1.49, 0.38), vec(0, 1.38, 0.29), vec(0, 1.27, 0.24)]
tamanhos = [0.13, 0.17, 0.21, 0.25, 0.29, 0.32, 0.33, 0.27]
larguras = [0.05, 0.06, 0.07, 0.08, 0.09, 0.098, 0.1, 0.09]
voltas = [100, 108, 112, 116, 118, 116, 96, 62]
for layer, (tone, grow, slide) in enumerate(((sombra, 1.14, 0.5), (branco, 1.0, 0.0))):
    for i, c in enumerate(espinha):
        axis = unit(espinha[min(i + 1, 7)] - espinha[max(i - 1, 0)])
        front = unit(vec(0, 0, 1) - axis * axis[2])
        count = [7, 8, 9, 10, 11, 11, 9, 6][i]
        for k in range(count + (1 if layer == 0 else 0)):
            u = (k + (0.0 if layer == 0 else 0.5)) / count * 2 - 1
            a = math.radians(voltas[i]) * u + random.uniform(-0.05, 0.05)
            out = unit(vec(1, 0, 0) * math.sin(a) + front * math.cos(a))
            spot, n = onto(m, c - axis * 0.02 * layer, out, -0.012, 0.5)
            ahead = 0.5 + 0.5 * math.cos(a)
            way = axis * (0.72 + 0.4 * ahead) + vec(0, -0.35 * ahead, -0.5 * (1 - ahead)) + vec(0.1 * math.sin(a), 0, 0)
            way = way - n * (way @ n)
            size = tamanhos[i] * (0.62 + 0.45 * ahead) * random.uniform(0.92, 1.1) * grow
            mecha(pelos, spot, n, way, size, larguras[i] * (0.8 + 0.28 * ahead) * random.uniform(0.94, 1.08), tone, 0.34, 0.36, None, 4, 0.2 + 0.12 * ahead)
for i in range(17):
    t = i / 16
    c = mix((0, 2.06, 0.71), (0, 1.36, 0.02), t) - vec(0, 0.06 * math.sin(math.pi * t), 0)
    spot, n = onto(m, c, (0, 0.72, -0.7) if t < 0.75 else (0, 1, -0.2), -0.008, 0.4)
    for side in (-1, 0, 1):
        if side == 0 and i % 2: continue
        mecha(pelos, spot + vec(side * 0.024, -0.006 * abs(side), 0), unit(n + vec(side * 0.6, 0, 0)), vec(side * 0.22, -0.55 + 0.42 * t, -0.6), (0.21 if side else 0.24) * (1 - 0.35 * t), 0.07, branco if (i + side) % 2 else claro, 0.3, 0.38, None, 4, 0.24)
franja = [((0.075, 1.0, 0.2), (0.3, -1, 0.1), (0.1, -0.8, -0.7), 0.17, 0.075, claro), ((0.04, 0.985, 0.1), (0.1, -1, 0), (0.05, -0.6, -0.8), 0.17, 0.075, claro), ((0.085, 1.04, 0.0), (0.4, -1, 0), (0.1, -0.5, -0.85), 0.15, 0.07, claro), ((0.05, 1.05, -0.1), (0.2, -1, 0), (0.05, -0.4, -0.9), 0.14, 0.065, claro), ((0.19, 0.98, 0.2), (0.6, 0, -0.8), (0.1, -1, -0.35), 0.17, 0.07, sombra), ((0.14, 0.95, 0.19), (0, 0, -1), (0, -1, -0.35), 0.17, 0.07, sombra),
    ((0.13, 1.16, -0.6), (0.4, 0, -1), (0.05, -1, -0.32), 0.2, 0.085, branco), ((0.07, 1.12, -0.61), (0, 0, -1), (0, -1, -0.3), 0.2, 0.08, branco), ((0.17, 1.03, -0.53), (0.5, 0, -1), (0.05, -1, -0.32), 0.19, 0.08, claro), ((0.1, 1.0, -0.54), (0, 0, -1), (0, -1, -0.34), 0.19, 0.08, claro), ((0.17, 0.9, -0.55), (0.3, 0, -1), (0, -1, -0.45), 0.15, 0.06, sombra)]
for base, out, way, size, wide, tone in franja:
    for side in (-1, 1):
        flat = vec(side, 1, 1)
        mecha(pelos, vec(*base) * flat, vec(*out) * flat, vec(*way) * flat, size, wide, tone, 0.1, 0.36, None, 3, 0.1)
for s, e in lados:
    for x, z in ((0.155, 0.265), (0.15, -0.592)):
        for a in (-0.5, 0.0, 0.5): mecha(pelos, (s * x + 0.022 * a, 0.185, z + 0.004), (a, 0, -1), (a * 0.35, -1, -0.5), 0.085, 0.034, breu, 0.05, 0.4, None, 2, 0.16)
for k in range(9):
    a = math.radians(-120 + 240 * k / 8)
    out = vec(math.sin(a), 0.2, -math.cos(a) * 0.4)
    mecha(pelos, vec(0, 1.315, -0.7) + out * 0.02, vec(math.sin(a), math.cos(a) * 0.8, -0.1), vec(math.sin(a) * 0.32, -0.62 + 0.36 * math.cos(a), -0.8), 0.2, 0.066, branco if k % 2 else claro, 0.16, 0.4, None, 3, 0.1)
skin.join(pelos)

P = Place((0, 2.115, 0.755), euler(30, 0, 0), 1.0)
b = 'cabeca'
k = Massa(0.0078, 0.026)
k.on('pele', branco)
P.ball(k, (0, 0.012, 0.0), (0.074, 0.08, 0.108), b, 0.05)
P.cone(k, (0, 0.014, 0.05), (0, -0.008, 0.31), 0.068, 0.036, b, 0.055)
P.cone(k, (0, 0.046, 0.05), (0, 0.014, 0.31), 0.03, 0.022, b, 0.035)
P.ball(k, (0, -0.012, 0.345), (0.039, 0.036, 0.046), b, 0.03)
P.ball(k, (0, 0.004, 0.368), (0.033, 0.024, 0.026), b, 0.016)
P.cone(k, (0.032, 0.066, 0.125), (0.074, 0.05, 0.045), 0.015, 0.021, b, 0.02, both=True)
P.ball(k, (0.045, -0.036, 0.045), (0.034, 0.056, 0.085), b, 0.03, both=True)
P.cone(k, (0.045, -0.02, 0.12), (0.026, -0.022, 0.29), 0.022, 0.014, b, 0.03, both=True)
P.cone(k, (0.042, 0.05, -0.04), (0.055, 0.08, -0.05), 0.032, 0.03, b, 0.03, both=True)
P.ball(k, (0.066, 0.024, 0.098), (0.02, 0.02, 0.036), b, 0.012, euler(0, 30, -20), True, True)
P.ball(k, (0.03, 0.006, 0.384), (0.0095, 0.013, 0.015), b, 0.008, euler(0, 34, 0), True, True)
P.box(k, (0, -0.066, 0.26), (0.08, 0.026, 0.12), b, 0.01, None, 0.01, cut=True)
P.cone(k, (0, -0.02, -0.06), (0, -0.1, -0.12), 0.07, 0.066, b, 0.05)
place = lambda p: (p - P.o) @ P.r
k.stain('pele', claro, ragged(lambda p: place(p)[:, 2] - 0.13 - 0.9 * place(p)[:, 1], 7, 0.07, 0.014))
k.stain('pele', sombra, ragged(lambda p: place(p)[:, 2] - 0.225 - 0.7 * place(p)[:, 1], 7, 0.06, 0.013))
k.stain('pele', escuro, ragged(lambda p: place(p)[:, 2] - 0.318 - 0.3 * place(p)[:, 1], 9, 0.05, 0.008))
olho = lambda side, grow=0.0: (P.brush((0.066 * side, 0.024, 0.1), (0.03 + grow, 0.021 + grow, 0.042 + grow), euler(0, 30 * side, -20 * side)), P.stroke((0.062 * side, 0.016, 0.125), (0.044 * side, -0.004, 0.2), 0.013, 0.003), P.stroke((0.07 * side, 0.034, 0.075), (0.078 * side, 0.052, 0.025), 0.012, 0.003))
k.stain('pele', escuro, inside(*olho(1), *olho(-1)))
k.stain('pele', breu, inside(P.brush((0.031, 0.006, 0.386), (0.01, 0.013, 0.018)), P.brush((-0.031, 0.006, 0.386), (0.01, 0.013, 0.018))))
skin.join(k.mesh(1500, fine=6))
pele = follow(k)
fios = Pile()
for x, y, z, dx, dy, dz, size, wide, tone in ((0.0, 0.088, 0.02, 0, 0.32, 1, 0.12, 0.05, branco), (0.028, 0.08, 0.0, 0.25, 0.25, 1, 0.1, 0.045, claro), (0.06, -0.05, -0.02, 0.35, -0.5, -0.8, 0.15, 0.055, branco), (0.066, 0.0, -0.05, 0.45, -0.25, -0.9, 0.14, 0.055, claro), (0.045, -0.08, 0.02, 0.2, -0.75, -0.65, 0.15, 0.055, branco), (0.02, -0.075, 0.09, 0.05, -0.8, -0.6, 0.11, 0.045, branco)):
    for side in ((-1, 1) if x else (1,)):
        spot = P.p(x * side, y, z)
        out = P.d(x * side * 8, 1 if y > 0.05 else y * 6, 0)
        mecha(fios, spot, out, P.d(dx * side, dy, dz), size, wide, tone, 0.12, 0.38, None, 3, 0.1)
fios.reskin(b)
skin.join(fios)

j = Massa(0.0078, 0.03)
j.on('pele', escuro)
P.cone(j, (0.03, -0.06, 0.05), (0.013, -0.062, 0.3), 0.024, 0.0165, 'mandibula', 0.02, both=True)
P.ball(j, (0, -0.057, 0.325), (0.024, 0.0155, 0.03), 'mandibula', 0.018)
P.ball(j, (0, -0.066, 0.17), (0.03, 0.018, 0.12), 'mandibula', 0.02)
P.ball(j, (0, -0.042, 0.22), (0.018, 0.015, 0.11), 'mandibula', 0.008, None, cut=True)
j.stain('pele', claro, ragged(lambda p: 0.265 - place(p)[:, 2], 4, 0.05, 0.01))
j.stain('pele', 'CharMouth', inside(P.brush((0, -0.04, 0.22), (0.02, 0.018, 0.12))))
skin.join(j.mesh(260, fine=7))

brilho_ = Pile()
local, vista = Pile(), Pile()
for side in (-1, 1):
    e = 'E' if side < 0 else 'D'
    eye = euler(0, side * 58, 0) @ euler(0, 0, side * 20)
    c = vec(side * 0.0545, 0.024, 0.1)
    outline = [(-0.034, -0.006), (-0.016, -0.0125), (0.006, -0.0125), (0.024, -0.004), (0.036, 0.01), (0.014, 0.0125), (-0.012, 0.0085)]
    outline = [(x * -side, y) for x, y in outline]
    vista.slab(outline, 0.012, 'LumeWhite', b, eye, c + eye @ vec(0, 0, 0.0145), 0.3, 40, dome=0.004)
    base, tip = vec(side * 0.066, 0.066, -0.035), vec(side * 0.235, 0.12, -0.12)
    local.tube([base, mix(base, tip, 0.32) + (0, 0.014, 0), mix(base, tip, 0.7) + (0, 0.014, 0), tip], [0.017, 0.042, 0.034, 0.003], branco, 'orelha' + e, 8, 60, 0.34, (0, 0, 1))
    local.tube([mix(base, tip, 0.18) + (0, 0.006, 0.0105), mix(base, tip, 0.5) + (0, 0.014, 0.0155), mix(base, tip, 0.86) + (0, 0.008, 0.008)], [0.012, 0.024, 0.004], meio, 'orelha' + e, 6, 60, 0.26, (0, 0, 1))
P.put(skin, local)
P.put(brilho_, vista)


def beam(points, radii, sides=8):
    path, size = [], []
    count = len(points)
    for i in range(count - 1):
        a, b_, c, d = (vec(*points[min(max(n, 0), count - 1)]) for n in (i - 1, i, i + 1, i + 2))
        for t in (0, 1 / 3, 2 / 3):
            path.append(0.5 * (2 * b_ + (c - a) * t + (2 * a - 5 * b_ + 4 * c - d) * t * t + (3 * b_ - a - 3 * c + d) * t ** 3))
            size.append(radii[i] + (radii[i + 1] - radii[i]) * t)
    path.append(vec(*points[-1]))
    size.append(radii[-1])
    return path, size


chifre = Pile()
sobe = vec(0, 0.052, -0.112)
tronco = [(0.055, 2.145, 0.87), (0.12, 2.235, 0.83), (0.29, 2.34, 0.735), (0.475, 2.52, 0.67), (0.585, 2.77, 0.665), (0.6, 3.03, 0.725), (0.545, 3.26, 0.81), (0.5, 3.45, 0.88)]
grossura = [0.036, 0.034, 0.031, 0.029, 0.0265, 0.023, 0.016, 0.003]
galhos = [
    [(0.09, 2.2, 0.85), (0.135, 2.22, 0.99), (0.17, 2.3, 1.13), (0.17, 2.42, 1.22)],
    [(0.165, 2.265, 0.805), (0.255, 2.285, 0.93), (0.33, 2.385, 1.045), (0.35, 2.52, 1.1)],
    [(0.415, 2.45, 0.69), (0.53, 2.5, 0.8), (0.63, 2.62, 0.88), (0.665, 2.77, 0.905)],
    [(0.585, 2.77, 0.665), (0.7, 2.86, 0.7), (0.785, 3.0, 0.715), (0.81, 3.16, 0.7)],
    [(0.602, 2.96, 0.705), (0.64, 3.1, 0.62), (0.67, 3.26, 0.575), (0.665, 3.41, 0.56)],
    [(0.57, 3.17, 0.775), (0.6, 3.27, 0.87), (0.62, 3.4, 0.93), (0.605, 3.53, 0.95)],
    [(0.558, 3.22, 0.795), (0.47, 3.31, 0.77), (0.405, 3.42, 0.76), (0.365, 3.55, 0.765)],
]
finura = [0.026, 0.025, 0.024, 0.021, 0.019, 0.017, 0.016]
for flip_ in (1, -1):
    side = np.array([flip_, 1, 1])
    path, size = beam([(vec(*p) + sobe) * side for p in tronco], grossura)
    chifre.tube(path, size, lambda p: luz, 'galhada', 7, 75)
    raiz = (vec(*tronco[0]) + sobe) * side
    for n in range(9):
        a = n * math.tau / 9
        axis = unit(vec(0.42 * flip_, 1, -0.2))
        frame = facing(axis)
        chifre.sphere(raiz + frame @ vec(math.cos(a) * 0.036, math.sin(a) * 0.036, 0.004), (0.0165, 0.0165, 0.013), luz, 'galhada', frame, 4, 6)
    for galho, r in zip(galhos, finura):
        path, size = beam([(vec(*p) + sobe) * side for p in galho], [r, r * 0.82, r * 0.58, 0.002])
        chifre.tube(path, size, lambda p: luz, 'galhada', 6, 75)

pintas = []
marcas = [((0, 1.3, 0.02), 62, 0.026), ((0, 1.3, -0.1), 48, 0.03), ((0, 1.3, -0.22), 60, 0.026), ((0, 1.31, -0.34), 46, 0.032), ((0, 1.31, -0.45), 62, 0.03), ((0, 1.31, -0.55), 44, 0.026), ((0, 1.3, -0.03), 88, 0.022), ((0, 1.3, -0.16), 80, 0.026), ((0, 1.31, -0.39), 86, 0.026), ((0, 1.31, -0.5), 92, 0.024), ((0, 1.3, 0.14), 74, 0.022), ((0, 1.31, -0.6), 74, 0.02), ((0, 1.3, -0.28), 98, 0.02), ((0, 1.31, -0.45), 116, 0.02)]
for c, angle, r in marcas:
    for side in (-1, 1):
        a = math.radians(angle)
        spot, n = onto(m, c, (math.sin(a) * side, math.cos(a), 0), 0.0, 0.5)
        frame = facing(n, (0, 0.35, 1))
        bone = 'quadril' if c[2] < -0.42 else 'corpo' if c[2] < 0.05 else 'peito'
        w, h = r * 0.62, r * 1.15
        points = [spot + frame @ vec(*q) for q in ((0, h, 0.001), (w, 0, 0.0035), (0, -h, 0.001), (-w, 0, 0.0035), (0, 0, 0.008))]
        brilho_.raw(points, [(0, 4, 1), (1, 4, 2), (2, 4, 3), (3, 4, 0)][::1], luz if angle < 70 else gelo, bone)
        if np.cross(points[4] - points[0], points[1] - points[0]) @ n < 0: brilho_.faces[-4:] = brilho_.faces[-4:][:, ::-1]
        brilho_.normals[-4:] = n
testa = Pile()
for x, y, z, w, h in ((0, 0.083, 0.135, 0.0085, 0.028), (0.017, 0.089, 0.1, 0.007, 0.019), (-0.017, 0.089, 0.1, 0.007, 0.019)):
    c = P.p(x, y, z)
    spot, n = onto(k, P.p(0, 0.0, z), P.d(x * 3.0, 1, 0), 0.0, 0.3)
    frame = facing(n, P.d(0, 0, 1))
    points = [spot + frame @ vec(*q) for q in ((0, h, 0.001), (w, 0, 0.003), (0, -h, 0.001), (-w, 0, 0.003), (0, 0, 0.006))]
    testa.raw(points, [(0, 4, 1), (1, 4, 2), (2, 4, 3), (3, 4, 0)], luz, b)
    if np.cross(points[4] - points[0], points[1] - points[0]) @ n < 0: testa.faces[-4:] = testa.faces[-4:][:, ::-1]
    testa.normals[-4:] = n
brilho_.join(testa)

cascos = Pile()
for s, e in lados:
    for leg, z in (('cascoF', 0.35), ('cascoT', -0.51)):
        x = s * (0.155 if leg == 'cascoF' else 0.15)
        for u in (-1, 1):
            outline = [(-0.018 * u, -0.043), (0.014 * u, -0.045), (0.021 * u, -0.004), (0.011 * u, 0.056), (-0.012 * u, 0.05), (-0.019 * u, 0.0)]
            cascos.slab(outline, 0.082, casco, leg + e, np.stack([vec(1, 0, 0), vec(0, 0, 1), vec(0, 1, 0)], axis=1), (x + u * 0.0215, 0.041, z), 0.2)
            cascos.spike((x + u * 0.018, 0.125, z - 0.062), (x + u * 0.024, 0.085, z - 0.088), 0.0125, casco, leg + e, 5, steps=1)
        brilho_.block((x, 0.042, z + 0.012), (0.007, 0.07, 0.085), luz, leg + e, 0.002)
skin.join(cascos)

f.part('Corpo', skin)
f.part('Brilho', brilho_)
f.part('Galhada', chifre, 'galhada')
print('triangulos corpo', len(skin.faces), 'brilho', len(brilho_.faces), 'galhada', len(chifre.faces))

eco = Pile()
if not rapido:
    m.stains, k.stains = [], []
    m.voxel, k.voxel = 0.02, 0.012
    eco.join(m.mesh(1500, relax=1, fine=40))
    eco.join(k.mesh(420, relax=1, fine=40))
    eco.join(cascos)
    pele = follow(m)
    random = sorte.Random(8)
    for i, c in enumerate(espinha):
        axis = unit(espinha[min(i + 1, 7)] - espinha[max(i - 1, 0)])
        front = unit(vec(0, 0, 1) - axis * axis[2])
        count = [5, 5, 6, 6, 7, 7, 6, 5][i]
        for n_ in range(count):
            a = math.radians(voltas[i]) * ((n_ + 0.5 * (i % 2)) / max(1, count - 1) * 2 - 1)
            if abs(a) > math.radians(voltas[i]) * 1.05: continue
            out = unit(vec(1, 0, 0) * math.sin(a) + front * math.cos(a))
            spot, n = onto(m, c, out, -0.012, 0.5)
            ahead = 0.5 + 0.5 * math.cos(a)
            way = axis * (0.72 + 0.4 * ahead) + vec(0.1 * math.sin(a), -0.35 * ahead, -0.5 * (1 - ahead))
            mecha(eco, spot, n, way - n * (way @ n), tamanhos[i] * (0.62 + 0.45 * ahead) * 1.06, larguras[i] * 1.3, branco, 0.34, 0.36, None, 3, 0.24)
    for flip_ in (1, -1):
        side = np.array([flip_, 1, 1])
        for galho, r, sides in [(tronco, grossura, 5)] + [(galho, [r, r * 0.82, r * 0.58, 0.002], 4) for galho, r in zip(galhos, finura)]:
            path, size = beam([(vec(*p) + sobe) * side for p in galho], r)
            eco.tube(path[::3] if path[-1] is path[::3][-1] else path[::3] + [path[-1]], size[::3] if len(size) % 3 == 1 else size[::3] + [size[-1]], branco, 'galhada', sides, 80)
    eco.colors[:] = 'LumeWhite'
    print('triangulos eco', len(eco.faces))

pontas = [vec(*g[-1]) for g in galhos]
arco = [vec(*q) for q in (galhos[0][-1], galhos[1][-1], galhos[2][-1], galhos[3][-1], (0.76, 3.44, 0.84), galhos[5][-1])]
haste, _ = beam([vec(*q) for q in tronco], grossura)
fora, _ = beam(arco, [0.0] * len(arco))
veus = {}
for i in range(10):
    t = i / 9
    a = haste[int(round((0.06 + 0.9 * t) * (len(haste) - 1)))] + sobe
    o = fora[int(round(t * (len(fora) - 1)))] + sobe
    veus['VeuPalma%d' % i] = (a, a + (o - a) * 1.32)
    back = haste[int(round((0.02 + 0.96 * t) * (len(haste) - 1)))] + sobe
    reach = 0.34 + 0.34 * math.sin(math.pi * min(1.0, 0.15 + t * 0.9))
    veus['VeuCauda%d' % i] = (back, back + vec(0.1 * math.sin(math.pi * t), 0.62 + 0.25 * t, -0.62 + 0.3 * t) * reach * 1.25)
for i in range(8):
    t = i / 7
    c = mix((0, 2.14, 0.68), (0, 1.5, 0.05), t) - vec(0, 0.05 * math.sin(math.pi * t), 0)
    veus['VeuCrina%d' % i] = (c, c + vec(0, 0.2, -0.16) * (0.6 + 0.6 * math.sin(math.pi * t)))


def exporta():
    for group in (bpy.data.objects, bpy.data.meshes):
        for item in list(group): group.remove(item)
    f.bones = {name: (pivot * escala, parent) for name, (pivot, parent) in f.bones.items()}
    f.part('Eco', eco)
    for _, pile, _ in f.parts: pile.points = pile.points * escala
    made = f.build()
    for name, ends in veus.items():
        for tail, q in zip('BT', ends):
            empty = bpy.data.objects.new(name + tail, None)
            empty.location = (-q[0] * escala, -q[2] * escala, q[1] * escala)
            bpy.context.scene.collection.objects.link(empty)
            made.append(empty)
    bpy.context.view_layer.update()
    export('CHEFOES/' + f.name, made)


if __name__ == '__main__':
    if '-foto' in sys.argv:
        solto = Pose((0, 0, 0))
        gente = Pile().tube([(-0.95, 0.01, 0.7), (-0.95, 0.34, 0.7)], [0.05, 0.05], 'ClothRed', 'x', 8)
        for n, a in enumerate((32, 90, 0, 205)):
            d = unit(vec(math.sin(math.radians(a)), 0.16, math.cos(math.radians(a))))
            scene_shot(shots + 'cervo_boreal_corpo%d.png' % n, [f.posed(solto) + [('pessoa', gente)]], vec(0, 1.72, 0.05) + d * 11.5, (0, 1.72, 0.05), 105, (900, 900), 'neve')
        scene_shot(shots + 'cervo_boreal_cara0.png', [f.posed(solto)], (1.1, 2.2, 2.0), (0, 2.06, 0.8), 105, (900, 900), 'estudio')
        scene_shot(shots + 'cervo_boreal_cara1.png', [f.posed(solto)], (2.3, 2.0, 0.75), (0, 2.0, 0.6), 80, (900, 900), 'estudio')
        if len(eco.faces):
            corpo = f.parts
            f.parts = [('Eco', eco, None)]
            scene_shot(shots + 'cervo_boreal_eco.png', [f.posed(solto)], (5, 2.4, 8), (0, 1.72, 0.05), 85, (900, 900), 'estudio')
            f.parts = corpo
    if not rapido: exporta()
