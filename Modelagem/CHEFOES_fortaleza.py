from CHEFOES_fortaleza_kit import *
import CHEFOES_fortaleza_foto as foto

b = Boss('fortaleza_viva')
rng = random.Random(812)

floorY, walkY, gateY, keepY = 1.1, 4.7, 6.1, 9.0
wide, inner, front, back = 5.6, 3.9, 6.2, -6.6
turretX, turretZ, turretR, turretY = 3.75, 4.75, 1.85, 8.4
mouth, spring = 4.4, 3.1
hinge = Vector((0, floorY, 6.78))
legs = foto.hips
hipY, kneeY, thigh, spreadOut = foto.hipY, foto.shin, foto.shoulder, foto.spreadOut
old = (stone, dark, 'CavernRockLight', dark)
way = foto.way

corpo = b.part('Corpo', None, (0, 0, 0))
glow = corpo.glow


def boulder(geo, c, size, seed, kind=0, rot=(0, 0, 0), cuts=8):
    pick = random.Random(seed)
    base = (('CavernRock', 'CavernRockLight', 'CavernRockDark'), ('Soil', 'RootDark', 'RootDark'), (dark, stone, 'CavernRock'))[kind]
    geo.rock(c, size, seed, lambda f: base[2] if f.normal.y < -0.35 else base[1] if pick.random() < 0.28 else base[0], rot, cuts, 0, chop=0.3)


for i in range(11):
    a = i * 2 * math.pi / 11 + 0.2
    boulder(corpo, (math.cos(a) * 4.5, -0.55 - 0.25 * (i % 3), math.sin(a) * 5.1 - 0.3), (3.1 + 0.4 * (i % 2), 2.0 + 0.5 * (i % 3), 3.2), 20 + i, 1 if i % 3 == 1 else 0, (rng.uniform(-14, 14), rng.uniform(0, 90), rng.uniform(-14, 14)))
for i in range(6):
    a = i * 2 * math.pi / 6 + 0.5
    boulder(corpo, (math.cos(a) * 2.3, -1.45 - 0.3 * (i % 2), math.sin(a) * 2.8 - 0.3), (2.8, 2.5, 3.0), 40 + i, 1 if i == 3 else 0, (rng.uniform(-20, 20), rng.uniform(0, 90), rng.uniform(-20, 20)))
boulder(corpo, (0.4, -2.2, -0.6), (2.6, 2.4, 2.8), 50, 0, (10, 30, 8))
boulder(corpo, (-1.1, -2.0, 1.2), (1.9, 1.8, 2.0), 51, 2, (20, 10, 28))
for i in range(6):
    a = i * 1.07 + 0.4
    corpo.box((math.cos(a) * 3.4, -1.55 - 0.1 * (i % 3), math.sin(a) * 4.0), (0.9, 0.5, 0.6), (stone, dark, light)[i % 3], (rng.uniform(-40, 40), rng.uniform(0, 180), rng.uniform(-40, 40)), 0.0)
for i, (x, z, l, r) in enumerate(((-4.2, 3.9, 2.9, 0.24), (3.7, 3.2, 3.3, 0.26), (-1.4, -0.9, 2.4, 0.2), (2.7, -4.3, 3.4, 0.27), (-3.8, -3.9, 2.9, 0.24), (0.8, 4.9, 2.6, 0.2), (5.0, -0.8, 2.8, 0.22), (-5.1, 0.2, 2.7, 0.22), (0.2, -5.7, 3.0, 0.23), (1.7, 0.9, 2.1, 0.17), (-2.7, 1.7, 2.3, 0.18), (4.6, -5.0, 2.4, 0.18), (-5.0, -5.6, 2.3, 0.18))):
    root(corpo, (x, -0.8 - 0.22 * (6 - abs(x)), z), (x * 0.09, -1, z * 0.07), l, r, 60 + i, 'RootDark' if i % 3 else 'AshBark', 5, 0.75)
cluster(glow, (1.6, -2.6, 0.2), (0.25, -1, 0.1), 5, 0.36, 1.5, 5, 0.55)
cluster(glow, (-3.0, -1.7, -1.9), (-0.4, -1, -0.1), 4, 0.28, 1.3, 8, 0.6)
cluster(glow, (3.4, -1.5, -3.6), (0.4, -1, -0.2), 4, 0.26, 1.2, 11, 0.6)

outline = [(-wide - 0.35, back - 0.35), (wide + 0.35, back - 0.35), (wide + 0.35, front + 0.1), (-wide - 0.35, front + 0.1)]
rows = [[Vector((x + math.copysign(grow, x), y, z + math.copysign(grow, z))) for x, z in outline] for y, grow in ((-0.3, 0.3), (0.55, 0.12), (0.95, -0.2), (1.02, -0.36))]
corpo.loft(rows, lambda i, s: 'CavernRock' if i == 0 else dark if i == 1 else stone, 0, True, (False, False))
for (p, q, n, seed) in (((-wide - 0.42, back), (-wide - 0.42, front), (-1, 0.1, 0), 3), ((wide + 0.42, back), (wide + 0.42, front), (1, 0.1, 0), 4), ((-wide, back - 0.42), (wide, back - 0.42), (0, 0.1, -1), 5), ((-wide, front + 0.18), (wide, front + 0.18), (0, 0.1, 1), 6)): masonry(corpo, p, q, 0.0, 0.8, n, seed, 0.55, (1.05, 0.4), 0.09, (), (dark, stone, 'CavernRock', dark))

for i in range(6):
    for k in range(5):
        if (i, k) in ((4, 1), (5, 2)): continue
        corpo.box((-inner + (i + 0.5) * inner / 3, floorY - 0.13 + rng.uniform(-0.02, 0.04), -2.4 + k * 1.09 + 0.54), (inner / 3 * 0.97, 0.26, 1.05), rng.choice((stone, dark, dark, 'CavernRockLight')) if rng.random() > 0.16 else mossDark, bevel=0.0)
slate(corpo, (-inner, floorY - 0.12, 3.05), (-inner, floorY - 0.12, -2.4), (inner, floorY - 0.12, -2.4), (inner, floorY - 0.12, 3.05), 'Soil')
for k in range(5): corpo.box((0, floorY - 0.12, 3.4 + k * 0.74), (mouth - 0.04, 0.26, 0.71), (stone, dark)[k % 2], bevel=0.0)


def sideWall(sx, broken):
    n = Vector((sx, 0, 0))
    x0, x1 = sx * inner, sx * wide
    middle = (x0 + x1) / 2
    if not broken:
        corpo.box((middle, (0.95 + 2.6) / 2, (back + 3.2) / 2), (wide - inner, 1.65, 3.2 - back), dark, bevel=0.0)
        corpo.box((middle, (2.6 + walkY) / 2, (back + 3.2) / 2), (wide - inner, walkY - 2.6, 3.2 - back), stone, bevel=0.0)
        masonry(corpo, (x1, back), (x1, 3.0), 1.05, walkY - 0.1, n, 21, 0.42, colors=(light, dark, stone, 'StoneBlock', 'Concrete', dark, 'CavernRockLight'))
        masonry(corpo, (x0, -2.4), (x0, 3.0), 1.2, walkY - 0.1, -n, 22, 0.3)
        for k in range(8): corpo.box((middle - sx * 0.1, walkY + 0.02, back + 0.65 + k * 1.2), (wide - inner - 0.3, 0.14, 1.14), rng.choice((light, stone, stone, dark)), bevel=0.0)
        corpo.box((x1 - sx * 0.2, walkY + 0.34, (back + 3.0) / 2), (0.4, 0.68, 3.0 - back), stone, bevel=0.0)
        battlement(corpo, (x1 - sx * 0.2, back + 0.2), (x1 - sx * 0.2, 2.9), walkY + 0.62, 0.66, 0.66, 0.44, 0.52, 24, 0.2)
        corpo.box((x1 + sx * 0.06, walkY - 0.12, (back + 3.0) / 2), (0.3, 0.2, 3.0 - back), light, bevel=0.0)
        return
    profile = [(back, walkY), (-3.1, walkY), (-2.7, 4.25), (-2.2, 4.3), (-1.8, 3.3), (-1.25, 3.05), (-0.8, 2.3), (0.1, 2.05), (0.7, 2.4), (1.0, 3.1), (1.5, 3.2), (1.75, 4.1), (2.2, 4.25), (2.5, walkY), (3.2, walkY)]
    shape = [(back, 0.95), (3.2, 0.95)] + [(z, y) for z, y in reversed(profile)]
    m = Matrix(((0, 0, sx, x0), (0, 1, 0, 0), (1, 0, 0, 0), (0, 0, 0, 1)))
    extrude(corpo, shape, wide - inner, m, stone, lambda i: dark if i in (0, 1) else (light, stone, light)[i % 3])
    holes = [((z0 + z1) / 2 - back, min(y0, y1) - 0.1, z1 - z0 + 0.3, 9) for (z0, y0), (z1, y1) in zip(profile, profile[1:]) if min(y0, y1) < walkY - 0.05]
    masonry(corpo, (x1, back), (x1, 3.0), 1.05, walkY - 0.1, n, 31, 0.44, holes=holes, colors=(light, dark, stone, 'StoneBlock', 'Concrete', dark, 'CavernRockLight'))
    masonry(corpo, (x0, -2.4), (x0, 3.0), 1.2, walkY - 0.1, -n, 32, 0.3, holes=[(h[0] + back + 2.4, *h[1:]) for h in holes])
    corpo.box((x1 - sx * 0.2, walkY + 0.34, (back - 3.2) / 2), (0.4, 0.68, -3.2 - back), stone, bevel=0.0)
    battlement(corpo, (x1 - sx * 0.2, back + 0.2), (x1 - sx * 0.2, -3.3), walkY + 0.62, 0.66, 0.66, 0.44, 0.52, 25, 0.2)
    corpo.box((x1 + sx * 0.06, walkY - 0.12, (back - 3.2) / 2), (0.3, 0.2, -3.2 - back), light, bevel=0.0)
    for i, (z, y, s) in enumerate(((-2.0, 3.4, 0.7), (-1.0, 2.5, 0.85), (0.3, 2.3, 0.7), (1.2, 3.35, 0.7), (1.9, 4.3, 0.6), (-0.4, 2.35, 0.55), (0.6, 2.5, 0.5))): boulder(corpo, (middle + sx * rng.uniform(-0.45, 0.6), y, z), (s * 1.2, s * 0.75, s), 71 + i, 2, (rng.uniform(-14, 14), rng.uniform(0, 90), rng.uniform(-14, 14)), 5)
    for i, (x, z, s) in enumerate(((3.2, -0.6, 0.8), (2.7, 0.5, 0.55), (3.3, 0.9, 0.6), (2.5, -1.0, 0.4))): boulder(corpo, (x, floorY + s * 0.3, z), (s * 1.2, s * 0.8, s), 171 + i, 2, (rng.uniform(-14, 14), rng.uniform(0, 90), 0), 5)


sideWall(-1, False)
sideWall(1, True)
cluster(glow, (5.0, 2.2, -0.5), (0.75, 1, -0.1), 6, 0.4, 2.7, 21, 0.6)
cluster(glow, (4.3, 2.3, 0.7), (0.2, 1, 0.35), 4, 0.24, 1.3, 25, 0.6)
for i, (y, z) in enumerate(((1.6, -2.6), (2.7, -3.2), (1.3, 1.7))): crack(glow, wander((wide + 0.02, y, z), (wide + 0.02, y + 1.4 - i * 0.2, z - 0.9 + i * 0.9), 6, 0.16, 80 + i, (1, 0, 0)), 0.15, normal=(1, 0, 0))

half = mouth / 2
for s in (-1, 1):
    corpo.box((s * (half + wide) / 2, (0.95 + 2.8) / 2, (3.0 + front) / 2), (wide - half, 1.85, front - 3.0), dark, bevel=0.0)
    corpo.box((s * (half + wide) / 2, (2.8 + gateY) / 2, (3.0 + front) / 2), (wide - half, gateY - 2.8, front - 3.0), stone, bevel=0.0)
    for k in range(4): corpo.box((s * (half + wide) / 2, gateY + 0.02, 3.42 + k * 0.78), (wide - half - 0.1, 0.14, 0.73), (stone, light, dark, stone)[(k + (s > 0)) % 4], bevel=0.0)
gateArch = arch(mouth, floorY, spring, 12)
vault = [(half + 0.02, spring)] + [(x, y) for x, y in gateArch[2:-2]] + [(-half - 0.02, spring), (-half - 0.02, gateY), (half + 0.02, gateY)]
extrude(corpo, vault[::-1], front - 3.0, Matrix.Translation((0, 0, 3.0)), stone, 'CavernRockLight')
ringStones(corpo, Matrix.Translation((0, 0, front + 0.06)), mouth, spring, 0.72, 0.62, (light, stone, dark, stone), 11, 0.0, 1.25, floorY, 0.05, 4)
ringStones(corpo, Matrix.Translation((0, 0, 2.98)), mouth, spring, 0.5, 0.3, (dark, stone), 9, 0.0, 1.2, floorY)
headY = 8.45
corpo.box((0, (gateY + headY) / 2, front + 0.02), (mouth + 0.3, headY - gateY, 0.42), stone, bevel=0.0)
corpo.box((0, (gateY + headY) / 2, 5.0), (mouth + 0.3, headY - gateY, 0.4), stone, bevel=0.0)
corpo.box((0, headY - 0.05, 5.6), (mouth + 0.5, 0.22, 1.7), light, bevel=0.0)
for i, (x, lean, h) in enumerate(((-1.72, 0, 0.78), (-0.86, 0, 0.8), (0.0, -3, 0.72), (0.9, 11, 0.5), (1.74, 0, 0.78))): merlon(corpo, (x, headY, front + 0.08), 0.62, h, 0.44, 0, stone, (light, stone, light, dark, light)[i], mossy if i == 1 else None, lean)
masonry(corpo, (-mouth / 2, front + 0.23), (mouth / 2, front + 0.23), gateY + 0.3, headY - 0.2, (0, 0, 1), 28, 0.3, holes=((mouth / 2, 5, 2.1, 9),), colors=(dark, stone, 'CavernRockLight'))
masonry(corpo, (-mouth / 2, 4.8), (mouth / 2, 4.8), gateY + 0.2, headY - 0.2, (0, 0, -1), 27, 0.4)
corpo.box((0, headY - 0.55, front + 0.28), (mouth + 0.1, 0.2, 0.2), light, bevel=0.0)
extrude(corpo, [(-0.95, 1.0), (-0.95, -0.1), (0, -1.15), (0.95, -0.1), (0.95, 1.0)], 0.12, Matrix.Translation((0, gateY + 1.05, front + 0.24)), 'CastleBanner', 'AgedGold')
extrude(corpo, [(x * 0.74, y * 0.74) for x, y in ((-0.45, -0.35), (0.45, -0.35), (0.34, 0.2), (0.22, 0.52), (0, 0.66), (-0.22, 0.52), (-0.34, 0.2))], 0.05, Matrix.Translation((0, gateY + 1.14, front + 0.36)), 'AgedGold')
corpo.ball((0, gateY + 0.82, front + 0.4), 0.09, 'AgedGoldDark', detail=0, crease=0)
runner = [[Vector((x * 1.02, floorY + 0.045 + 0.02 * math.sin(v * 17), hinge.z - 0.1 - v * 8.9)) for x in (-1, -0.8, 0.8, 1)] for v in np.linspace(0, 1, 10)]
cloth(corpo, runner, lambda t, u, r, c: 'AgedGoldDark' if c in (0, 2) else ('CastleBannerDark' if r % 2 else 'CastleBanner'), 0.03, 30, lambda p: Vector((0, 1, 0)))

for s in (-1, 1):
    c = Vector((s * turretX, 0, turretZ))
    corpo.lathe([(turretR + 0.36, -0.1), (turretR + 0.28, 0.9), (turretR, 1.4), (turretR, 3.4), (turretR - 0.03, 3.42), (turretR - 0.03, turretY - 0.75), (turretR + 0.36, turretY - 0.3), (turretR + 0.36, turretY + 0.1)], lambda i, k: (dark, dark, dark if k % 4 else stone, stone, stone if k % 5 else dark, dark, light)[min(i, 6)], 12, 0, Matrix.Translation(c))
    corbels(corpo, c, turretR + 0.02, turretY - 0.64, 12, (0.38, 0.52, 0.32))
    ahead = 90
    roundMasonry(corpo, c, turretR, 1.5, turretY - 0.95, 12, 95 + s, 0.46, skip=lambda a, y: (abs((a - ahead + 180) % 360 - 180) < 44 and 4.4 < y < 8.0) or -170 < ((a + 180) % 360 - 180) < -10, colors=(light, dark, stone, 'StoneBlock', 'Concrete', dark, 'CavernRockLight'))
    if s < 0: crown(corpo, c, turretR + 0.14, turretY + 0.1, 9, 0.64, 0.9, 0.42, 90, 0.0, start=0.0)

eyeW, eyeLow, eyeMid = 1.55, 5.25, 6.5
eyeC = (eyeLow + archTop(eyeW, eyeMid, 0.35)) / 2
for s, name in ((-1, 'E'), (1, 'D')):
    n = Vector((s * 0.1, 0, 1)).normalized()
    at = Vector((s * turretX, 0, turretZ)) + n * (turretR - 0.03)
    m = Matrix.Translation(at) @ aim(n)
    extrude(corpo, arch(eyeW, eyeLow, eyeMid, 8, 0.35), 0.1, m, 'Black')
    ringStones(corpo, m, eyeW + 0.06, eyeMid, 0.32, 0.4, (light, stone, light), 7, 0.35, 1.3, eyeLow)
    corpo.box((0, 0, 0), (eyeW + 0.9, 0.28, 0.62), light, bevel=0.05, matrix=m @ Matrix.Translation((0, eyeLow - 0.14, 0.16)))
    eye = b.part('Olho' + name, 'Corpo', at + Vector((0, eyeC, 0)))
    extrude(eye.glow, arch(eyeW - 0.1, eyeLow + 0.05, eyeMid, 8, 0.35), 0.06, m @ Matrix.Translation((0, 0, 0.08)), 'TorchGlow')
    extrude(eye.glow, [(x * 0.5, (y - eyeC) * 0.55 + eyeC - 0.12) for x, y in arch(eyeW - 0.1, eyeLow + 0.05, eyeMid, 8, 0.35)], 0.05, m @ Matrix.Translation((0, 0, 0.12)), 'Flash')
    eye.mesh([(-0.15, eyeC, 0.24), (0, eyeLow + 0.04, 0.24), (0.15, eyeC, 0.24), (0, 7.4, 0.24)], [(0, 1, 2, 3)], iron, 0, m)
    for y in (eyeLow + 0.62, eyeLow + 1.42): eye.box((0, 0, 0), (eyeW, 0.08, 0.08), iron, bevel=0.0, matrix=m @ Matrix.Translation((0, y, 0.2)))
    brow = b.part('Cenho' + name, 'Corpo', at + n * 0.35 + Vector((0, 7.95, 0)))
    tilt = m @ Matrix.Translation((0, 7.62, 0.36)) @ Matrix.Rotation(math.radians(s * 15), 4, 'Z')
    brow.box((0, 0, 0), (eyeW + 1.15, 0.5, 0.95), stone, bevel=0.08, matrix=tilt)
    brow.box((0, 0, 0), (eyeW + 1.35, 0.24, 1.15), light, bevel=0.06, matrix=tilt @ Matrix.Translation((0, 0.34, 0)))
    for k in range(3): plate(brow, tilt @ Vector(((k - 1) * 0.8, -0.02, 0.47)), n, 0.6, 0.34, 0.09, dark, roll=0)
    for q, tag in ((-1, 'a'), (1, 'b')):
        leaf = b.part('Folha' + name + tag, 'Corpo', at + (aim(n) @ Vector((q * (eyeW / 2 + 0.12), eyeC, 0.24))))
        worn = name == 'E' and tag == 'a'
        for k in range(2):
            if worn and k == 1: leaf.box((0, 0, 0), (eyeW / 4 * 0.96, 1.25, 0.1), 'DeadWood', bevel=0.0, matrix=m @ Matrix.Translation((q * (eyeW / 2 + 0.1 - (k + 0.5) * eyeW / 4 - 0.1), eyeC - 0.62, 0.3)) @ Matrix.Rotation(0.12, 4, 'Z'))
            else: leaf.box((0, 0, 0), (eyeW / 4 * 0.96, 2.3 - 0.35 * (k == 0), 0.1), (woodDark, 'BarkDark')[k], bevel=0.0, matrix=m @ Matrix.Translation((q * (eyeW / 2 + 0.1 - (k + 0.5) * eyeW / 4 - 0.06), eyeC - 0.05 - 0.15 * (k == 0), 0.3)))
        for y in (-0.75, 0.55): leaf.box((0, 0, 0), (eyeW / 2 * 0.95, 0.12, 0.05), iron, bevel=0.0, matrix=m @ Matrix.Translation((q * (eyeW / 4 + 0.03), eyeC + y, 0.37)))

scar = Matrix.Translation(Vector((-turretX, 0, turretZ)) + Vector((-0.1, 0, 1)).normalized() * (turretR * math.cos(math.pi / 12) + 0.0)) @ aim((-0.1, 0, 1))
for i, (a, c, w) in enumerate((((0.34, 5.0), (-0.1, 2.5), 0.24), ((0.02, 4.4), (-0.42, 3.3), 0.14))):
    line = [scar @ p for p in wander((a[0], a[1], 0), (c[0], c[1], 0), 7, 0.13, 90 + i)]
    crack(corpo, line, w * 2.1, 'CavernRockDark', scar.to_3x3() @ Vector((0, 0, 1)), 0.05)
    crack(glow, line, w, 'LumeCyan', scar.to_3x3() @ Vector((0, 0, 1)), 0.07)
for i, (a, c, n) in enumerate((((3.2, 5.6, front + 0.02), (2.9, 1.3, front + 0.02), (0, 0, 1)), ((-5.63, 4.2, -0.6), (-5.63, 1.0, 0.1), (-1, 0, 0)), ((-2.2, 8.2, back - 0.03), (-3.0, 5.2, back - 0.03), (0, 0, -1)), ((wide + 0.03, 4.4, -5.0), (wide + 0.03, 1.2, -5.7), (1, 0, 0)), ((-1.6, 8.7, -2.37), (-2.6, 6.4, -2.37), (0, 0, 1)))): crack(corpo, wander(a, c, 8, 0.24, 190 + i, n), 0.2, 'CavernRockDark', n, 0.025)

keepWall = ((((-(1.25 + inner) / 2), (0.95 + 4.4) / 2, -2.75), (inner - 1.25, 3.45, 0.7), dark), (((1.25 + inner) / 2, (0.95 + 4.4) / 2, -2.75), (inner - 1.25, 3.45, 0.7), dark), ((0, (4.4 + keepY) / 2, -2.75), (2 * inner, keepY - 4.4, 0.7), stone), ((0, (0.95 + 5.0) / 2, back + 0.4), (2 * inner, 4.05, 0.8), dark), ((0, (5.0 + keepY) / 2, back + 0.4), (2 * inner, keepY - 5.0, 0.8), stone), ((-inner + 0.4, (0.95 + keepY) / 2, -4.5), (0.8, keepY - 0.95, 3.4), stone), ((inner - 0.4, (0.95 + keepY) / 2, -4.5), (0.8, keepY - 0.95, 3.4), stone), ((0, keepY - 0.2, -4.5), (6.4, 0.4, 3.4), dark), ((0, 5.0, -4.5), (6.4, 0.3, 3.4), dark))
for c, size, color in keepWall: corpo.box(c, size, color, bevel=0.0)
ringStones(corpo, Matrix.Translation((0, 0, -2.38)), 2.4, 3.1, 0.42, 0.36, (light, dark, stone), 9, 0.0, 1.3, floorY)
extrude(corpo, ([(1.3, 3.1)] + arch(2.4, floorY, 3.1, 10)[2:-2] + [(-1.3, 3.1), (-1.3, 4.45), (1.3, 4.45)])[::-1], 0.5, Matrix.Translation((0, 0, -2.9)), stone, dark)
rough = (light, dark, stone, 'StoneBlock', 'Concrete', dark, 'CavernRockLight')
masonry(corpo, (inner, back), (inner, -2.4), walkY + 0.2, keepY - 0.2, (1, 0, 0), 41, 0.42, holes=((2.1, 5.8, 1.4, 8.0),), colors=rough)
masonry(corpo, (-inner, back), (-inner, -2.4), walkY + 0.2, keepY - 0.2, (-1, 0, 0), 42, 0.42, holes=((2.1, 5.8, 1.4, 8.0),), colors=rough)
masonry(corpo, (-wide, back - 0.12), (wide, back - 0.12), 1.05, walkY, (0, 0, -1), 43, 0.42, holes=((5.6, 1.6, 2.6, 4.7),), colors=rough)
masonry(corpo, (-inner, back), (inner, back), walkY + 0.2, keepY - 0.2, (0, 0, -1), 44, 0.42, holes=((3.9, 5.2, 3.6, 8.2),), colors=rough)
masonry(corpo, (-inner, -2.4), (inner, -2.4), 4.6, keepY - 0.2, (0, 0, 1), 45, 0.26, holes=((6.4, 7.0, 1.2, 8.8),), colors=rough)
corpo.box((0, 2.8, back - 0.02), (2 * wide, 3.7, 0.2), dark, bevel=0.0)
for (p, q, n, y, seed) in (((-inner, back), (inner, back), (0, 0, -1), 5.0, 401), ((-wide, back), (-wide, 3.0), (-1, 0, 0), 2.6, 402)):
    masonry(corpo, p, q, y, y + 0.42, n, seed, 0.55, (0.9, 0.42), 0.05, colors=(dark, dark, 'CavernRockLight'))
    masonry(corpo, p, q, y - 0.42, y, n, seed + 10, 0.5, (0.9, 0.42), 0.05, colors=(stone, stone, light))
for s in (-1, 1): masonry(corpo, (s * half + s * 0.7, front), (s * wide, front), 2.4, 3.3, (0, 0, 1), 403 + s, 0.6, (0.7, 0.42), 0.06, colors=(stone, dark, light))
for s in (-1, 1): corpo.box((s * (inner + wide) / 2, walkY + 0.34, back + 0.2), (wide - inner, 0.68, 0.4), stone, bevel=0.0)
for s in (-1, 1):
    for z in (back, -2.4):
        corpo.box((s * inner, (0.95 + 5.2) / 2, z), (0.95, 4.25, 0.95), dark, bevel=0.0)
        corpo.box((s * inner, (5.2 + keepY - 0.4) / 2, z), (0.75, keepY - 5.6, 0.75), stone, bevel=0.0)
        corpo.box((s * inner, keepY - 0.3, z), (1.0, 0.3, 1.0), light, bevel=0.0)
corpo.box((0, keepY - 0.12, -4.5), (2 * inner + 0.5, 0.26, 4.7), light, bevel=0.0)
corpo.box((0, keepY + 0.03, -4.5), (2 * inner - 0.3, 0.1, 3.9), stone, bevel=0.0)
for (a, c, seed, lost) in (((-inner, back), (inner, back), 51, 0.2), ((-inner, back), (-inner, -2.3), 52, 0.1), ((inner, back), (inner, -2.3), 53, 0.45)):
    a, c = Vector((a[0], 0, a[1])), Vector((c[0], 0, c[1]))
    mid, along = (a + c) / 2, c - a
    corpo.box((mid.x, keepY + 0.36, mid.z), (max(0.4, abs(along.x)), 0.6, max(0.4, abs(along.z))), stone, bevel=0.0)
    battlement(corpo, (a.x, a.z), (c.x, c.z), keepY + 0.62, 0.62, 0.7, 0.44, 0.5, seed, lost)
corpo.box((-0.7, keepY + 0.36, -2.3), (6.0, 0.6, 0.4), stone, bevel=0.0)
battlement(corpo, (-inner + 0.2, -2.3), (2.2, -2.3), keepY + 0.62, 0.62, 0.7, 0.44, 0.5, 54, 0.12)

for r in range(12):
    y, z = floorY + (walkY - floorY) * (r + 1) / 12, 2.9 - 4.1 * (r + 0.5) / 12
    corpo.box((-3.2, (y + max(floorY, y - 1.0)) / 2, z), (1.4, y - max(floorY - 0.05, y - 1.0), 4.1 / 12), (stone, light, dark, stone)[r % 4], bevel=0.0)
corpo.box((-3.2, walkY - 0.25, -1.8), (1.4, 0.5, 1.2), light, bevel=0.0)
corpo.box((-3.2, (floorY + walkY) / 2 - 0.25, -1.75), (1.2, walkY - floorY - 0.5, 1.0), stone, bevel=0.0)
masonry(corpo, (-2.6, -2.2), (-2.6, -1.3), floorY, walkY - 0.6, (1, 0, 0), 46, 0.5, (0.5, 0.45))
for r in range(14):
    x, y = -2.5 + 5.7 * (r + 0.5) / 14, walkY + (keepY - walkY) * (r + 1) / 14
    corpo.box((x, y - 0.3, -1.8), (5.7 / 14, 0.6, 1.2), (stone, dark, light)[r % 3], bevel=0.0)
    if r % 3 == 1: plate(corpo, (x, y - 0.75, -2.3), (0, -0.3, 1), 0.3, 0.6, 0.7, dark, slope=0.9)
corpo.box((3.55, keepY - 0.2, -1.8), (0.7, 0.4, 1.2), light, bevel=0.0)
for r in (0, 3, 6, 10, 13): corpo.box((-2.35 + 5.7 * r / 14, walkY + (keepY - walkY) * (r + 1) / 14 + 0.24, -1.28), (0.26, 0.5, 0.22), light, bevel=0.0)

tower = Vector((0, keepY, -4.5))
for x in (-1.5, 1.5):
    for z in (-1.5, 1.5):
        corpo.box(tower + Vector((x, 0.3, z)), (0.86, 0.6, 0.86), dark, bevel=0.0)
        corpo.box(tower + Vector((x, 1.9, z)), (0.62, 2.7, 0.62), stone, bevel=0.06)
        corpo.box(tower + Vector((x, 3.2, z)), (0.86, 0.26, 0.86), light, bevel=0.0)
for k in range(4):
    spin = Matrix.Translation(tower) @ Matrix.Rotation(k * math.pi / 2, 4, 'Y') @ Matrix.Translation((0, 0, 1.2))
    shape = [(1.5, 3.0)] + arch(2.4, 2.5, 3.0, 8)[1:-1] + [(-1.5, 3.0), (-1.5, 4.7), (1.5, 4.7)]
    extrude(corpo, shape[::-1], 0.6, spin, stone if k % 2 else light, dark)
    corpo.box((0, 0, 0), (3.9, 0.24, 0.5), light, bevel=0.0, matrix=spin @ Matrix.Translation((0, 4.8, 0.45)))
roof = tower + Vector((0, 4.95, 0))


def tileRoof(geo, center, reach, height, rows, sides, seed, hole=(), tip=0.12, colors=('CastleRoof', 'CastleRoofDark'), bend=(0, 0, 0), flare=0.9):
    pick = random.Random(seed)
    center, bend = vec(center), vec(bend)
    spin = math.pi / 4 if sides == 4 else 0
    k = math.sqrt(2) if sides == 4 else 1.0

    def at(angle, t, r): return center + bend * (t ** 1.7) + Vector((math.cos(angle) * r * k, height * t, math.sin(angle) * r * k))

    def size(t): return reach * max(0.0, 1 - t) ** flare + tip

    split = 3 if sides == 4 else 1
    sag = [[Vector((0, -0.14 * pick.uniform(0.3, 1.3), 0)) for _ in range(sides * split)] for _ in range(rows)]
    for r in range(rows):
        t0, t1 = r / rows, min(1.0, (r + 1.1) / rows)
        for s in range(sides):
            if (r, s) in hole: continue
            a0, a1 = (s - 0.5) * 2 * math.pi / sides + spin, ((s + 1) % sides - 0.5) * 2 * math.pi / sides + spin
            p0, p1, q0, q1 = at(a0, t0, size(t0) + 0.06), at(a1, t0, size(t0) + 0.06), at(a0, t1, size(t1) - 0.02), at(a1, t1, size(t1) - 0.02)
            for c in range(split):
                u0, u1 = c / split, (c + 1) / split
                a, d, e, f = p0.lerp(p1, u0), p0.lerp(p1, u1), q0.lerp(q1, u1), q0.lerp(q1, u0)
                left, right = sag[r][s * split + c], sag[r][(s * split + c + 1) % (sides * split)]
                color = colors[(r + s + c + (pick.random() < 0.3)) % 2]
                under = (at(a0, t0, size(t0) * 0.93).lerp(at(a1, t0, size(t0) * 0.93), u0), at(a0, t0, size(t0) * 0.93).lerp(at(a1, t0, size(t0) * 0.93), u1))
                out = (a + e) / 2 - center - bend * t0
                out.y = 0.4
                ok = (d - a).cross(f - a).dot(out) > 0
                geo.mesh([a + left, d + right, e, f], [(0, 1, 2, 3)] if ok else [(3, 2, 1, 0)], color, 0)
                geo.mesh([a + left, d + right, under[1], under[0]], [(3, 2, 1, 0)] if ok else [(0, 1, 2, 3)], colors[1], 0)


tileRoof(corpo, roof, 2.15, 3.6, 6, 4, 61, {(1, 1), (2, 1), (3, 1), (2, 2)}, bend=(0.12, 0, -0.18))
for a in range(4):
    ang = a * math.pi / 2 + math.pi / 4
    corpo.rod(roof + Vector((math.cos(ang) * 2.9, 0.0, math.sin(ang) * 2.9)), roof + Vector((0.12, 3.6, -0.18)), 0.09, 0.07, woodDark, 4)
for a in (1, 2): corpo.rod(roof + Vector((math.cos(a * math.pi / 2) * 2.0, 0.1, math.sin(a * math.pi / 2) * 2.0)), roof + Vector((0.1, 3.4, -0.15)), 0.07, 0.05, 'BarkDark', 4)
corpo.rod(roof + Vector((0.12, 3.4, -0.18)), roof + Vector((0.2, 5.1, -0.3)), 0.07, 0.03, iron, 5)
corpo.ball(roof + Vector((0.15, 4.0, -0.22)), 0.19, 'AgedGold', detail=0, crease=0)
corpo.box((0, roof.y - 0.55, -4.5), (0.34, 0.34, 3.4), woodDark, bevel=0.0)
hat = Vector((turretX, turretY + 0.72, turretZ))
cone = b.part('Chapeu', 'Corpo', hat)
tileRoof(cone, hat, 2.42, 5.4, 7, 10, 63, {(2, 7), (3, 7), (3, 8), (4, 7)}, 0.08, bend=(0.6, 0, -0.5), flare=0.8)
cone.rod(hat + Vector((0.55, 5.2, -0.47)), hat + Vector((0.8, 6.5, -0.65)), 0.06, 0.02, iron, 4)
cone.ball(hat + Vector((0.63, 5.55, -0.52)), 0.15, 'AgedGold', detail=0, crease=0)
cone.lathe([(2.1, 0.02), (1.95, 0.5), (0.35, 4.2)], 'BarkDark', 10, 0, Matrix.Translation(hat))
for i in range(10):
    a = i * 2 * math.pi / 10
    cone.box((hat.x + math.cos(a) * 1.75, hat.y - 0.24, hat.z + math.sin(a) * 1.75), (0.2, 0.62, 0.2), woodDark if i % 2 else 'DeadWood', (0, -math.degrees(a), 0), 0.0)
flame = b.part('Cratera', 'Corpo', (turretX, turretY + 0.1, turretZ))
cluster(flame.glow, flame.pivot, (0.1, 1, 0.05), 7, 0.55, 3.4, 71, 0.4, ('LumeWhite', 'LumeCyan', 'LumeBlue'))
flame.lathe([(1.75, 0.02), (1.2, 0.12), (0.2, 0.05)], 'CavernRockDark', 10, 0, Matrix.Translation(flame.pivot))
crown(flame, flame.pivot, turretR + 0.1, 0.0, 9, 0.64, 0.85, 0.42, 91, 0.55, start=0.0)

bell = b.part('Sino', 'Corpo', (0, roof.y - 0.72, -4.5))
k = Matrix.Translation(bell.pivot)
bell.box((0, 0, 0), (1.5, 0.3, 0.36), wood, bevel=0.05, matrix=k @ Matrix.Translation((0, -0.1, 0)))
for s in (-1, 1): bell.box((0, 0, 0), (0.1, 0.46, 0.42), iron, bevel=0.0, matrix=k @ Matrix.Translation((s * 0.42, -0.12, 0)))
bell.lathe([(0.1, -0.2), (0.34, -0.28), (0.52, -0.46), (0.6, -0.8), (0.66, -1.2), (0.8, -1.62), (1.02, -1.92), (1.06, -2.08), (0.98, -2.12), (0.74, -1.7), (0.55, -1.2), (0.3, -0.6), (0.02, -0.5)], lambda i, s: ('AgedGold', 'AgedGold', 'AgedGoldDark', 'AgedGold', 'AgedGold', 'AgedGold', 'AgedGoldDark', 'AgedGoldDark', 'AgedGoldDark', 'BrassDark', 'BrassDark', 'BrassDark')[min(i, 11)], 14, 25, k)
bell.ring((0, bell.pivot.y - 1.42, -4.5), (0, 1, 0), 0.735, 0.045, 'AgedGoldDark', 14, 4, 0)
for a in range(7):
    ang = a * 2 * math.pi / 7
    plate(bell, bell.pivot + Vector((math.cos(ang) * 0.66, -1.08, math.sin(ang) * 0.66)), (math.cos(ang), 0.12, math.sin(ang)), 0.2, 0.3, 0.05, 'AgedGoldDark', slope=0.7)
clapper = b.part('Badalo', 'Sino', (0, roof.y - 1.3, -4.5))
clapper.rod(clapper.pivot, clapper.pivot - Vector((0, 1.3, 0)), 0.05, 0.06, iron, 5)
clapper.ball(clapper.pivot - Vector((0, 1.42, 0)), 0.24, iron, detail=1, crease=0)
clapper.rod(clapper.pivot - Vector((0, 1.6, 0)), clapper.pivot - Vector((0.0, 2.75, 0)), 0.035, 0.035, 'Rope', 4)
clapper.ball(clapper.pivot - Vector((0, 2.78, 0)), 0.09, 'Rope', detail=0, crease=0)

for (x, y, z, n, w, h, group) in ((inner, 6.1, -4.5, (1, 0, 0), 0.7, 1.0, 0), (-inner, 6.1, -4.5, (-1, 0, 0), 0.7, 1.0, 0), (-1.3, 5.9, back, (0, 0, -1), 0.62, 1.0, 0), (1.3, 5.9, back, (0, 0, -1), 0.62, 1.0, 0), (0.6, 2.0, back - 0.12, (0, 0, -1), 0.8, 1.3, 1), (-wide, 2.4, 0.9, (-1, 0, 0), 0.5, 0.9, 1), (-wide, 2.4, -2.6, (-1, 0, 0), 0.5, 0.9, 1), (wide, 2.4, -4.6, (1, 0, 0), 0.5, 0.9, 1), (2.5, 7.1, -2.4, (0, 0, 1), 0.5, 0.8, 0)):
    m = Matrix.Translation((x, 0, z)) @ aim(n)
    extrude(corpo, arch(w, y, y + h * 0.6, 8, 0.35), 0.06, m, 'Black', back=False)
    ringStones(corpo, m, w, y + h * 0.6, 0.2, 0.22, (light, stone), 5, 0.35, 1.4, y)
    name = 'Janelas%d' % group
    part = b.parts.get(name) or b.part(name, 'Corpo', (0, 0, 0))
    extrude(part.glow, arch(w * 0.86, y + 0.05, y + h * 0.6, 8, 0.35), 0.05, m @ Matrix.Translation((0, 0, 0.05)), 'TorchGlow', back=False)
    corpo.box((0, 0, 0), (0.07, h * 1.25, 0.07), iron, bevel=0.0, matrix=m @ Matrix.Translation((0, y + h * 0.55, 0.13)))

for i, (a, c, n) in enumerate((((-5.63, 1.2, -4.9), (-5.63, 4.3, -3.6), (-1, 0, 0)), ((-5.63, 3.9, 2.4), (-5.63, 1.5, 1.7), (-1, 0, 0)), ((-3.4, 1.2, back - 0.14), (-2.2, 4.5, back - 0.14), (0, 0, -1)), ((2.4, 1.3, back - 0.14), (3.6, 4.4, back - 0.14), (0, 0, -1)), ((-0.4, 5.4, back - 0.03), (0.5, 8.6, back - 0.03), (0, 0, -1)), ((3.93, 5.0, -3.2), (3.93, 8.2, -2.9), (1, 0, 0)), ((-3.93, 8.4, -5.8), (-3.93, 5.2, -6.1), (-1, 0, 0)))): crack(glow, wander(a, c, 7, 0.2, 100 + i, n), 0.17, 'LumeCyan' if i % 2 else 'LumeBlue', n)
cluster(glow, (-1.6, 4.6, back - 0.1), (-0.4, 0.9, -1), 6, 0.38, 2.6, 31, 0.6)
cluster(glow, (2.6, 3.7, back - 0.1), (0.5, 0.6, -1), 5, 0.3, 1.9, 35, 0.6)
cluster(glow, (3.7, 9.0, -5.9), (0.6, 1, -0.5), 5, 0.3, 1.9, 38, 0.55)

for index, (x, z, yaw) in legs.items():
    c = Vector((x, 0, z))
    corpo.lathe([(0.5, hipY - 2.9), (1.5, hipY - 1.7), (1.5, hipY + 1.05), (1.7, hipY + 1.2), (1.7, hipY + 1.45)], lambda i, s: (dark, stone, light, light)[min(i, 3)] if (s + i) % 4 else dark, 10, 0, Matrix.Translation(c))
    crown(corpo, c, 1.42, hipY + 1.42, 8, 0.52, 0.66, 0.34, 130 + index, 0.15)

for z in (-1.9, -0.3, 1.3):
    corpo.box((-wide - 0.55, walkY - 0.5, z), (1.2, 0.16, 0.16), woodDark, bevel=0.0)
    corpo.rod((-wide - 0.05, walkY - 1.5, z), (-wide - 1.05, walkY - 0.45, z), 0.07, 0.07, woodDark, 4)
    corpo.box((-wide - 1.08, walkY + 0.5, z), (0.14, 2.0, 0.14), woodDark, bevel=0.0)
for i in range(7):
    if i == 5: continue
    corpo.box((-wide - 1.12, walkY + 0.12 + 0.03 * (i % 2), -1.85 + i * 0.53), (0.09, 1.0 + 0.16 * ((i * 7) % 3), 0.49), (woodDark, 'DeadWood', 'BarkDark')[i % 3], (0, 0, rng.uniform(-3, 3)), 0.0)
for i in range(4): corpo.box((-wide - 0.55, walkY - 0.38, -1.6 + i * 0.9), (1.1, 0.08, 0.82), ('DeadWood', woodDark)[i % 2], bevel=0.0)
for i in range(3): corpo.box((-wide - 0.5, walkY + 1.72 - 0.02 * i, -1.5 + i * 0.88), (1.65, 0.1, 0.84), ('CastleRoof', 'CastleRoofDark')[i % 2], (0, 0, 20), 0.0)

tree = Vector((4.75, 2.1, 0.55))
corpo.tube([tree - Vector((0, 0.6, 0)), tree + Vector((0.25, 0.9, 0.1)), tree + Vector((0.9, 2.1, 0.0)), tree + Vector((1.0, 3.4, 0.35)), tree + Vector((1.5, 4.9, 0.3))], [0.4, 0.3, 0.24, 0.15, 0.03], lambda t, s: 'AshBark' if s % 2 else 'RootDark', 6, 8, 30)
for (p, q, e, r) in (((0.55, 1.5, 0.05), (1.8, 2.3, 0.9), (2.6, 3.4, 1.3), 0.15), ((0.95, 2.6, 0.1), (0.2, 3.6, -0.8), (-0.3, 4.7, -1.1), 0.12), ((1.0, 3.3, 0.3), (2.1, 4.0, -0.3), (3.0, 4.8, -0.5), 0.1), ((0.8, 1.9, 0.0), (1.9, 2.4, -0.9), (3.0, 2.8, -1.4), 0.12), ((1.3, 4.0, 0.3), (0.9, 5.0, 0.9), (0.9, 5.8, 1.2), 0.07)): corpo.tube([tree + Vector(p), tree + Vector(q), tree + Vector(e)], [r, r * 0.6, 0.015], 'AshBark', 4, 5, 40)
for i in range(5): root(corpo, tree + Vector((0.1, -0.3, 0)), (math.cos(i * 1.3), -0.5, math.sin(i * 1.3)), 1.7, 0.14, 210 + i, 'RootDark', 4, 0.5)

vine(corpo, [(-2.4, 6.0, front + 0.45), (-2.5, 4.4, front + 0.5), (-2.75, 2.8, front + 0.4)], 0.05, leaves=8, seed=5)
vine(corpo, [(-3.0, walkY, -2.35), (-2.5, 3.4, -1.15), (-2.45, 2.2, -1.2)], 0.05, leaves=5, seed=6)
vine(corpo, [(5.75, 4.9, -5.5), (5.85, 3.4, -5.3), (5.8, 1.8, -5.6)], 0.06, leaves=9, seed=7)
vine(corpo, [(-5.75, 4.8, 2.5), (-5.8, 3.2, 2.6), (-5.75, 1.7, 2.3)], 0.06, leaves=9, seed=8)
vine(corpo, [(2.6, keepY - 0.1, back - 0.2), (2.7, 7.4, back - 0.15), (2.4, 5.7, back - 0.2)], 0.05, leaves=8, seed=9)
for i, (x, y, z, w, d) in enumerate(((-4.8, walkY + 0.1, -4.2, 0.9, 1.3), (4.7, walkY + 0.1, -4.6, 1.0, 1.4), (-2.0, floorY + 0.03, 2.2, 1.0, 0.8), (2.3, floorY + 0.03, -1.4, 1.4, 1.1), (3.1, keepY + 0.09, -5.9, 0.9, 0.7), (-2.6, gateY + 0.1, 3.6, 1.1, 0.8))): corpo.rock((x, y, z), (w, 0.16, d), 300 + i, mossy if i % 2 else 'CavernGrass', (0, i * 40, 0), 5, 0)
for i, (x, y, z, n, w, h) in enumerate(((-5.72, 4.55, -4.6, (-1, 0, 0), 1.3, 1.4), (-5.72, 4.55, -0.9, (-1, 0, 0), 0.9, 1.0), (5.72, 4.55, -4.0, (1, 0, 0), 1.2, 1.3), (-2.6, 4.5, back - 0.16, (0, 0, -1), 1.3, 1.5), (4.6, 4.5, back - 0.16, (0, 0, -1), 1.1, 1.2), (-2.9, keepY - 0.3, back - 0.25, (0, 0, -1), 1.2, 1.3), (1.7, keepY - 0.3, back - 0.25, (0, 0, -1), 1.0, 1.1), (-4.15, keepY - 0.3, -3.6, (-1, 0, 0), 1.1, 1.3), (4.15, keepY - 0.3, -5.4, (1, 0, 0), 1.2, 1.2), (-3.75, 8.1, turretZ + 2.02, (0, 0, 1), 0.9, 0.6))): drip(corpo, (x, y, z), n, w, h, mossy if i % 3 == 0 else mossDark, 330 + i)

for x in (-3.3, -1.9, -0.6):
    corpo.rod((x, -0.1, back - 1.35), (x, 4.6, back - 1.35), 0.045, 0.045, 'MetalPlateDark', 4)
    corpo.rod((x, 2.35, back - 0.1), (x, 2.35, back - 1.4), 0.04, 0.04, 'MetalPlateDark', 4)
for y in (1.1, 2.35, 3.7): corpo.rod((-3.4, y, back - 1.35), (-0.5, y, back - 1.35), 0.04, 0.04, 'MetalPlateDark', 4)
corpo.box((-1.95, 2.45, back - 0.78), (3.0, 0.08, 1.15), 'MetalPlate', bevel=0.0)
corpo.box((-1.95, 2.45, back - 1.38), (3.0, 0.2, 0.05), 'Hazard', bevel=0.0)
corpo.box((-1.2, 2.78, back - 0.75), (0.7, 0.55, 0.6), 'ClothOrange', bevel=0.05)
corpo.box((-3.3, 4.75, back - 1.35), (0.5, 0.34, 0.3), 'MetalDark', (18, 14, 0), 0.0)
b.part('Janelas2', 'Corpo', (0, 0, 0)).glow.box((-3.33, 4.69, back - 1.52), (0.4, 0.24, 0.04), 'Flash', (18, 14, 0), 0.0)
corpo.rod((-3.3, 4.6, back - 1.3), (-2.0, 3.6, back - 0.2), 0.025, 0.025, 'Rubber', 4)
extrude(corpo, [(-0.42, -0.28), (0.42, -0.28), (0.42, 0.28), (-0.42, 0.28)], 0.03, Matrix.Translation((-0.6, 3.2, back - 0.2)) @ aim((0, 0, -1)), 'Paper', 'MetalDark')

grate = b.part('Grade', 'Corpo', (0, floorY, 5.6))
steel = 'HollowSteel'
for i in range(5):
    x = -1.72 + i * 0.86
    top = spring + math.sqrt(max(0.0, half * half - x * x)) - 0.05
    grate.box((x, (floorY + 1.05 + top) / 2, 5.6), (0.24, top - floorY - 1.05, 0.2), iron, bevel=0.0)
    grate.tube([(x, floorY + 1.15, 5.6), (x, floorY + 0.8, 5.6), (x, floorY - 0.02, 5.62)], [0.2, 0.27, 0.0], lambda t, s: iron if t < 0.4 else (steel if s % 2 else ironLight), 4, 0, 0)
for y in (2.3, 3.15, 4.0, 4.75):
    reach = half - 0.08 if y < spring else math.sqrt(max(0.1, half * half - (y - spring) ** 2)) - 0.06
    grate.box((0, y, 5.6), (reach * 2, 0.18, 0.16), iron, bevel=0.0)
    for x in (-1.72, 0, 1.72):
        if abs(x) < reach: grate.rivet((x, y, 5.7), (0, 0, 1), 0.09, ironLight)

bridge = b.part('Ponte', 'Corpo', hinge)
length, side = 7.0, 2.1
planks = (woodDark, 'BarkDark', 'DeadWood', woodDark, 'BarkDark', 'DeadWood')
for i in range(6): bridge.box((-side + (i + 0.5) * side / 3, floorY + 0.02, hinge.z + length * 0.5 + 0.02 * (i % 2)), (side / 3 * 0.95, 0.24, length - 0.14 * ((i * 5) % 3)), planks[i], bevel=0.0)
for z in (0.5, 2.6, 4.6, 6.45):
    bridge.box((0, floorY + 0.02, hinge.z + z), (side * 2 + 0.1, 0.32, 0.32), iron, bevel=0.0)
    for x in (-1.85, -1.2, 1.2, 1.85): bridge.rivet((x, floorY + 0.19, hinge.z + z), (0, 1, 0), 0.08, ironLight)
for s in (-1, 1): bridge.ring((s * 1.95, floorY + 0.3, hinge.z + 6.45), (1, 0, 0), 0.22, 0.055, iron, 8, 4, 0)
for i in range(5): bridge.tube([(-1.76 + i * 0.88, floorY + 0.02, hinge.z + length - 0.1), (-1.76 + i * 0.88, floorY + 0.02, hinge.z + length + 0.12), (-1.76 + i * 0.88, floorY + 0.12, hinge.z + length + (0.95 if i in (0, 4) else 0.7))], [0.2, 0.24, 0.0], lambda t, s: iron if t < 0.4 else (steel if s % 2 else ironLight), 4, 0, 0)
tongue = []
for v in np.linspace(0, 1, 9):
    z = hinge.z - 0.12 + v * (length - 1.1)
    y = floorY + 0.24 + 0.05 * math.sin(v * 11)
    w = 1.05 * (1 - 0.25 * max(0, v - 0.75) * 4)
    tongue.append([Vector((x * w, y, z + (0.3 * abs(x) - (0.35 if x == 0.72 else 0) if v > 0.99 else 0))) for x in (-1, -0.8, -0.3, 0.3, 0.72, 1)])
cloth(bridge, tongue, lambda t, u, r, c: 'AgedGold' if c in (0, 4) else ('CastleBannerDark' if r % 2 else 'CastleBanner'), 0.05, 30, lambda p: Vector((0, 1, 0)))

link = b.part('Elo', None, (0, 0, 0), local=True, prop=True)
for i in range(3): link.ring((0, 0, i * 0.4 + 0.2), (1, 0, 0) if i % 2 else (0, 1, 0), (0.26, 0.13), 0.065, iron if i % 2 else ironLight, 8, 3, 0)

for s, name in ((-1, 'E'), (1, 'D')):
    leaf = b.part('Porta' + name, 'Corpo', (s * 1.2, floorY, -2.7))
    shape = [(0.02, floorY), (1.18, floorY), (1.18, 3.1)] + [(1.2 * math.cos(math.radians(a)), 3.1 + 1.2 * math.sin(math.radians(a))) for a in (30, 60)] + [(0.02, 4.28)]
    outline = [(x * s, y) for x, y in shape]
    extrude(leaf, outline[::-1] if s < 0 else outline, 0.16, Matrix.Translation((0, 0, -2.78)), woodDark, 'BarkDark')
    for y in (1.6, 2.6, 3.5): leaf.box((s * 0.62, y, -2.6), (1.06, 0.15, 0.08), iron, bevel=0.0)
    for x in (0.35, 0.7, 1.05): leaf.box((s * x, 2.5, -2.61), (0.035, 2.7, 0.03), 'Black', bevel=0.0)
    for y in (2.1, 3.05): leaf.glow.box((s * 0.03, y, -2.64), (0.07, 0.85, 0.05), 'LumeCyan', bevel=0.0)
    leaf.ring((s * 0.3, 2.35, -2.56), (0, 0, 1), 0.15, 0.03, 'AgedGold', 8, 4, 0)

heart = b.part('Coracao', 'Corpo', (0, 2.95, -4.4))
c = heart.pivot
for i, (d, r, l) in enumerate((((0.05, 1, 0), 0.62, 1.25), ((0, -1, 0.05), 0.6, 1.35), ((1, 0.35, 0.2), 0.4, 0.95), ((-1, 0.4, -0.1), 0.42, 1.0), ((0.5, -0.55, 0.8), 0.36, 0.9), ((-0.55, -0.4, 0.85), 0.36, 0.95), ((0.2, 0.5, 1), 0.38, 0.9), ((0.4, 0.3, -1), 0.36, 0.9), ((-0.5, 0.1, -1), 0.36, 0.9), ((0.9, -0.45, -0.3), 0.34, 0.85), ((-0.95, -0.4, -0.3), 0.34, 0.85))): heart.glow.crystal(c, d, r, l, ['LumeCyan', 'LumeWhite', 'LumeBlue'] if i % 2 else ['LumeWhite', 'LumeCyan', 'LumeCyan'], 'LumeWhite', 6, 0.2, i * 0.7)
for q in range(5):
    a = q * 2 * math.pi / 5 + 0.3
    top, low = c + Vector((math.cos(a) * 0.35, 1.45, math.sin(a) * 0.35)), c + Vector((math.cos(a + 0.7) * 0.3, -1.4, math.sin(a + 0.7) * 0.3))
    heart.tube([top, c + Vector((math.cos(a) * 1.05, 0.62, math.sin(a) * 1.05)), c + Vector((math.cos(a + 0.35) * 1.12, -0.4, math.sin(a + 0.35) * 1.12)), low], [0.13, 0.09, 0.09, 0.12], 'RootDark' if q % 2 else 'AshBark', 5, 8, 40)
heart.ring(c + Vector((0, 1.42, 0)), (0, 1, 0), 0.34, 0.09, iron, 8, 4, 0)
heart.rod(c + Vector((0, 1.4, 0)), c + Vector((0, 2.3, 0)), 0.06, 0.06, iron, 5)

pole = Vector((-inner + 0.1, keepY + 0.6, -6.45))
corpo.rod(pole, pole + Vector((-0.25, 6.4, -0.2)), 0.1, 0.05, woodDark, 6)
corpo.ball(pole + Vector((-0.26, 6.5, -0.21)), 0.16, 'AgedGold', detail=0, crease=0)
top = pole + Vector((-0.23, 6.0, -0.19))
flag = [[top + Vector((0.16 * math.sin(v * 6), -0.1 - 2.0 * u + 0.4 * v * v * (0.5 - u), -4.4 * v)) for v in np.linspace(0, 1, 7)] for u in (0, 0.33, 0.66, 1)]
for row, line in enumerate(flag):
    if row in (1, 2): line[-1] = line[-1] + Vector((0, 0, 0.6 if row == 1 else 0.2))
banner(b, 'Bandeira', 'Corpo', flag, (0, 2, 4, 6), lambda t, u, r, c: 'AgedGold' if r == 1 and c == 0 else ('CastleBanner' if r != 2 else 'CastleBannerDark'), 0.05, lambda p: Vector((1, 0, 0)))


def drum(geo, shine, y0, y1, r, seed, windows=(), sides=12, glowing=None, base=stone):
    geo.lathe([(r - 0.16, y0), (r, y0 + 0.13), (r, y1 - 0.13), (r - 0.16, y1)], lambda i, s: ('CavernRockLight' if i == 0 else light if i == 2 else base if (s * 7 + seed) % 4 else dark), sides, 0)
    blocked = []
    for yaw in windows:
        n = way(yaw)
        m = Matrix.Translation(n * (r * math.cos(math.pi / sides) + 0.01)) @ aim(n)
        y = (y0 + y1) / 2 - 0.45
        extrude(geo, arch(0.42, y, y + 0.6, 6, 0.35), 0.05, m, 'Black', back=False)
        ringStones(geo, m, 0.42, y + 0.6, 0.18, 0.2, (light, stone), 5, 0.35, 1.3, y)
        extrude(glowing or shine, arch(0.34, y + 0.05, y + 0.6, 6, 0.35), 0.04, m @ Matrix.Translation((0, 0, 0.045)), 'TorchGlow', back=False)
        blocked.append(90 - yaw)
    roundMasonry(geo, (0, 0, 0), r, y0 + 0.14, y1 - 0.14, sides, seed, 0.41, 0.09, None, (light, dark, stone, 'StoneBlock', 'Concrete', dark, 'CavernRockLight'), lambda a, y: any(abs((a - q + 180) % 360 - 180) < 30 for q in blocked))
    pick = random.Random(seed + 5)
    for i in range(2):
        s = pick.randrange(sides)
        a = (s + 0.5) * 2 * math.pi / sides
        if any(abs((math.degrees(a) - q + 180) % 360 - 180) < 30 for q in blocked): continue
        n = Vector((math.cos(a), 0, math.sin(a)))
        p = n * r * math.cos(math.pi / sides)
        across = Vector((-n.z, 0, n.x))
        crack(shine, wander(p + Vector((0, y0 + 0.1, 0)) + across * pick.uniform(-0.2, 0.2), p + Vector((0, y0 + (y1 - y0) * pick.uniform(0.55, 0.85), 0)) + across * pick.uniform(-0.25, 0.25), 5, 0.12, seed + i, n), 0.13, 'LumeCyan', n, 0.1)


def seam(shine, y, r, seed, sides=12):
    pick = random.Random(seed)
    for s in range(sides):
        if pick.random() < 0.3: continue
        a0, a1 = s * 2 * math.pi / sides, (s + 1) * 2 * math.pi / sides
        h0, h1 = pick.uniform(0.03, 0.1), pick.uniform(0.03, 0.1)
        p0, p1 = Vector((math.cos(a0) * r, y, math.sin(a0) * r)), Vector((math.cos(a1) * r, y, math.sin(a1) * r))
        up0, up1 = Vector((0, h0, 0)), Vector((0, h1, 0))
        shine.mesh([p0 - up0, p1 - up1, p1 + up1, p0 + up0], [(3, 2, 1, 0)], 'LumeCyan' if pick.random() < 0.7 else 'LumeWhite', 0)


def marrow(geo, shine, y, up, r, seed):
    pick = random.Random(seed)
    s = 1 if up else -1

    def disc(target, radius, lift, color, sides, wobble):
        ring = [Vector((math.cos(i * 2 * math.pi / sides) * radius * (1 + pick.uniform(-wobble, wobble)), y + lift * s, math.sin(i * 2 * math.pi / sides) * radius * (1 + pick.uniform(-wobble, wobble)))) for i in range(sides)]
        target.mesh(ring, [tuple(range(sides))[::-s]], color, 0)

    disc(geo, r * 0.68, 0.015, 'CavernRockDark', 9, 0.09)
    disc(shine, r * 0.36, 0.03, 'LumeCyan', 7, 0.16)
    disc(shine, r * 0.19, 0.042, 'LumeWhite', 5, 0.14)
    for i in range(3):
        a = i * 2.1 + pick.uniform(-0.4, 0.4)
        line = [Vector((math.cos(a + pick.uniform(-0.16, 0.16)) * r * q, y, math.sin(a + pick.uniform(-0.16, 0.16)) * r * q)) for q in (0.3, 0.52, 0.72, 0.9)]
        crack(shine, line, 0.15, 'LumeCyan', (0, s, 0), 0.028)


def foot(geo, shine, seed, sole=False):
    pick = random.Random(seed)
    geo.lathe([(2.1, -8.5), (2.4, -8.25), (2.28, -7.6), (1.95, -6.8), (1.72, -6.6)], lambda i, s: ('CavernRockLight', dark, stone, dark)[min(i, 3)] if (s + i) % 4 else stone, 12, 0)
    roundMasonry(geo, (0, 0, 0), lambda y: 2.3 - (y + 8.0) * 0.27, -8.1, -6.8, 12, seed + 9, 0.35, 0.1, 3)
    for i, yaw in enumerate((-40, 0, 40, 95, 140, 180, 220, 265)):
        n = way(yaw)
        toe = i < 3
        size = Vector((1.45, 1.2, 2.1)) if toe else Vector((1.3, 0.95, 1.2))
        geo.rock(n * (2.5 if toe else 2.1) + Vector((0, -8.75 + size.y * 0.42, 0)), size, seed + i, lambda f: (mossy if pick.random() < 0.6 else light) if f.normal.y > 0.8 else 'CavernRockDark' if f.normal.y < -0.3 else dark if i % 2 else 'CavernRock', (pick.uniform(-6, 6), yaw, pick.uniform(-6, 6)), 7, 0, chop=0.24)
        if toe:
            tip = n * 3.35 + Vector((0, -8.32, 0))
            geo.fang(tip, n + Vector((0, 0.12, 0)), 0.3, 1.15, 'HollowSteelDark', (0, -0.55, 0), 5, 'HollowSteel', 4)
    geo.lathe([(2.0, -8.5), (1.7, -8.72), (0.4, -8.75)], 'Soil', 10, 0)
    if sole:
        crack(shine, wander((-1.5, -8.72, -0.5), (1.3, -8.72, 0.7), 7, 0.3, seed + 50, (0, -1, 0)), 0.24, 'LumeCyan', (0, -1, 0), 0.05)
        for i in range(4): root(geo, (math.cos(i * 1.6 + 0.4) * 1.15, -8.6, math.sin(i * 1.6 + 0.4) * 1.15), (math.cos(i * 1.6 + 0.4) * 0.5, -1, math.sin(i * 1.6 + 0.4) * 0.5), 1.1, 0.13, seed + 40 + i, 'RootDark', 3, 0.2)
    for i in range(3):
        a = i * 2.0 + pick.uniform(-0.3, 0.3)
        root(geo, (math.cos(a) * 2.1, -7.9, math.sin(a) * 2.1), (math.cos(a), -0.35, math.sin(a)), 1.7, 0.14, seed + 20 + i, 'RootDark', 4, 0.4)
    for i in range(3):
        a = i * 2.1 + 0.6
        shard(shine, (math.cos(a) * 1.95, -7.7, math.sin(a) * 1.95), (math.cos(a), 0.9, math.sin(a)), 0.18, 0.9, seed + i)


def capital(geo, seed, broken):
    geo.lathe([(1.68, 0.95), (1.8, 1.05), (1.8, 1.5), (2.24, 1.95), (2.24, 2.32), (1.85, 2.32)], lambda i, s: ('CavernRockLight', stone, dark, light, stone)[min(i, 4)], 12, 0)
    corbels(geo, (0, 0, 0), 1.8, 1.62, 12, (0.36, 0.5, 0.36))
    geo.lathe([(2.0, 2.3), (0.05, 2.34)], stone, 12, 0)


pieces = ((-8.75, -6.6), (-6.5, -4.9), (-4.8, -3.2), (-3.1, -1.5), (-1.4, 0.85), (0.95, 3.2))
girth = (0, 1.86, 1.76, 1.72, 1.95)
for index, (x, z, yaw) in legs.items():
    label = str(index)
    out = way(yaw)
    knee = Vector((x, 0, z)) + out * spreadOut + Vector((0, kneeY, 0))
    beam = b.part('Arco' + label, 'Corpo', (x, hipY, z), local=True, rest=aim(out * spreadOut + Vector((0, kneeY - hipY, 0))))
    wideB = 0.78
    profile = [(0.0, 1.0), (1.0, 0.8), (thigh / 2, 0.7), (thigh - 1.0, 0.8), (thigh, 1.0), (thigh, -1.6), (thigh - 0.8, -1.25), (thigh - 1.6, -0.62), (thigh / 2, -0.3), (1.6, -0.62), (0.8, -1.25), (0.0, -1.6)]
    m = Matrix(((0, 0, 1, -wideB), (0, 1, 0, 0), (1, 0, 0, 0), (0, 0, 0, 1)))
    extrude(beam, profile[::-1], wideB * 2, m, stone, lambda i: ('CavernRockLight', stone, dark)[i % 3])
    for s in (-1, 1):
        for i in range(7):
            t = 0.75 + i * (thigh - 1.5) / 6
            bow = abs(t - thigh / 2) / (thigh / 2)
            low = -0.3 - 1.0 * bow ** 1.8
            plate(beam, (s * wideB, low + 0.34, t), (s, 0, 0), 0.62, 0.62, 0.1, (light, stone, dark, 'CavernRockLight')[(i + index) % 4], roll=(-1 if s > 0 else 1) * (t - thigh / 2) * 14)
            if i % 2 == 0: plate(beam, (s * wideB, 0.5, t + 0.2), (s, 0, 0), 0.7, 0.32, 0.07, (dark, stone)[i % 4 // 2])
        beam.box((s * (wideB - 0.12), 0.98, thigh / 2), (0.24, 0.42, thigh - 0.9), stone, bevel=0.0)
        for i in range(4): merlon(beam, (s * (wideB - 0.12), 1.15, 1.0 + i * (thigh - 2.0) / 3), 0.5, 0.42, 0.28, 90, stone, light if i % 3 else mossy)
        crack(beam.glow, wander((s * (wideB + 0.01), 0.35, 0.5), (s * (wideB + 0.01), 0.1, thigh - 0.5), 9, 0.2, 400 + index * 3 + s, (s, 0, 0)), 0.13, 'LumeCyan', (s, 0, 0), 0.09)
    for t in (0.55, thigh - 0.75):
        for s in (-1, 1): beam.glow.box((s * wideB, -0.3, t), (0.06, 1.7, 0.13), 'LumeCyan', (0, 0, 0), 0.0)
    vine(beam, [(0.4, -0.35, 2.3), (0.5, -1.2, 2.5), (0.35, -2.1, 2.4)], 0.05, leaves=6, seed=500 + index)
    if index % 2: vine(beam, [(-0.5, -0.4, 3.6), (-0.6, -1.1, 3.5), (-0.5, -1.7, 3.6)], 0.045, leaves=5, seed=510 + index)

    tall = b.part('Torre' + label, None, knee, local=True)
    if index < 2:
        for p, (y0, y1) in enumerate(pieces):
            centre = Vector((0, (y0 + y1) / 2, 0))
            part = b.part('Tambor%d%d' % (index, p), 'Torre' + label, centre, local=True)
            if index == 1: continue
            holder, shine = Geo(), Geo()
            if p > 0: marrow(holder, shine, y0, False, 1.7, 670 + p)
            if p < 5: marrow(holder, shine, y1, True, 1.7, 680 + p)
            if p == 0: foot(holder, shine, 600, True)
            elif p < 4: drum(holder, shine, y0, y1, girth[p], 610 + p * 7, ((20, 190) if p == 1 else (75, 230) if p == 3 else (-35,)), base=dark if p == 1 else stone)
            elif p == 4:
                drum(holder, shine, y0, y1, girth[4], 640, ())
                for yy in (-0.95, 0.45): holder.lathe([(2.02, yy - 0.12), (2.1, yy), (2.02, yy + 0.12)], light, 12, 0)
            else:
                capital(holder, 650, True)
                crown(holder, (0, 0, 0), 2.0, 2.3, 10, 0.66, 0.95, 0.42, 650, 0.22, start=0.0)
                drip(holder, (0.3, 1.9, 2.18), (0.1, 0, 1), 1.0, 1.1, mossDark, 7)
            if p < 5: seam(shine, y1 + 0.05, 1.7, p)
            part.put(holder, Matrix.Translation(-centre))
            part.glow.put(shine, Matrix.Translation(-centre))
        continue
    lamp = b.part('Luzes' + label, 'Torre' + label, (0, 0, 0), local=True)
    foot(tall, tall.glow, 700 + index * 20)
    for p in range(1, 5):
        y0, y1 = pieces[p]
        drum(tall, tall.glow, y0, y1, girth[p], 720 + index * 40 + p * 7, ((0,), (100, -60), (20,), ())[p - 1], glowing=lamp.glow, base=dark if p == 1 else stone)
        seam(tall.glow, y0 - 0.05, 1.7, p + index)
    for yy in (-0.95, 0.45): tall.lathe([(2.02, yy - 0.12), (2.1, yy), (2.02, yy + 0.12)], light, 12, 0)
    seam(tall.glow, 0.9, 1.7, 2)
    capital(tall, 660, False)
    drip(tall, (-0.4, 1.9, 2.18), (-0.1, 0, 1), 1.1, 1.3, mossDark, 8 + index)
    if index == 2:
        tileRoof(tall, (0, 2.3, 0), 2.45, 5.2, 7, 10, 81, {(3, 2), (4, 2)}, 0.08, bend=(-0.2, 0, 0.35), flare=0.82)
        tall.ball((-0.2, 7.7, 0.35), 0.17, 'AgedGold', detail=0, crease=0)
        tall.rod((-0.2, 7.4, 0.35), (-0.25, 8.9, 0.45), 0.05, 0.02, iron, 4)
    else:
        tileRoof(tall, (0, 2.3, 0), 2.45, 4.8, 6, 10, 82, {(r, s) for r in range(6) for s in range(10) if (s in (0, 1, 2) and r > 0) or (s in (3, 9) and r > 1) or r > 3 or (s in (4, 8) and r > 2)}, 0.1)
        for a in range(10):
            ang = a * 2 * math.pi / 10
            reach = (1.0, 0.55, 0.8, 0.42, 1.0, 0.7, 0.9, 0.5, 0.75, 0.35)[a]
            p, q = Vector((math.cos(ang) * 2.3, 2.35, math.sin(ang) * 2.3)), Vector((0, 7.0, 0))
            tall.rod(p, p.lerp(q, reach), 0.08, 0.055, woodDark if a % 2 else 'DeadWood', 4)
        for r in (1.75, 1.15): tall.ring((0, 2.35 + (2.3 - r) * 2.0, 0), (0, 1, 0), r, 0.05, woodDark, 10, 4, 0)

for s, name in ((-1, 'E'), (1, 'D')):
    owner = 'Tambor05' if s < 0 else 'Tambor15'
    base = b.part('Balista' + name, owner, (0, 0.25, 0), local=True)
    arm = b.part('Arma' + name, 'Balista' + name, (0, 0.95, 0), local=True)
    dart = b.part('Virote' + name, 'Arma' + name, (0, 0.34, 0.55), local=True)
    if s > 0: continue
    base.lathe([(0.85, 0), (0.85, 0.14), (0.5, 0.2), (0.34, 0.75)], lambda i, k: (iron, woodDark, 'BarkDark')[min(i, 2)], 8, 0)
    for q in (-1, 1): base.box((q * 0.4, 0.72, 0), (0.14, 0.75, 0.55), woodDark, bevel=0.0)
    arm.box((0, 0, 0.35), (0.48, 0.34, 3.5), woodDark, bevel=0.04)
    arm.box((0, 0.19, 0.35), (0.22, 0.08, 3.4), 'HollowSteelDark', bevel=0.0)
    arm.box((0, 0.02, 1.85), (1.3, 0.48, 0.46), iron, bevel=0.05)
    arm.ring((0, 0, -1.45), (1, 0, 0), 0.36, 0.06, iron, 8, 4, 0)
    for q in (-1, 1):
        arm.tube([(q * 0.55, 0.08, 1.85), (q * 1.45, 0.08, 1.72), (q * 2.25, 0.08, 1.05)], [0.2, 0.16, 0.08], lambda t, k: ironLight if t > 0.7 else 'BarkDark', 6, 5, 30)
        arm.rod((q * 2.22, 0.08, 1.08), (0, 0.22, -0.8), 0.03, 0.03, 'Rope', 4)
    bolt(dart, 4.2, 0.13)
    dart.glow.lathe([(0.17, 0), (0.22, 0.05), (0.17, 0.1)], 'LumeCyan', 6, 0, Matrix.Translation((0, 0, 1.15)) @ Matrix.Rotation(math.radians(90), 4, 'X'))


def sentinel(index, at, yaw):
    base = b.part('Sentinela%d' % index, 'Corpo', at, rest=(0, yaw, 0), local=True)
    arm = b.part('Braco%d' % index, 'Sentinela%d' % index, (0.42, 1.5, 0), local=True)
    head = b.part('Elmo%d' % index, 'Sentinela%d' % index, (0, 1.72, 0.02), local=True)
    if index: return
    base.box((0, 0.12, 0), (0.95, 0.24, 0.8), dark, bevel=0.0)
    base.lathe([(0.42, 0.2), (0.36, 0.6), (0.3, 0.95), (0.44, 1.25), (0.42, 1.55), (0.16, 1.7)], lambda i, k: (stone, dark, stone, light, stone)[min(i, 4)], 8, 0, squash=0.75)
    for q in (-1, 1): base.ball((q * 0.44, 1.52, 0), (0.22, 0.17, 0.22), light, detail=0, crease=0)
    base.tube([(-0.5, 1.45, 0), (-0.58, 1.1, 0.15), (-0.4, 0.9, 0.36)], [0.13, 0.11, 0.1], stone, 6, 0, 0)
    extrude(base, [(-0.34, 0.42), (-0.34, -0.15), (0, -0.55), (0.34, -0.15), (0.34, 0.42)], 0.09, Matrix.Translation((-0.42, 0.85, 0.42)) @ turn((0, -12, 0)), dark, light)
    arm.tube([(0, 0, 0), (0.08, -0.32, 0.05), (0.02, -0.62, 0.16)], [0.13, 0.11, 0.1], stone, 6, 0, 0)
    arm.rock((0.02, -0.78, 0.2), (0.62, 0.55, 0.6), 91, dark, (10, 20, 0), 7, 0)
    head.lathe([(0.24, 0), (0.27, 0.12), (0.26, 0.34), (0.13, 0.5), (0.02, 0.56)], lambda i, k: light if i == 3 else stone, 8, 0)
    head.box((0, 0.19, 0.24), (0.34, 0.09, 0.07), 'Black', bevel=0.0)
    head.box((0, 0.55, 0), (0.06, 0.3, 0.42), light, bevel=0.0)
    head.glow.box((0, 0.19, 0.28), (0.3, 0.05, 0.02), 'LumeCyan', bevel=0.0)


sentinel(0, (-turretX, turretY + 0.1, turretZ), -8)
sentinel(1, (3.1, gateY + 0.08, 3.5), 14)
sentinel(2, (2.9, keepY + 0.08, back + 0.85), 160)

stuck = b.part('VirotePreso', None, (-4, 0, 0), local=True, prop=True)
bolt(stuck, 5.2, 0.17)
stuck.glow.lathe([(0.23, 0), (0.3, 0.07), (0.23, 0.14)], 'LumeCyan', 6, 0, Matrix.Translation((0, 0, 1.35)) @ Matrix.Rotation(math.radians(90), 4, 'X'))
for i, (dx, r, l) in enumerate(((0.6, 0.14, 0.6), (-0.4, 0.16, 0.8), (0.1, 0.14, 0.55))): shard(stuck.glow, (0.05 * i - 0.05, 0.1, 0.2 + i * 0.5), (dx, 1, 0.2), r, l, 60 + i)
debris = b.part('Entulho', None, (0, 0, 0), local=True, prop=True)
debris.rock((0, 0, 0), (1.5, 1.2, 1.35), 951, lambda f: light if f.normal.y > 0.7 else stone if f.normal.y > -0.2 else dark, (8, 20, 0), 8, 0)
for i in range(4): plate(debris, (math.cos(i * 1.7) * 0.5, math.sin(i * 1.1) * 0.35, 0.58 if i % 2 else -0.56), (0, 0, 1 if i % 2 else -1), 0.5, 0.34, 0.1, dark)
crack(debris.glow, wander((-0.6, 0.15, 0.69), (0.6, -0.1, 0.69), 6, 0.12, 5), 0.12)

loose = b.part('Destrocos', 'Corpo', (0, -1.0, -0.3))
for i in range(11):
    a = i * 2 * math.pi / 11 + rng.uniform(-0.15, 0.15)
    size = rng.uniform(0.35, 0.95)
    at = (math.cos(a) * rng.uniform(6.5, 7.9), -1.0 + rng.uniform(-1.6, 0.9), -0.3 + math.sin(a) * rng.uniform(7.2, 8.4))
    if i % 3 == 2: loose.box(at, (size, size * 0.55, size * 0.6), (stone, light, dark)[i % 2], (rng.uniform(-40, 40), rng.uniform(0, 180), rng.uniform(-40, 40)), 0.0)
    else: boulder(loose, at, (size * 1.2, size * 0.8, size), 700 + i, (0, 2, 1)[i % 3], (rng.uniform(-40, 40), rng.uniform(0, 90), 0), 6)
    if i % 4 == 0: shard(loose.glow, at, (rng.uniform(-1, 1), 1, rng.uniform(-1, 1)), 0.1, size * 0.9, i)

hull = b.part('Casco', None, (0, 0, 0), prop=True)


def solid(c, size, rot=(0, 0, 0)): hull.box(c, size, 'White', rot, 0.0)


solid((0, floorY - 0.75, -0.2), (2 * wide + 0.5, 1.5, 12.8))
solid((0, floorY - 0.4, 6.4), (mouth, 0.8, 0.7))
solid((-(wide + inner) / 2, (floorY + walkY) / 2, -1.8), (wide - inner, walkY - floorY, 9.6))
solid(((wide + inner) / 2, (floorY + walkY) / 2, -4.7), (wide - inner, walkY - floorY, 3.8))
solid(((wide + inner) / 2, 1.55, -0.4), (wide - inner, 1.1, 4.8))
solid(((wide + inner) / 2, 2.5, -2.3), (wide - inner, 2.4, 1.0))
solid(((wide + inner) / 2, 2.6, 2.1), (wide - inner, 3.0, 1.8))
solid((-wide + 0.2, walkY + 0.55, -1.8), (0.4, 1.1, 9.6))
solid((wide - 0.2, walkY + 0.55, -4.9), (0.4, 1.1, 3.4))
solid((0, walkY + 0.55, back + 0.2), (2 * wide, 1.1, 0.4))
for s in (-1, 1):
    solid((s * (half + wide) / 2, (floorY + gateY) / 2, 4.6), (wide - half, gateY - floorY, 3.2))
    solid((s * (wide - 0.2), gateY + 0.55, 4.1), (0.4, 1.1, 2.2))
    hull.lathe([(turretR, 0.2), (turretR, turretY)], 'White', 8, 0, Matrix.Translation((s * turretX, 0, turretZ)))
    solid((s * 1.85, 4.55, 4.6), (0.5, 1.6, 3.2), (0, 0, s * 40))
hull.lathe([(1.9, turretY), (1.9, turretY + 1.0)], 'White', 8, 0, Matrix.Translation((turretX, 0, turretZ)))
hull.lathe([(1.6, hipY + 1.4), (1.6, turretY)], 'White', 8, 0, Matrix.Translation((-turretX, 0, turretZ)))
solid((0, gateY - 0.4, 4.6), (mouth + 0.2, 0.8, 3.2))
solid((0, (gateY + 9.0) / 2, 5.62), (mouth + 0.4, 9.0 - gateY, 1.6))
for s in (-1, 1):
    solid((s * (1.25 + inner) / 2, (floorY + 4.4) / 2, -2.75), (inner - 1.25, 4.4 - floorY, 0.7))
    solid((s * (inner - 0.4), (floorY + keepY) / 2, -4.5), (0.8, keepY - floorY, 3.4))
    solid((s * inner, keepY + 0.6, -4.5), (0.42, 1.2, 4.4))
solid((0, (4.4 + keepY) / 2, -2.75), (2 * inner, keepY - 4.4, 0.7))
solid((0, (floorY + keepY) / 2, back + 0.4), (2 * inner, keepY - floorY, 0.8))
solid((0, keepY - 0.2, -4.5), (2 * inner, 0.4, 4.2))
solid((0, keepY + 0.6, back), (2 * inner, 1.2, 0.42))
solid((-0.85, keepY + 0.6, -2.3), (6.1, 1.2, 0.42))
extrude(hull, [(2.9, floorY - 0.4), (2.9, floorY), (-1.2, walkY), (-2.4, walkY), (-2.4, floorY - 0.4)], 1.4, Matrix(((0, 0, 1, -3.9), (0, 1, 0, 0), (1, 0, 0, 0), (0, 0, 0, 1))), 'White')
extrude(hull, [(-2.5, walkY - 0.6), (3.2, keepY - 0.6), (inner, keepY - 0.6), (inner, keepY), (3.2, keepY), (-2.5, walkY)], 1.2, Matrix.Translation((0, 0, -2.4)), 'White')
extrude(hull, [(0.0, walkY - 0.2), (0.0, walkY), (1.4, gateY), (1.4, walkY - 0.2)], wide - inner, Matrix(((0, 0, 1, -wide), (0, 1, 0, 0), (1, 0, 0, 1.6), (0, 0, 0, 1))), 'White')
for x in (-1.5, 1.5):
    for z in (-6.0, -3.0): solid((x, keepY + 1.75, z), (0.66, 3.5, 0.66))
solid((0, keepY + 4.4, -4.5), (3.7, 1.4, 3.7))
hull.lathe([(2.6, keepY + 4.9), (0.05, keepY + 8.6)], 'White', 4, 0, Matrix.Translation((0, 0, -4.5)))
for index, (x, z, yaw) in legs.items(): hull.lathe([(1.5, hipY - 1.7), (1.5, hipY + 1.45)], 'White', 8, 0, Matrix.Translation((x, 0, z)))
for r in range(5): corpo.box((-(wide + inner) / 2 - 0.05, walkY + 0.14 + r * 0.28, 1.75 + r * 0.28), (wide - inner - 0.3, 0.28, 0.3), (stone, dark, light)[r % 3], bevel=0.0)
for p, (y0, y1) in enumerate(pieces):
    part = b.part('CascoTambor%d' % p, None, (0, 0, 0), local=True, prop=True)
    r, tallness = (2.45, 1.9, 1.8, 1.8, 2.05, 2.24)[p], (y1 - y0) / 2
    part.lathe([(r, -tallness), (r if p else 1.8, tallness if p < 5 else 0.25)], 'White', 8, 0)

b.save()
mode = argument('tudo')
if mode != 'rapido': foto.album(b, mode)
