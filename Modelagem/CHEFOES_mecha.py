from CHEFOES_escultor import *

b = Boss('mecha_bandido')
rng = random.Random(77)
yellow, gray, dark, chrome, rust, red = 'MechaYellow', 'MechaGray', 'MetalDark', 'MetalPlate', 'Rust', 'ClothRed'


def clip(points, axis, limit, keepLess):
    out = []
    for i, p in enumerate(points):
        q = points[(i + 1) % len(points)]
        a, c = p[axis] - limit, q[axis] - limit
        inside, next_ = (a <= 0, c <= 0) if keepLess else (a >= 0, c >= 0)
        if inside: out.append(p)
        if inside != next_: out.append(tuple(p[k] + (q[k] - p[k]) * a / (a - c) for k in range(2)))
    return out


def hazard(geo, matrix, w, h, n=6, slope=0.8, colors=('Hazard', 'Black'), thick=0.05):
    step = (w + h * slope) / n
    for i in range(n):
        x = -w / 2 - h * slope + i * step
        poly = [(x, -h / 2), (x + step, -h / 2), (x + step + h * slope, h / 2), (x + h * slope, h / 2)]
        for axis, limit, less in ((0, w / 2, True), (0, -w / 2, False)): poly = clip(poly, axis, limit, less) if poly else poly
        if len(poly) < 3: continue
        front = [matrix @ Vector((p[0], p[1], thick)) for p in poly]
        rear = [matrix @ Vector((p[0], p[1], 0)) for p in poly]
        geo.loft([rear, front], colors[i % 2], 5)


def panel(p, n, up=(0, 1, 0)): return Matrix.Translation(vec(p)) @ aim(n, up)


def bolts(geo, matrix, w, h, r=0.07, color=chrome, inset=0.14):
    normal = (matrix.to_3x3() @ Vector((0, 0, 1)))
    for x in (-1, 1):
        for y in (-1, 1): geo.rivet(matrix @ Vector((x * (w / 2 - inset), y * (h / 2 - inset), 0.02)), normal, r, color)


def sheetPlate(geo, matrix, w, h, color, thick=0.12, bolt=True):
    geo.box((0, 0, thick / 2), (w, h, thick), color, bevel=0.035, matrix=matrix)
    if bolt: bolts(geo, matrix @ Matrix.Translation((0, 0, thick)), w, h)


def piston(geo, a, c, r, split=0.55):
    a, c = vec(a), vec(c)
    geo.rod(a, a.lerp(c, split), r, r, dark, 8, 0.03)
    geo.gloss.rod(a.lerp(c, split * 0.9), c, r * 0.55, r * 0.55, chrome, 7) if isinstance(geo, Part) else geo.rod(a.lerp(c, split * 0.9), c, r * 0.55, r * 0.55, chrome, 7)
    for p in (a, c): geo.ball(p, r * 1.15, gray, detail=1, crease=30)


def hub(geo, p, axis, r, width, color=dark, cap=chrome):
    p, axis = vec(p), vec(axis).normalized()
    geo.rod(p - axis * width / 2, p + axis * width / 2, r, r, color, 14, 0.08, 30)
    for s in (-1, 1):
        geo.rod(p + axis * s * width / 2, p + axis * s * (width / 2 + 0.08), r * 0.62, r * 0.55, cap, 8, 0, 20)
        for k in range(6):
            a = k * math.pi / 3
            off = aim(axis) @ Vector((math.cos(a), math.sin(a), 0)) * r * 0.8
            geo.rivet(p + off + axis * s * width / 2, axis * s, r * 0.09 + 0.02, cap)


def tire(geo, p, axis, r, width):
    p, axis = vec(p), vec(axis).normalized()
    frame = Matrix.Translation(p) @ aim(axis) @ Matrix.Rotation(math.radians(90), 4, 'X')
    geo.lathe([(r * 0.55, -width * 0.5), (r * 0.9, -width * 0.52), (r, -width * 0.36), (r, width * 0.36), (r * 0.9, width * 0.52), (r * 0.55, width * 0.5)], 'Rubber', 18, 35, frame)
    for k in range(18):
        a = k * math.pi / 9
        for s in (-1, 1): geo.box((math.cos(a) * r, s * width * 0.24, math.sin(a) * r), (0.12, width * 0.34, r * 0.17), 'ClothBlack', (0, -math.degrees(a), 0), 0.02, matrix=frame)
    geo.lathe([(r * 0.56, -width * 0.4), (r * 0.5, width * 0.3), (r * 0.2, width * 0.36), (r * 0.16, width * 0.62), (0.0, width * 0.64)], lambda i, k: rust if i == 0 else gray if i < 3 else chrome, 10, 25, frame)
    for k in range(5):
        a = k * 2 * math.pi / 5
        geo.rivet(frame @ Vector((math.cos(a) * r * 0.36, width * 0.33, math.sin(a) * r * 0.36)), axis, 0.08, chrome)


pelvis = b.part('Pelvis', None, (0, 6.35, 0), local=True)
pelvis.box((0, 0.1, 0), (2.9, 1.25, 2.2), gray, bevel=0.18)
pelvis.box((0, 0.55, 0), (2.2, 0.55, 2.5), dark, bevel=0.12)
hub(pelvis, (0, -0.3, 0), (1, 0, 0), 0.62, 2.5)
pelvis.box((0, -0.25, 1.12), (2.5, 1.0, 0.3), yellow, (8, 0, 0), 0.1)
hazard(pelvis, panel((0, -0.42, 1.31), (0, -0.14, 1)), 2.3, 0.46, 8)
bolts(pelvis, panel((0, -0.22, 1.29), (0, -0.14, 1)), 2.5, 0.95)
pelvis.box((0, -0.15, -1.15), (2.2, 0.9, 0.3), rust, (-6, 0, 0), 0.08)
correntes = b.part('Correntes', 'Pelvis', (0, -0.7, 1.25))
for x in (-0.7, 0, 0.7):
    for i in range(3): correntes.ring((x, -0.85 - i * 0.3 - 0.1 * (x == 0), 1.25), (1, 0, 0) if i % 2 else (0, 0, 1), (0.11, 0.18), 0.045, dark, 8, 4)
for side in (-1, 1): piston(pelvis, (side * 1.25, 0.5, -0.8), (side * 1.55, -0.55, -1.0), 0.17)

thigh = b.part('CoxaE', 'Pelvis', (-1.75, -0.3, 0), local=True)
thigh.ball((0, 0, 0), 0.72, dark, detail=2, crease=30)
thigh.box((0, -1.25, 0.12), (1.3, 2.0, 1.35), yellow, (-7, 0, 0), 0.18, taper=(1.12, 1.1))
thigh.box((0, -1.3, 0.12), (1.5, 1.1, 1.1), gray, (-7, 0, 0), 0.12)
sheetPlate(thigh, panel((0, -1.15, 0.86), (0, -0.12, 1)), 1.15, 1.6, yellow)
hazard(thigh, panel((0, -1.62, 0.95), (0, -0.12, 1)), 0.95, 0.36, 4)
hub(thigh, (0, -2.9, 0.35), (1, 0, 0), 0.56, 1.25)
for x in (-0.72, 0.72): piston(thigh, (x, -0.35, -0.45), (x, -2.5, -0.1), 0.16)
thigh.box((0, -2.2, 0.28), (0.95, 0.9, 0.9), dark, (-7, 0, 0), 0.1)
sheetPlate(thigh, panel((0.79, -1.3, 0.15), (1, 0, 0)), 0.75, 0.8, rust, 0.07)

shin = b.part('CanelaE', 'CoxaE', (0, -2.9, 0.35), local=True)
shin.box((0, -1.3, -0.12), (1.15, 2.3, 1.05), gray, (6, 0, 0), 0.14)
shin.box((0, 0.05, 0.62), (1.3, 1.0, 0.45), yellow, (-14, 0, 0), 0.14, taper=(0.7, 0.9))
shin.gloss.cone((0, 0.22, 0.78), (0, 0.35, 1), 0.24, 0.85, chrome, 6, 20)
shin.box((0, -1.45, 0.45), (1.55, 1.9, 0.5), yellow, (7, 0, 0), 0.16, taper=(0.78, 1))
sheetPlate(shin, panel((0, -1.4, 0.72), (0, 0.12, 1)), 0.95, 0.95, gray, 0.08)
hazard(shin, panel((0, -2.18, 0.64), (0, 0.12, 1)), 1.45, 0.34, 6)
for x in (-0.36, 0.36): piston(shin, (x, -0.25, -0.6), (x, -2.45, -0.72), 0.17)
for x in (-0.66, 0.66): shin.tube([(x, -0.35, 0.1), (x * 1.18, -1.2, -0.1), (x, -2.3, -0.1)], [0.07, 0.07, 0.07], red if x > 0 else 'Rubber', 5, 8, 60)
hub(shin, (0, -2.9, -0.3), (1, 0, 0), 0.42, 1.15)

foot = b.part('PeE', 'CanelaE', (0, -2.9, -0.3), local=True)
foot.box((0, 0.02, 0.25), (1.5, 0.5, 1.7), gray, bevel=0.14, taper=(0.86, 0.8))
foot.box((0, -0.18, 0.55), (1.95, 0.3, 2.5), dark, bevel=0.08)
for i in range(5): foot.box((0, -0.27, -0.45 + i * 0.5), (2.02, 0.12, 0.22), 'Rubber', bevel=0.03)
for k in (-1, 0, 1):
    foot.box((k * 0.64, 0.0, 1.85), (0.56, 0.44, 0.85), yellow, (0, k * 7, 0), 0.1, taper=(0.86, 0.84))
    foot.gloss.box((k * 0.68, -0.08, 2.36), (0.42, 0.28, 0.42), chrome, (12, k * 7, 0), 0.07)
foot.box((0, 0.0, -0.85), (1.1, 0.42, 0.72), yellow, bevel=0.1)
foot.gloss.box((0, -0.1, -1.24), (0.5, 0.24, 0.3), chrome, bevel=0.06)
piston(foot, (-0.5, 0.1, 0.95), (-0.4, 0.62, 0.2), 0.11)
piston(foot, (0.5, 0.1, 0.95), (0.4, 0.62, 0.2), 0.11)

torso = b.part('Torso', 'Pelvis', (0, 0.7, 0), local=True)
torso.box((0, 1.4, 0), (5.0, 2.35, 4.0), yellow, bevel=0.3, segments=2)
torso.box((0, 0.25, 0), (3.8, 0.55, 3.2), dark, bevel=0.12)
torso.box((0, 2.68, 0.15), (5.25, 0.28, 4.25), gray, bevel=0.08)
torso.box((0, 1.35, 2.02), (3.3, 1.5, 0.3), dark, bevel=0.1)
torso.box((0, 1.35, 2.12), (2.75, 1.05, 0.2), 'Black', bevel=0.02)
for i in range(9): torso.gloss.box((-1.2 + i * 0.3, 1.35, 2.22), (0.1, 1.05, 0.12), chrome, bevel=0.03)
for row, (y, d) in enumerate(((1.98, -1), (0.72, 1))):
    for i in range(9):
        x = -1.28 + i * 0.32
        torso.slab([(x - 0.16, y, 2.36), (x + 0.16, y, 2.36), (x, y + d * 0.42, 2.38)], (0, 0, 1), 0.08, 'CharTeeth', 0.02, 0)
torso.box((0, 2.12, 2.24), (3.2, 0.22, 0.34), red, bevel=0.05)
torso.box((0, 0.58, 2.24), (3.2, 0.22, 0.34), red, bevel=0.05)
for side in (-1, 1):
    torso.box((side * 1.6, 1.35, 2.24), (0.22, 1.75, 0.34), red, bevel=0.05)
    eye = Vector((side * 2.12, 1.72, 2.02))
    torso.gloss.lathe([(0.4, -0.1), (0.46, 0.14), (0.42, 0.26), (0.34, 0.2)], chrome, 14, 30, panel(eye, (0, 0, 1)) @ Matrix.Rotation(math.radians(90), 4, 'X'))
    torso.box(eye + Vector((0, 0.42, 0.24)), (0.98, 0.22, 0.5), gray, (-10, 0, side * 16), 0.05)
    torso.box((side * 2.12, 0.92, 2.06), (0.55, 0.32, 0.2), 'ClothOrange', bevel=0.05)
torso.box((0, 0.12, 2.18), (5.5, 0.46, 0.55), gray, bevel=0.12)
hazard(torso, panel((0, 0.12, 2.46), (0, 0, 1)), 5.2, 0.34, 18)
for x in (-2.3, -1.4, 1.4, 2.3): torso.gloss.cone((x, 0.12, 2.42), (x * 0.06, 0, 1), 0.17, 0.75, chrome, 6, 20)
torso.gloss.ring((0, -0.12, 2.5), (1, 0, 0), 0.2, 0.06, chrome, 10, 5)

for side in (-1, 1):
    frame = panel((side * 2.5, 1.4, 0.1), (side, 0, 0))
    sheetPlate(torso, frame @ Matrix.Translation((0, 0.0, 0)), 3.0, 1.75, gray, 0.14)
    for i in range(4): torso.box((side * 2.68, 1.95 - i * 0.32, -0.95), (0.08, 0.14, 0.95), 'Black', bevel=0.02)
    if side < 0: torso.put(skull(), panel((side * 2.62, 0.85, 0.75), (side, 0, 0)) @ place(s=(1.05, 1.05, 0.35)))
    else:
        for roll in (45, -45): torso.box((side * 2.68, 1.45, 0.75), (0.07, 1.35, 0.26), red, (roll, 0, 0), 0.02)
    sheetPlate(torso, panel((side * 1.9, 2.05, -1.98), (0, 0, -1)), 0.95, 0.85, rust, 0.08)
    for z in (1.85, -0.35): torso.tube([(side * 2.32, 2.75, z), (side * 2.36, 3.5, z), (side * 2.2, 4.55, z - 0.05)], [0.13, 0.13, 0.13], gray, 8, 0, 60)
    torso.tube([(side * 2.2, 4.58, 1.9), (side * 2.2, 4.62, 0.7), (side * 2.2, 4.6, -0.45)], [0.13, 0.13, 0.13], gray, 8, 0, 60)
    torso.tube([(side * 2.34, 3.35, 1.85), (side * 2.36, 3.35, -0.35)], [0.09, 0.09], red, 7)
    torso.rod((side * 1.5, 3.2, -1.9), (side * 1.62, 5.4, -2.25), 0.3, 0.27, dark, 10, 0.03)
    torso.gloss.rod((side * 1.52, 3.7, -1.98), (side * 1.58, 4.7, -2.14), 0.37, 0.37, chrome, 10, 0.04)
    torso.lathe([(0.28, 0), (0.42, 0.25), (0.46, 0.62), (0.36, 0.62), (0.3, 0.3)], rust, 10, 35, Matrix.Translation((side * 1.62, 5.35, -2.24)) @ turn((-9, 0, side * -3)))
    for k in range(3): torso.gloss.cone((side * 2.45, 2.85, 1.55 - k * 0.85), (side, 0.55, 0), 0.16, 0.72, chrome, 6, 20)
torso.tube([(-2.2, 4.6, 1.88), (0, 4.76, 1.95), (2.2, 4.6, 1.88)], [0.13, 0.13, 0.13], gray, 8, 0, 60)
torso.box((0, 4.36, -0.95), (4.5, 0.16, 1.15), yellow, bevel=0.06)
hazard(torso, panel((0, 4.36, -0.37), (0, 0.0, 1)), 4.3, 0.2, 16)
sheetPlate(torso, panel((-1.3, 4.44, -0.95), (0, 1, 0), (0, 0, 1)), 1.3, 0.8, rust, 0.06)
torso.box((0, 3.45, -1.15), (4.8, 1.35, 1.35), yellow, bevel=0.2)
torso.box((0, 3.5, -0.42), (2.0, 1.3, 0.24), 'Leather', bevel=0.1)
torso.box((0, 2.8, 1.7), (2.9, 0.3, 0.55), gray, (-24, 0, 0), 0.08)
for x in (-0.85, 0.0, 0.85): torso.gloss.lathe([(0.16, 0), (0.18, 0.06), (0.12, 0.08)], chrome, 10, 30, panel((x, 2.97, 1.6), (0, 0.9, -0.45)) @ Matrix.Rotation(math.radians(90), 4, 'X'))
for bank in (-1, 1):
    torso.box((bank * 0.62, 4.35, -1.55), (0.62, 0.42, 1.3), dark, (0, 0, bank * -24), 0.08)
    for k in range(3): torso.gloss.tube([(bank * 0.8, 4.4, -2.0 + k * 0.42), (bank * 1.12, 4.62, -2.0 + k * 0.42), (bank * 1.38, 4.3, -2.05 + k * 0.3)], [0.1, 0.1, 0.1], chrome, 7, 7, 60)
torso.gloss.box((0, 4.72, -1.45), (0.72, 0.42, 0.9), chrome, bevel=0.12)
torso.box((0, 5.02, -1.2), (0.92, 0.42, 0.85), red, (-8, 0, 0), 0.12, taper=(0.86, 0.9))
torso.box((0, 5.02, -0.76), (0.7, 0.26, 0.05), 'Black', (-8, 0, 0), 0)
drum = Matrix.Translation((-1.75, 3.6, -2.35)) @ turn((0, 0, 90))
torso.lathe([(0.5, -0.62), (0.56, -0.56), (0.56, -0.2), (0.6, -0.16), (0.6, -0.08), (0.56, -0.04), (0.56, 0.5), (0.5, 0.62)], 'PaintGreen', 14, 30, drum)
torso.rod((1.5, 1.0, -2.45), (1.5, 2.6, -2.45), 0.42, 0.42, 'HullRed', 12, 0.08)
torso.tube([(1.5, 2.6, -2.45), (1.3, 3.1, -2.6), (0.9, 3.4, -1.9)], [0.08, 0.08, 0.08], 'Rubber', 6, 8, 60)
torso.tube([(2.05, 4.5, -1.35), (2.2, 5.9, -1.5), (2.42, 7.2, -1.8)], [0.06, 0.05, 0.03], dark, 5, 7, 60)
flagGrid = [[Vector((2.24 + 0.05 * v - 0.08 * math.sin(u * 5), 7.05 - 0.95 * v - 0.1 * u, -1.75 - 1.75 * u + 0.05 * v)) for u in np.linspace(0, 1, 8)] for v in np.linspace(0, 1, 4)]
cloths = banner(b, 'Bandeira', 'Torso', flagGrid, (0, 2, 5, 7), red, 0.05, lambda p: Vector((1, 0, 0)))
for s in (-1, 1): cloths[1].put(skull(False), panel((2.24 + s * 0.06, 6.3, -2.62), (s, 0, 0)) @ place(s=(0.52, 0.52, 0.16)))

luzes = b.part('Luzes', 'Torso', (0, 0, 0), local=True)
for side in (-1, 1):
    luzes.ball((side * 2.12, 1.72, 2.2), (0.34, 0.34, 0.14), 'Flash', detail=2)
    luzes.box((side * 2.12, 0.92, 2.17), (0.42, 0.2, 0.05), 'Ember', bevel=0.02)
for x in (-1.5, -0.5, 0.5, 1.5):
    torso.box((x, 5.0 - 0.05 * abs(x), 1.86), (0.5, 0.36, 0.34), dark, bevel=0.06)
    luzes.ball((x, 5.0 - 0.05 * abs(x), 2.02), (0.18, 0.14, 0.08), 'Flash', detail=1)
luzes.ball((2.42, 7.24, -1.8), 0.13, 'Red', detail=1)
for k, x in enumerate((-0.85, 0.0, 0.85)): luzes.ball((x, 3.03, 1.57), (0.09, 0.05, 0.09), ('Red', 'Neon', 'Xp')[k] if k != 1 else 'Poison', detail=1)

furia = b.part('Furia', 'Torso', (0, 0, 0), local=True)
for side in (-1, 1):
    for i in range(4): furia.box((side * 2.71, 1.95 - i * 0.32, -0.95), (0.06, 0.1, 0.85), 'Fire', bevel=0.02)
    base = Vector((side * 1.66, 5.85, -2.36))
    furia.tube([base, base + Vector((side * 0.06, 0.65, -0.12)), base + Vector((side * -0.08, 1.35, -0.3))], [0.28, 0.3, 0.0], lambda t, k: 'Fire' if t < 0.5 else 'Ember', 7, 7, 50)
    furia.ball((side * 2.12, 1.72, 2.26), (0.38, 0.38, 0.14), 'Red', detail=2)
    furia.lathe([(0.2, 0), (0.24, 0.1), (0.2, 0.34), (0.0, 0.42)], 'Red', 10, 40, Matrix.Translation((side * 1.9, 4.44, -0.75)))
furia.box((0, 1.35, 2.2), (2.6, 0.9, 0.06), 'Ember', bevel=0)
for k in range(3): furia.box((0, 4.3 + 0.0 * k, -2.0 + k * 0.42), (0.34, 0.12, 0.2), 'Fire', bevel=0.02)

pilot = b.part('Piloto', 'Torso', (0, 2.75, 0.9), local=True)
s = Sdf(0.075)
s.ball((0, 0.05, 0), (0.62, 0.62, 0.42))
s.ball((0, -0.35, 0.05), (0.66, 0.42, 0.5), k=0.2)
s.cap((0.5, 0.35, 0), (0.62, -0.08, 0.42), 0.21, 0.17, k=0.12, sym=True)
s.cap((0.62, -0.08, 0.42), (0.52, -0.18, 0.82), 0.17, 0.14, k=0.06, sym=True)
pilot.sculpt(s, 560, 'ClothBrown', [(lambda p: np.abs(p[:, 1] + 0.02 - 0.25 * np.abs(p[:, 0])) - 0.07 + np.where(p[:, 2] < 0.05, 3, 0), 'ClothKhaki'), (lambda p: 0.66 - p[:, 2], 'CharLeatherDark')], 60, True)
belt = [Vector((-0.42 + 0.84 * t, 0.42 - 0.85 * t, 0.36 + 0.14 * math.sin(math.pi * t))) for t in np.linspace(0, 1, 9)]
pilot.ribbon(belt, 0.17, 'Leather', (0, 0.1, 1), 0.06)
for p in belt[1:-1]: pilot.gloss.rod(p + Vector((0, 0.1, 0.05)), p + Vector((0, -0.1, 0.05)), 0.045, 0.045, 'Brass', 6)
face = Sdf(0.055)
face.ball((0, 0.92, 0), (0.4, 0.46, 0.4))
face.ball((0, 0.86, 0.38), (0.1, 0.13, 0.12), k=0.08)
face.ball((0.4, 0.9, -0.02), (0.07, 0.12, 0.09), k=0.04, sym=True)
pilot.sculpt(face, 420, 'SkinDark', [(lambda p: 1.18 - p[:, 1] - 0.15 * p[:, 2], 'BarkDark')], 60, True)
scarf = Sdf(0.055)
scarf.ball((0, 0.7, 0.04), (0.44, 0.27, 0.43))
scarf.cap((0, 0.55, 0.3), (0, 0.18, 0.44), 0.24, 0.05, k=0.12)
pilot.sculpt(scarf, 260, red, [(lambda p: np.sin(p[:, 0] * 16) * np.sin(p[:, 1] * 16) * -1 + 0.62, 'ClothWhite')], 60, True)
pilot.tube([(0.2, 0.62, -0.38), (0.45, 0.5, -0.62), (0.52, 0.22, -0.82)], [0.09, 0.12, 0.02], red, 5, 6, 50, 0.4)
for side in (-1, 1):
    pilot.gloss.ring((side * 0.16, 1.02, 0.36), (side * 0.18, 0, 1), 0.13, 0.045, 'Brass', 12, 5)
    pilot.gloss.ball((side * 0.16, 1.02, 0.35), (0.12, 0.12, 0.05), 'Xp', (0, side * 10, 0), 1)
    pilot.rod((side * 0.52, -0.62, 0.9), (side * 0.52, -0.12, 0.8), 0.05, 0.05, dark, 6)
    pilot.ball((side * 0.52, -0.06, 0.79), 0.1, red, detail=1)
pilot.ribbon([Vector((math.sin(a) * 0.43, 1.04, math.cos(a) * 0.43)) for a in np.linspace(0.5, 2 * math.pi - 0.5, 13)], 0.1, 'Leather', lambda p: (p.x, 0, p.z), 0.04)
hat = Geo()
grid = []
for r in range(5):
    t = r / 4
    line = []
    for c in range(25):
        a = c * 2 * math.pi / 24
        rad = 0.4 + 0.62 * t
        line.append(Vector((math.sin(a) * rad * 1.02, 1.3 + 0.36 * t * t * abs(math.sin(a)) ** 1.6 - 0.12 * t * t * abs(math.cos(a)), math.cos(a) * rad)))
    grid.append(line)
cloth(hat, grid, lambda t, u, r, c: 'CharLeatherDark' if r == 3 else 'Leather', 0.055, 50, lambda p: Vector((0, 1, 0)))
crown = Sdf(0.055)
crown.ball((0, 1.42, 0), (0.45, 0.45, 0.47))
crown.ball((0, 1.68, 0), (0.36, 0.2, 0.4), k=0.15)
crown.cap((0, 1.98, -0.4), (0, 1.94, 0.4), 0.13, op='-', k=0.12)
crown.cut((0, 1.29, 0), (0, -1, 0))
hat.sculpt(crown, 320, 'Leather', [(lambda p: np.abs(p[:, 1] - 1.39) - 0.07, red)], 60, True)
hat.fang((0.42, 1.42, 0.12), (0.35, 1, -0.5), 0.09, 0.75, 'CharTeeth', (0, 0, -0.2), 5, red)
pilot.put(hat, place((0, 0, 0), (-4, 0, 3)))
for geo in [pilot] + list(pilot.extra.values()): geo.v = [Vector((p.x * 1.32, (p.y + 0.3) * 1.32 - 0.3, p.z * 1.32)) for p in geo.v]

gun = b.part('BracoArma', 'Torso', (-3.2, 3.0, 0.2), local=True)
hub(gun, (0.1, 0, 0), (1, 0, 0), 0.62, 0.9)
tire(gun, (-0.42, 0.12, 0), (-1, 0, 0), 1.12, 0.72)
for k in range(5):
    a = -0.9 + k * 0.45
    gun.gloss.cone((-0.42, 0.12 + math.cos(a) * 1.08, math.sin(a) * 1.08), (0, math.cos(a), math.sin(a)), 0.17, 0.7, chrome, 6, 20)
gun.box((-0.2, -0.95, 0.35), (0.95, 1.7, 1.0), yellow, (-22, 0, 0), 0.14)
piston(gun, (-0.75, -0.4, -0.3), (-0.72, -1.75, 0.75), 0.15)
gun.rod((-0.2, -2.0, 0.35), (-0.2, -2.0, 2.35), 0.86, 0.86, gray, 14, 0.12)
gun.rod((-0.2, -2.0, 2.35), (-0.2, -2.0, 2.95), 0.86, 0.68, yellow, 14, 0.05)
gun.gloss.rod((-0.2, -2.0, 2.95), (-0.2, -2.0, 3.35), 0.6, 0.6, dark, 14, 0.05)
gun.gloss.rod((-0.2, -2.0, 0.0), (-0.2, -2.0, 0.4), 0.55, 0.72, chrome, 12, 0.05)
hazard(gun, panel((-1.02, -1.95, 1.35), (-1, 0.02, 0)), 1.6, 0.5, 6)
gun.box((-0.2, -1.0, 1.55), (0.62, 0.3, 1.5), dark, bevel=0.08)
gun.box((-0.2, -0.78, 1.0), (0.2, 0.3, 0.3), dark, bevel=0.04)
gun.box((0.3, -3.05, 1.2), (1.0, 1.1, 1.35), 'ClothOlive', bevel=0.12)
bolts(gun, panel((0.3, -3.05, 1.89), (0, 0, 1)), 1.0, 1.1)
chain = [Vector((-0.2, -3.0, 1.7)), Vector((-0.75, -3.35, 1.75)), Vector((-1.35, -2.9, 1.75)), Vector((-1.2, -2.2, 1.72)), Vector((-0.9, -1.8, 1.7))]
for i, p in enumerate(curve(chain, 15)):
    q = curve(chain, 15)[min(14, i + 1)]
    gun.gloss.rod(p + Vector((0, 0, -0.26)), p + Vector((0, 0, 0.2)), 0.085, 0.085, 'Brass', 6)
    gun.gloss.cone(p + Vector((0, 0, 0.2)), (0, 0, 1), 0.075, 0.18, 'Rust', 6)
    gun.box(p.lerp(q, 0.5), (0.14, 0.07, 0.2), dark, bevel=0.02)

barrels = b.part('Canos', 'BracoArma', (-0.2, -2.0, 3.4), local=True)
for k in range(6):
    a = k * math.pi / 3
    off = Vector((math.cos(a) * 0.38, math.sin(a) * 0.38, 0))
    barrels.gloss.rod(off + Vector((0, 0, -0.1)), off + Vector((0, 0, 3.2)), 0.135, 0.12, dark, 8)
    barrels.rod(off + Vector((0, 0, 2.95)), off + Vector((0, 0, 3.22)), 0.165, 0.165, gray, 8, 0.02)
    barrels.ball(off + Vector((0, 0, 3.225)), (0.09, 0.09, 0.012), 'Black', detail=1)
for z, w, color in ((0.1, 0.3, gray), (1.5, 0.16, rust), (2.6, 0.18, gray)): barrels.gloss.rod((0, 0, z), (0, 0, z + w), 0.58, 0.58, color, 14, 0.04)
barrels.gloss.rod((0, 0, 0), (0, 0, 3.05), 0.13, 0.13, chrome, 8)

grab = b.part('BracoGarra', 'Torso', (3.2, 3.0, 0.2), local=True)
hub(grab, (-0.1, 0, 0), (1, 0, 0), 0.62, 0.9)
tire(grab, (0.42, 0.12, 0), (1, 0, 0), 1.12, 0.72)
elbow, wrist = Vector((0.2, -2.2, 0.75)), Vector((0.2, -3.3, 2.0))
grab.box((0.2, -1.1, 0.35), (0.95, 2.0, 0.95), yellow, (-19, 0, 0), 0.14)
hazard(grab, panel((0.69, -1.15, 0.38), (1, 0, 0), (0, 0.94, -0.33)), 0.7, 1.5, 6, 0.6)
hub(grab, elbow, (1, 0, 0), 0.52, 1.15)
grab.box(elbow.lerp(wrist, 0.5), (0.82, 0.82, 1.35), gray, (42, 0, 0), 0.12)
for x in (-0.4, 0.8): piston(grab, (x, -1.0, 0.8), (x, -2.75, 1.75), 0.14)
hub(grab, wrist, Vector((0, -0.66, 0.75)), 0.6, 0.4)
axis = Vector((0, -0.66, 0.75)).normalized()
frame = Matrix.Translation(wrist + axis * 0.2) @ aim(axis)
for k in range(4):
    turn_ = frame @ Matrix.Rotation(k * math.pi / 2 + math.pi / 4, 4, 'Z')
    outline = [(0.42, 0.0), (0.98, 0.28), (1.2, 0.85), (1.08, 1.35), (0.86, 1.0), (0.68, 0.55), (0.32, 0.32)]
    grab.slab([turn_ @ Vector((x, 0, z)) for x, z in outline], turn_.to_3x3() @ Vector((0, 1, 0)), 0.42, yellow, 0.06)
    tip = [(1.22, 0.82), (1.12, 1.4), (0.62, 1.95), (0.34, 2.05), (0.72, 1.55), (0.84, 1.02)]
    grab.gloss.slab([turn_ @ Vector((x, 0, z)) for x, z in tip], turn_.to_3x3() @ Vector((0, 1, 0)), 0.34, chrome, 0.07)
    grab.rod(turn_ @ Vector((0.7, -0.27, 0.3)), turn_ @ Vector((0.7, 0.27, 0.3)), 0.12, 0.12, dark, 8)
    piston(grab, turn_ @ Vector((0.2, 0, 0.25)), turn_ @ Vector((0.74, 0, 0.92)), 0.08)

pod = b.part('Lancador', 'Torso', (1.4, 4.55, -0.6), local=True)
pod.box((0, 0.76, 0), (2.4, 1.36, 2.6), yellow, bevel=0.14)
pod.box((0, 1.46, 0), (2.42, 0.14, 2.62), gray, bevel=0.04)
pod.rod((-0.7, -0.05, 0), (0.7, -0.05, 0), 0.24, 0.24, dark, 10, 0.03)
pod.box((0, 0.0, 0), (0.9, 0.3, 0.9), dark, bevel=0.06)
for side in (-1, 1): hazard(pod, panel((side * 1.21, 0.76, 0), (side, 0, 0)), 2.2, 0.55, 8)
bolts(pod, panel((0, 0.76, 1.31), (0, 0, 1)), 2.3, 1.2)
pod.put(skull(), panel((0, 0.32, 1.3), (0, 0, 1)) @ place(s=(0.85, 0.85, 0.3)))
for gx in range(2):
    for gz in range(3):
        hole = Vector((-0.52 + gx * 1.04, 1.5, -0.8 + gz * 0.8))
        pod.lathe([(0.34, 0), (0.36, 0.08), (0.27, 0.08), (0.27, 0.02)], dark, 10, 30, Matrix.Translation(hole))
        pod.box(hole + Vector((0, 0.03, 0)), (0.5, 0.02, 0.5), 'Black', bevel=0)
        pod.gloss.lathe([(0.23, -0.1), (0.22, 0.16), (0.12, 0.36), (0.0, 0.44)], lambda i, k: 'ClothWhite' if i == 0 else 'Red', 9, 60, Matrix.Translation(hole))

lid = b.part('Tampa', 'Lancador', (0, 1.5, -1.3), local=True)
lid.box((0, 0.14, 1.3), (2.45, 0.14, 2.6), gray, bevel=0.05)
hazard(lid, panel((0, 0.21, 1.3), (0, 1, 0), (0, 0, 1)), 2.2, 0.7, 8)
lid.rod((-0.9, 0.08, 0.02), (0.9, 0.08, 0.02), 0.12, 0.12, dark, 8, 0.02)
lid.tube([(-0.4, 0.2, 2.2), (-0.3, 0.42, 2.2), (0.3, 0.42, 2.2), (0.4, 0.2, 2.2)], [0.05, 0.05, 0.05, 0.05], chrome, 6)

hatch = b.part('Escotilha', 'Torso', (0, 0.3, -2.22), local=True)
hatch.box((0, 0.92, 0.02), (2.3, 1.75, 0.16), gray, bevel=0.06)
hazard(hatch, panel((0, 0.36, -0.06), (0, 0, -1)), 2.0, 0.4, 8)
hazard(hatch, panel((0, 1.5, -0.06), (0, 0, -1)), 2.0, 0.4, 8)
hatch.gloss.ring((0, 0.94, -0.16), (0, 0, 1), 0.28, 0.055, chrome, 14, 5)
for k in range(3): hatch.rod(Vector((0, 0.94, -0.16)), Vector((math.cos(k * 2.09) * 0.28, 0.94 + math.sin(k * 2.09) * 0.28, -0.16)), 0.035, 0.035, chrome, 5)
bolts(hatch, panel((0, 0.92, -0.06), (0, 0, -1)), 2.3, 1.75)

missile = b.part('Missel', None, (-4, 0, 0), local=True, prop=True)
turnZ = Matrix.Rotation(math.radians(90), 4, 'X')
missile.lathe([(0.17, -0.86), (0.24, -0.78), (0.24, 0.5)], lambda i, k: dark if i == 0 else yellow, 10, 40, turnZ)
missile.gloss.lathe([(0.25, 0.46), (0.25, 0.6), (0.19, 0.86), (0.1, 1.05), (0.0, 1.14)], lambda i, k: 'ClothWhite' if i == 0 else 'Red', 10, 60, turnZ)
for k in range(4):
    m = Matrix.Rotation(k * math.pi / 2 + math.pi / 4, 4, 'Z')
    missile.slab([m @ Vector(p) for p in ((0.2, 0, -0.25), (0.58, 0, -0.72), (0.58, 0, -0.98), (0.2, 0, -0.82))], m.to_3x3() @ Vector((0, 1, 0)), 0.07, red, 0.015)
for side in (-1, 1):
    missile.ball((side * 0.17, 0.13, 0.62), (0.06, 0.09, 0.09), 'EyeWhite', detail=1)
    missile.ball((side * 0.205, 0.13, 0.66), (0.03, 0.05, 0.05), 'EyeBlack', detail=1)
    for i in range(4): missile.cone((side * (0.235 - 0.012 * i), -0.05, 0.36 + i * 0.12), (side * 0.12, -1, 0), 0.05, 0.13, 'CharTeeth', 4, 5)
chama = b.part('MisselChama', None, (-4, 0, 0), local=True, prop=True)
chama.lathe([(0.15, -0.84), (0.21, -1.05), (0.13, -1.4), (0.0, -1.85)], lambda i, k: ('Flash', 'Fire', 'Ember')[min(i, 2)], 8, 50, turnZ)

for name, source, parent, pivot in (('CoxaD', thigh, 'Pelvis', (1.75, -0.3, 0)), ('CanelaD', shin, 'CoxaD', (0, -2.9, 0.35)), ('PeD', foot, 'CanelaD', (0, -2.9, -0.3))): b.part(name, parent, pivot, local=True)

b.save()
if argument() != 'rapido':
    for left, right in (('CoxaE', 'CoxaD'), ('CanelaE', 'CanelaD'), ('PeE', 'PeD')):
        for key in [k for k in b.objects if k == left or k.startswith(left + '_')]:
            copy = b.objects[key][0].copy()
            bpy.context.scene.collection.objects.link(copy)
            b.objects[key.replace(left, right)] = (copy, b.parts[right])
    calm = ('Furia',)
    b.pose()
    b.photo('base', zoom=1.35, hide=calm)
    b.photo('rosto', (0, 35), 4, 640, focus=(0, 9.6, 1.2), reach=3.9, hide=calm)
    b.photo('pecas', (28,), 14, props=True)
    b.pose({'CoxaE': (-7, 0, 0), 'CanelaE': (14, 0, 0), 'PeE': (-7, 0, 0), 'CoxaD': (-7, 0, 0), 'CanelaD': (14, 0, 0), 'PeD': (-7, 0, 0), 'Torso': (-5, 0, 0), 'Lancador': (35, 0, 0), 'Tampa': (-100, 0, 0), 'Escotilha': (-80, 0, 0)}, {'Pelvis': (0, -0.35, 0)})
    b.photo('misseis', (30, 200), 14, 640, 1.3)
    b.pose({'CoxaD': (-63, 0, 0), 'CanelaD': (82, 0, 0), 'PeD': (-19, 0, 0), 'CoxaE': (-9, 0, 0), 'CanelaE': (18, 0, 0), 'PeE': (-9, 0, 0), 'Torso': (-6, 0, 0), 'BracoGarra': (-30, 0, 0), 'BracoArma': (-15, 0, 0)}, {'Pelvis': (0, -0.4, 0)})
    b.photo('pisada', (40,), 8, 640, 1.3, hide=calm)
