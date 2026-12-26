import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ABISMO_magia_kit import *

gold, bronze = 'AgedGold', 'AgedGoldDark'
pale, bone, bark = 'FungusStem', 'OldBone', 'CastleStoneDark'
night, navy = 'CastleRoofDark', 'CastleRoof'
steel, iron = 'HollowSteel', 'HollowSteelDark'
crimson, wine = 'CastleBanner', 'CastleBannerDark'


def cajado():
    heart = 384
    body = Peca('Corpo', smooth=34)

    def grain(shades, twist=0.22):
        return lambda i, k: shades[int(k + i * twist) % len(shades)]

    trunk = spline([(4, 3, -700), (-5, -4, -560), (6, 2, -420), (-4, 5, -290), (3, -3, -170), (0, 0, -80), (0, 0, 80), (-4, 3, 160), (3, 0, 232)], 8)
    radii = []
    for i, at in enumerate(trunk):
        z = at.z
        knot = 2.6 * math.exp(-((z + 420) / 26) ** 2) + 3.2 * math.exp(-((z + 230) / 22) ** 2) + 2.8 * math.exp(-((z - 150) / 24) ** 2)
        radii.append(mix(9.0, 14.6, smooth((z + 700) / 640)) + knot + 0.7 * math.sin(i * 1.7))
    body.sweep(pale, trunk, radii, sides=9, tint=grain((pale, pale, bone, pale, pale, bone, pale, 'CastleStoneLight', bone)))

    def vine(phase, low, high, turns, thick, color, lift=1.0):
        path = []
        count = int(18 * turns)
        for i in range(count + 1):
            k = i / count
            z = mix(low, high, k)
            j = min(range(len(trunk)), key=lambda n: abs(trunk[n].z - z))
            a = phase + turns * math.tau * k
            r = radii[j] + thick * 0.35 * lift
            path.append((trunk[j].x + math.cos(a) * r, trunk[j].y + math.sin(a) * r, z))
        body.sweep(color, path, [0.4] + [thick] * 6 + [0.5], sides=5, flat=0.75)

    vine(0.4, -660, -120, 3.2, 4.6, bone)
    vine(2.7, -600, -160, 2.3, 3.4, pale)
    vine(1.4, -560, -112, 2.7, 1.9, 'LumeCyan', 1.6)
    vine(0.9, 86, 226, 1.1, 5.0, bone)
    vine(3.6, 92, 238, 0.9, 2.2, 'LumeCyan', 1.6)

    for z, direction, length in ((-420, (1, 0.3, 0.5), 20), (-232, (-1, 0.2, 0.7), 26), (150, (0.8, -0.5, 0.8), 18)):
        way = Vector(direction).normalized()
        body.sweep(pale, spline([way * 9 + Vector((0, 0, z)), way * (12 + length * 0.5) + Vector((0, 0, z + 5)), way * (12 + length) + Vector((0, 0, z + 16))], 3), [8, 5.4, 3.4], sides=6, tint=lambda i, k: bone if k % 2 else pale)
        body.gem([bark], way * (12 + length) + Vector((0, 0, z + 16)), 3.6, 1.6, 1.6, sides=6)

    wind(body, navy, -80, 80, 17.6, 10, 2.4, core=night, bulge=0.06, seam=night)
    for z in (-86, 84):
        body.lathe([(z - 9, 12, bronze), (z - 9, 19, bronze), (z - 5, 22, gold), (z + 5, 22, gold), (z + 9, 19, bronze), (z + 9, 12, bronze), (z - 9, 12, bronze)], sides=10)
        for i in range(5):
            a = math.tau * i / 5 + 0.3
            body.gem([gold], (math.cos(a) * 21.5, math.sin(a) * 21.5, z), 3.4, 3.4, 3.4, sides=4)

    body.lathe([(-776, 0, bronze), (-742, 6, bronze), (-712, 12, gold), (-704, 15, gold), (-690, 15, bronze), (-684, 12, bronze), (-684, 0, bronze)], sides=8)
    for i in range(3):
        a = math.tau * i / 3
        leaf(body, gold, (math.cos(a) * 11, math.sin(a) * 11, -692), (math.cos(a) * 0.18, math.sin(a) * 0.18, 1), (math.cos(a), math.sin(a), 0), 44, 15, 2.4, 1.5, bronze)

    body.lathe([(214, 12, bronze), (218, 20, bronze), (224, 22, gold), (231, 19, gold), (236, 16, bronze), (250, 17, bronze), (262, 25, bronze), (274, 36, gold), (284, 42, gold), (290, 43.5, gold), (294, 41, gold), (292, 36, bronze), (282, 27, 'LumeBlueDeep'), (274, 14, 'LumeBlue'), (271, 0, 'LumeCyan')], sides=12)
    for i in range(6):
        a = math.tau * i / 6 + math.pi / 6
        out = Vector((math.cos(a), math.sin(a), 0))
        body.sweep(gold, spline([out * 40 + Vector((0, 0, 286)), out * 46 + Vector((0, 0, 300)), out * 41 + Vector((0, 0, 318))], 3), [3.6, 3.0, 0.4], sides=5)
        body.gem(['LumeCyan'], out * 31 + Vector((0, 0, 262)) + out * 2.5, 2.7, 4.6, 4.6, sides=4)

    crook = spline([(-6, 0, 196), (-30, 0, 222), (-66, 0, 262), (-94, 0, 326), (-102, 0, 396), (-82, 0, 468), (-32, 0, 516), (28, 0, 522), (76, 0, 492), (96, 0, 446), (84, 0, 410), (62, 0, 408)], 7)
    girth = ramp([13.5, 13.2, 13.0, 12.4, 11.8, 11.2, 10.4, 9.4, 7.8, 6.2, 4.4, 1.6], len(crook))
    body.sweep(pale, crook, girth, sides=8, flat=0.9, tint=grain((pale, bone, pale, pale, 'CastleStoneLight', pale, bone, pale)))
    vein = [Vector((at.x * 0.9 + (0 - at.x) * 0.02, -girth[i] * 0.92, at.z - (at.z - heart) * 0.018)) for i, at in enumerate(crook)][8:-10]
    body.sweep('LumeCyan', vein, [0.3] + [2.0] * 5 + [0.3], sides=4, flat=0.6)
    body.sweep('LumeCyan', [Vector((v.x, -v.y, v.z)) for v in vein], [0.3] + [2.0] * 5 + [0.3], sides=4, flat=0.6)
    twin = spline([(8, 0, 200), (34, 0, 228), (62, 0, 262), (80, 0, 306), (78, 0, 346), (62, 0, 366)], 6)
    body.sweep(pale, twin, ramp([11, 10.4, 9.6, 8, 5.4, 0.8], len(twin)), sides=7, flat=0.9, tint=grain((bone, pale, pale, bone)))

    for at, size in ((13, 16.2), (31, 14.8), (49, 12.6)):
        ahead = (crook[at + 1] - crook[at - 1]).normalized()
        body.ring(gold, crook[at], ahead, size, size - 6, 13, sides=10, bevel=2)
        body.ring(bronze, crook[at] + ahead * 9, ahead, size - 1.4, size - 6, 5, sides=10, bevel=1)
        body.ring(bronze, crook[at] - ahead * 9, ahead, size - 1.4, size - 6, 5, sides=10, bevel=1)
    for at, length, tilt in ((21, 40, 0.35), (45, 34, 0.5)):
        ahead = (crook[at + 1] - crook[at - 1]).normalized()
        out = (crook[at] - Vector((0, 0, heart))).normalized()
        base = crook[at] + out * girth[at] * 0.4
        end = base + out * length * 0.72 + ahead * length * tilt
        body.sweep(pale, spline([base, base + out * length * 0.4 + ahead * length * 0.12, end], 4), [girth[at] * 0.6, 5.2, 3.6], sides=6, tint=lambda i, k: bone if k % 3 == 0 else pale)
        body.gem([bark], end, 4.0, 1.8, 1.8, sides=6)
    for at, length in ((16, 40), (20, 50), (25, 58), (30, 60), (36, 58), (41, 52), (46, 46), (52, 36), (57, 26)):
        ahead = (crook[at + 1] - crook[at - 1]).normalized()
        out = (crook[at] - Vector((0, 0, heart))).normalized()
        for side in (-1, 1): leaf(body, gold, crook[at] + out * girth[at] * 0.7 + Vector((0, side * girth[at] * 0.45, 0)), ahead * 1.0 + out * 0.55 + Vector((0, side * 0.42, 0)), out + Vector((0, side * 0.8, 0)), length, length * 0.36, 2.6, 4, bronze)

    tip = crook[-1]
    body.gem([gold, bronze], tip, 6.2, 6, 6, sides=6, waist=2)
    link = tip + Vector((-2, 0, -8))
    for i in range(4):
        body.ring(gold, link + Vector((0, 0, -i * 8.4)), (1, 0, 0) if i % 2 else (0, 1, 0), 5.2, 3.2, 1.9, sides=8, bevel=0.4)
    body.gem(['LumeCyan', 'LumeBlue', 'LumeWhite'], link + Vector((0, 0, -44)), 5.6, 8, 15, sides=5)

    ring = spline([(-14, -15, 206), (0, -21, 212), (14, -15, 206), (20, 0, 208), (14, 15, 206), (0, 21, 212), (-14, 15, 206), (-20, 0, 208), (-14, -15, 206)], 4)
    body.sweep(wine, ring, 5.6, sides=6, flat=1.3)
    pieces = [body.finish()]

    cloth = Peca('Fita', (0, -20, 208), smooth=50)
    cloth.gem([crimson, wine], (0, -22, 208), 9.5, 8, 8, sides=6, waist=3)
    for x, length, sway, wide in ((-7, 176, -20, 19), (8, 132, 24, 16)):
        path = spline([(x * 0.3, -23, 206), (x + sway * 0.25, -34, 206 - length * 0.28), (x + sway * 0.9, -27, 206 - length * 0.6), (x + sway * 0.7, -36, 206 - length)], 6)
        ribbon(cloth, crimson, path, [8, wide, wide * 1.06, wide * 0.92], lambda t, s=sway: (math.sin(t * 5 + s) * 0.5, -1, 0), 1.6, wine)
        last, before = Vector(path[-1]), Vector(path[-2])
        ahead = (last - before).normalized()
        across = ahead.cross(Vector((0, -1, 0))).normalized()
        for side in (-1, 1): leaf(cloth, crimson, last + across * side * wide * 0.2 - ahead * 2, ahead + across * side * 0.22, (0, -1, 0), 22, wide * 0.52, 0.8, 0, wine)
        ribbon(cloth, gold, [last - ahead * 14, last - ahead * 9], wide * 0.95, (0, -1, 0), 2.4)
    pieces.append(cloth.finish())

    gem = Peca('Cristal', (0, 0, heart), smooth=1)
    tones = ['LumeCyan', 'LumeBlue', 'LumeWhite', 'LumeBlue', 'LumeTeal']
    quartz(gem, tones, (0, 0, heart - 50), (0, 0, 1), 25, 112, tip=0.42, root=0.3, lean=0.14, seed=5, waist=0.86)
    quartz(gem, tones, (9, 6, heart - 34), (0.42, 0.25, 1), 12, 58, sides=5, tip=0.4, root=0.2, seed=9)
    quartz(gem, tones, (-10, -4, heart - 30), (-0.5, -0.28, 1), 10, 48, sides=5, tip=0.4, root=0.2, seed=13)
    pieces.append(gem.finish())

    outer = Peca('Aro1', (0, 0, heart), smooth=30)
    hoop(outer, gold, (0, 0, heart), 64, 3.6, 7.6, sides=48, edge=bronze)
    for i in range(12):
        a = math.tau * i / 12
        at = Vector((math.cos(a) * 64, math.sin(a) * 64, heart))
        outer.block(gold if i % 3 else 'LumeCyan', at, (5 if i % 3 else 7, 5 if i % 3 else 7, 10.5 if i % 3 else 12), 1.2, (0, 0, math.degrees(a)))
    pieces.append(outer.finish())

    inner = Peca('Aro2', (0, 0, heart), smooth=30)
    hoop(inner, bronze, (0, 0, heart), 50, 3.0, 5.6, axis=(1, 0, 0), sides=40, start=22, end=338, edge=gold)
    lean = Vector((0, 0, 1)).rotation_difference(Vector((1, 0, 0))).to_matrix()
    for a in (22, 338): inner.gem([gold], Vector((0, 0, heart)) + lean @ Vector((math.cos(math.radians(a)) * 50, math.sin(math.radians(a)) * 50, 0)), 5, 5, 5, sides=6, waist=1.6)
    pieces.append(inner.finish())

    shards = Peca('Lascas', (0, 0, heart), smooth=1)
    for n in range(8):
        a = math.tau * n / 8 + 0.2
        lift = (12, -26, 30, -8, 20, -34, 4, 38)[n]
        size = (1.0, 0.7, 0.9, 0.62, 1.1, 0.8, 0.66, 0.74)[n]
        out = Vector((math.cos(a), math.sin(a), 0))
        quartz(shards, tones, out * (38 + (n % 3) * 3) + Vector((0, 0, heart + lift - 9 * size)), out * 0.35 + Vector((0, 0, 1)), 4.6 * size, 20 * size, sides=4, seed=20 + n, root=0.34, tip=0.45, waist=0.7)
    pieces.append(shards.finish())

    triangles(pieces)
    export('MAGIA/cajado_lume', pieces)
    if not photos: return
    shot('cajado_1inteiro', (900, -3000, -140), (0, 0, -140), width=1420, up=(0, 0, 1), size=(420, 760))
    shot('cajado_2cabeca', (0, -1500, 360), (0, 0, 360), width=430, up=(0, 0, 1))
    shot('cajado_3cabeca', (-1000, -900, 640), (0, 0, 350), width=430, up=(0, 0, 1), cave=True)
    shot('cajado_4costas', (900, 1200, 420), (0, 0, 340), width=460, up=(0, 0, 1))
    tilt = math.radians(52)
    local = lambda v: (v[0], v[1] * math.cos(tilt) - v[2] * math.sin(tilt), v[1] * math.sin(tilt) + v[2] * math.cos(tilt))
    eye = -Vector((190, -205, 350))
    shot('cajado_5mao', local(eye), local(eye + Vector((0, 0, 1000))), fov=52, up=local((0, 1, 0)), size=(1100, 760), cave=True)


def page_height(x):
    x = abs(x)
    rise = smooth(x / 30)
    return 3.5 + rise * (13.5 + 9.5 * math.exp(-((x - 34) / 40) ** 2) - 2.2 * smooth((x - 120) / 44))


def strip(p, color, points, wide, lift, along, side):
    bm = bmesh.new()
    index = p.color(color)
    rows = []
    for x, z in points:
        dx, dz = along
        rows.append([bm.verts.new((x - dz * wide / 2, page_height(x - dz * wide / 2) + lift, z + dx * wide / 2)), bm.verts.new((x + dz * wide / 2, page_height(x + dz * wide / 2) + lift, z - dx * wide / 2))])
    for i in range(1, len(rows)):
        face = bm.faces.new((rows[i - 1][0], rows[i][0], rows[i][1], rows[i - 1][1]))
        face.material_index = index
        face.normal_update()
        if face.normal.y < 0: face.normal_flip()
    p.merge(bm, recalc=False)


def stroke(p, color, a, b, wide=1.5, lift=0.45):
    a, b = Vector((a[0], a[1])), Vector((b[0], b[1]))
    way = b - a
    steps = max(1, int(abs(way.x) / 7) + 1)
    points = [(a.x + way.x * i / steps, a.y + way.y * i / steps) for i in range(steps + 1)]
    unit = way.normalized() if way.length > 0 else Vector((1, 0))
    strip(p, color, points, wide, lift, (unit.x, unit.y), 0)


def ring_on_page(p, color, center, radius, wide=1.4, lift=0.45, start=0, end=360, steps=36):
    last = None
    for i in range(steps + 1):
        a = math.radians(mix(start, end, i / steps))
        now = (center[0] + math.cos(a) * radius, center[1] + math.sin(a) * radius)
        if last: stroke(p, color, last, now, wide, lift)
        last = now


glyphs = (
    ((0, -1, 0, 1), (0, 1, 0.7, 0.4), (0, 0.1, 0.6, -0.4)),
    ((-0.5, -1, -0.5, 1), (0.5, -1, 0.5, 1), (-0.5, 0.3, 0.5, -0.3)),
    ((0, -1, 0, 1), (-0.6, 0.5, 0, 1), (0.6, 0.5, 0, 1)),
    ((-0.5, 1, 0.5, 1), (0.5, 1, -0.5, -1), (-0.5, -1, 0.5, -1)),
    ((0, 1, 0.6, 0), (0.6, 0, 0, -1), (0, -1, -0.6, 0), (-0.6, 0, 0, 1)),
    ((-0.5, -1, 0, 1), (0, 1, 0.5, -1), (-0.25, 0, 0.25, 0)),
    ((0, -1, 0, 1), (-0.6, 0, 0.6, 0), (-0.4, -1, 0.4, -1)),
    ((-0.5, 1, 0, 0.2), (0.5, 1, 0, 0.2), (0, 0.2, 0, -1)),
)


def rune(p, color, n, center, size, wide=1.3, lift=0.6, turn=0.0):
    c, s = math.cos(turn), math.sin(turn)
    for ax, ay, bx, by in glyphs[n % len(glyphs)]:
        a = (center[0] + (ax * c - ay * s) * size, center[1] + (ax * s + ay * c) * size)
        b = (center[0] + (bx * c - by * s) * size, center[1] + (bx * s + by * c) * size)
        stroke(p, color, a, b, wide, lift)


def grimorio():
    paper, aged = 'Paper', 'PlasterCream'
    ink = night
    wide, tall = 158, 106
    hinge = 24
    rest = 9

    def under(side): return Matrix.Translation((side * hinge, 0, 0)) @ Matrix.Rotation(math.radians(side * rest), 4, 'Z') @ Matrix.Translation((-side * hinge, 0, 0))

    pieces = []
    spine = Peca('Lombada', smooth=36)
    outline = [(-30, -2), (-27, -9), (-15, -13.5), (0, -15), (15, -13.5), (27, -9), (30, -2), (20, 0), (-20, 0)]
    bm = bmesh.new()
    rings = [[bm.verts.new((x, y, z)) for x, y in outline] for z in (-122, 122)]
    for i in range(len(outline)): bm.faces.new((rings[0][i], rings[0][(i + 1) % len(outline)], rings[1][(i + 1) % len(outline)], rings[1][i]))
    for ring in rings: bm.faces.new(ring)
    for f in bm.faces: f.material_index = spine.color(night)
    spine.merge(bm)
    for z in (-96, -48, 0, 48, 96):
        band = [Vector((x * 1.05, y * 1.12 - 1.2, z)) for x, y in outline[:7]]
        spine.sweep(gold if z else bronze, band, [2.2, 3.4, 3.6, 3.6, 3.6, 3.4, 2.2], sides=5, up=(0, 0, 1))
    for z in (-112, 112): spine.sweep(bronze, [Vector((x * 1.02, y * 1.05 - 0.6, z)) for x, y in outline[:7]], 2.0, sides=5, up=(0, 0, 1))
    for z in (-24, 24): spine.gem(['LumeCyan', 'LumeBlue'], (0, -16, z), 5, 7, 7, sides=4)
    spine.block(aged, (0, -0.6, 0), (11, 2.4, tall * 2 - 1), 0.6)
    pieces.append(spine.finish())

    for side, label in ((-1, 'E'), (1, 'D')):
        cover = Peca('Capa' + label, (side * hinge, 0, 0), smooth=30)
        with cover.under(under(side)):
            middle = side * (hinge + (178 - hinge) / 2)
            cover.block(night, (middle, -4, 0), (178 - hinge, 7.5, 244), 2.2)
            cover.block(navy, (middle, 0.2, 0), (178 - hinge - 9, 2.2, 236), 0.6)
            cover.block('CastleRoofDark', (side * (hinge + 5), -4.6, 0), (9, 7.2, 238), 2)
            for z in (-1, 1):
                cover.block(gold, (middle, 1.5, z * 115.5), (178 - hinge - 16, 1.4, 2.4), 0.3)
                cover.block(gold, (middle, -8.2, z * 112), (178 - hinge - 40, 1.6, 2.6), 0.4)
            cover.block(gold, (side * 172, 1.5, 0), (2.4, 1.4, 228), 0.3)
            cover.block(gold, (side * 168, -8.2, 0), (2.6, 1.6, 200), 0.4)
            cover.block(gold, (side * (hinge + 18), -8.2, 0), (2.6, 1.6, 200), 0.4)
            for z in (-1, 1):
                points = [(178, 122), (178, 82), (165, 94), (150, 109), (138, 122)]
                for y, height in ((-4, 10.4),):
                    bm = bmesh.new()
                    low = [bm.verts.new((side * (x + 1.6), y - height / 2, z * (v + 1.6))) for x, v in points]
                    high = [bm.verts.new((side * (x + 1.6), y + height / 2, z * (v + 1.6))) for x, v in points]
                    bm.faces.new(low)
                    bm.faces.new(high)
                    for i in range(5): bm.faces.new((low[i], low[(i + 1) % 5], high[(i + 1) % 5], high[i]))
                    for f in bm.faces: f.material_index = cover.color(gold)
                    cover.merge(bm)
                cover.gem([bronze], (side * 166, 2.0, z * 111), 4.4, 2.4, 2.4, sides=6)
                cover.gem([bronze], (side * 166, -9.6, z * 111), 5.4, 3, 3, sides=6)
            if side < 0:
                cover.ring(gold, (-100, -9.4, 0), (0, 1, 0), 43, 36, 4.4, sides=28, bevel=1.2)
                for i in range(8):
                    a = math.tau * i / 8
                    leaf(cover, gold, (-100 + math.cos(a) * 40, -9.8, math.sin(a) * 40), (math.cos(a), 0, math.sin(a)), (0, -1, 0), 25 if i % 2 else 36, 11, 2.6, 0, bronze)
                cover.gem(['LumeBlue', 'LumeCyan', 'LumeBlueDeep', 'LumeWhite'], (-100, -9, 0), 22, 6, 22, sides=6)
            else:
                cover.block(wine, (side * 184, -2, 0), (26, 3.2, 30), 1)
                cover.block(gold, (side * 199, -2, 0), (10, 5.4, 34), 1.6)
                cover.gem(['LumeCyan'], (side * 199, 1.4, 0), 4, 3, 3, sides=6)
        pieces.append(cover.finish())

    for side, label in ((-1, 'E'), (1, 'D')):
        block = Peca('Bloco' + label, (side * hinge, 0, 0), smooth=28)
        columns = [2, 6, 11, 17, 24, 33, 44, 58, 74, 92, 112, 134, 150, wide]
        layers = 7
        with block.under(under(side)):
            bm = bmesh.new()
            grid = []
            for j in range(layers + 1):
                k = j / layers
                loop = []
                for x in columns: loop.append((side * (x - (1 - k) * 0.8 + (j % 2) * 0.9), 0.6 + (page_height(x) - 0.6) * k))
                grid.append(loop)
            top = [[bm.verts.new((x, y, z)) for x, y in grid[-1]] for z in (-tall, -tall / 3, tall / 3, tall)]
            for a, b in zip(top, top[1:]):
                for i in range(len(columns) - 1): bm.faces.new((a[i], a[i + 1], b[i + 1], b[i])).material_index = block.color(aged if i < 3 or i > len(columns) - 3 else paper)
            for z in (-tall, tall):
                rows = [[bm.verts.new((x, y, z + (0.7 if j % 2 else 0) * (1 if z > 0 else -1))) for x, y in loop] for j, loop in enumerate(grid)]
                for j in range(layers):
                    shade01 = (gold, bronze, bone)[j % 3]
                    for i in range(len(columns) - 1): bm.faces.new((rows[j][i], rows[j][i + 1], rows[j + 1][i + 1], rows[j + 1][i])).material_index = block.color(shade01)
            outer = [[bm.verts.new((loop[-1][0], loop[-1][1], z)) for z in (-tall, tall)] for loop in grid]
            for j in range(layers): bm.faces.new((outer[j][0], outer[j][1], outer[j + 1][1], outer[j + 1][0])).material_index = block.color((gold, bronze, bone)[j % 3])
            for f in bm.faces:
                f.normal_update()
                middle = f.calc_center_median() - Vector((side * 80, 8, 0))
                weight = Vector((middle.x / 80, middle.y / 6, middle.z / tall))
                if f.normal.dot(Vector((weight.x if abs(f.normal.x) > 0.7 else 0, 1 if abs(f.normal.y) > 0.4 else 0, weight.z if abs(f.normal.z) > 0.7 else 0))) < 0: f.normal_flip()
            block.merge(bm, recalc=False)

            rng = random.Random(4 + side)
            if side < 0: page_left(block, ink, rng)
            else: page_right(block, ink, rng)
        pieces.append(block.finish())

    sheet = Peca('Folha', (0, 0, 0), smooth=30)
    columns = 14
    bm = bmesh.new()
    for y, flipped in ((0.25, False), (-0.25, True)):
        rows = [[bm.verts.new((wide * i / columns, y, z)) for z in (-tall, tall)] for i in range(columns + 1)]
        for i in range(columns):
            face = bm.faces.new((rows[i][0], rows[i][1], rows[i + 1][1], rows[i + 1][0]))
            face.material_index = sheet.color(paper)
            face.normal_update()
            if (face.normal.y < 0) != flipped: face.normal_flip()
    sheet.merge(bm, recalc=False)
    rng = random.Random(77)
    for y in (0.6, -0.6):
        for line in range(11):
            z = 82 - line * 15.5
            x = 20
            while x < 138:
                length = 8 + rng.random() * 24
                end = min(142, x + length)
                bm = bmesh.new()
                steps = max(1, int((end - x) / 10))
                rows = [[bm.verts.new((mix(x, end, i / steps), y, z + s * 1.3)) for s in (-1, 1)] for i in range(steps + 1)]
                for i in range(steps):
                    face = bm.faces.new((rows[i][0], rows[i][1], rows[i + 1][1], rows[i + 1][0]))
                    face.material_index = sheet.color('LumeCyan' if line in (3, 7) else ink)
                    face.normal_update()
                    if (face.normal.y < 0) != (y < 0): face.normal_flip()
                sheet.merge(bm, recalc=False)
                x = end + 5 + rng.random() * 4
    pieces.append(sheet.finish())

    mark = Peca('Marcador', (0, 14, -tall), smooth=50)
    path = spline([(0, 16, -40), (2, 15, -tall + 4), (6, 4, -tall - 22), (3, -26, -tall - 34), (12, -62, -tall - 26)], 6)
    ribbon(mark, crimson, path, [8, 11, 11, 11, 11], lambda t: (0, 1 - t, -t - 0.05), 1.4, wine)
    mark.gem([gold], path[-1], 5, 5, 5, sides=6)
    mark.gem(['LumeCyan', 'LumeBlue'], Vector(path[-1]) + Vector((0, -10, 0)), 4.4, 6, 6, sides=5)
    pieces.append(mark.finish())

    circle = Peca('Runas', (0, 0, 0), smooth=30)
    flat = Matrix(((1, 0, 0, 0), (0, 0, 1, 0), (0, -1, 0, 0), (0, 0, 0, 1)))
    hoop(circle, 'LumeCyan', (0, 0, 0), 84, 2.2, 0.8, axis=(0, 1, 0), sides=64)
    hoop(circle, 'LumeCyan', (0, 0, 0), 62, 1.4, 0.8, axis=(0, 1, 0), sides=56)
    for i in range(12):
        a = math.tau * i / 12
        turn = Matrix.Rotation(-a, 4, 'Y')
        with circle.under(turn @ Matrix.Translation((73, 0, 0)) @ Matrix.Rotation(math.radians(-90), 4, 'Y')):
            for ax, ay, bx, by in glyphs[i % len(glyphs)]:
                p0, p1 = Vector((ax * 6, 0, ay * 6)), Vector((bx * 6, 0, by * 6))
                way = p1 - p0
                circle.block('LumeWhite', (p0 + p1) / 2, (1.6, 0.8, way.length), 0, (0, math.degrees(math.atan2(way.x, way.z)), 0))
    pieces.append(circle.finish())

    star = Peca('Estrela', (0, 0, 0), smooth=30)
    for n in range(2):
        corners = [Vector((math.cos(math.tau * (i / 3 + n / 6)) * 61, 0, math.sin(math.tau * (i / 3 + n / 6)) * 61)) for i in range(3)]
        for i in range(3):
            a, b = corners[i], corners[(i + 1) % 3]
            way = b - a
            star.block('LumeBlue', (a + b) / 2, (1.5, 0.8, way.length), 0, (0, math.degrees(math.atan2(way.x, way.z)), 0))
    hoop(star, 'LumeCyan', (0, 0, 0), 30, 1.4, 0.8, axis=(0, 1, 0), sides=36)
    pieces.append(star.finish())

    small = Peca('Miniatura', (0, 0, 0), smooth=1)
    tones = ['LumeCyan', 'LumeBlue', 'LumeWhite', 'LumeBlue', 'LumeTeal']
    quartz(small, tones, (0, 15, 0), (0, -1, 0), 8.5, 36, tip=0.55, root=0.2, seed=3, waist=0.7)
    quartz(small, tones, (4, 12, 2), (0.4, -1, 0.2), 4.6, 21, sides=5, tip=0.5, seed=8)
    quartz(small, tones, (-4, 12, -1), (-0.5, -1, -0.3), 4.2, 18, sides=5, tip=0.5, seed=12)
    pieces.append(small.finish())

    triangles(pieces)
    export('MAGIA/grimorio_queda', pieces)
    if not photos: return
    hidden = [o for o in pieces if o.name == 'Folha']
    for o in hidden: o.hide_render = True
    for o in pieces:
        if o.name in ('Runas', 'Estrela'): o.location = flip @ Vector((0, 0.078 if o.name == 'Runas' else 0.074, 0))
        if o.name == 'Miniatura': o.location = flip @ Vector((0.088, 0.075, 0.0))
    shot('grimorio_1topo', (0, 1500, -1), (0, 0, 0), width=430, up=(0, 0, 1))
    shot('grimorio_2leitor', (-120, 620, -560), (0, 10, 0), width=430, up=(0, 1, 0))
    shot('grimorio_3caverna', (160, 420, -520), (0, 20, 0), width=430, up=(0, 1, 0), cave=True)
    shot('grimorio_4baixo', (-500, -700, -500), (0, 0, 0), width=460, up=(0, 1, 0))


def written(p, ink, rng, place, start, end, z, wide=1.5):
    x = start
    while x < end - 5:
        stop = min(end, x + 5 + rng.random() * 17)
        stroke(p, ink, place(x, z), place(stop, z), wide)
        spot = x + 1.5
        while spot < stop - 1:
            tall = (2.6, 4.4, 2.2, -3.4)[rng.randrange(4)]
            stroke(p, ink, place(spot, z), place(spot + 0.9, z + tall), 1.15)
            spot += 2.8 + rng.random() * 2.6
        x = stop + 4 + rng.random() * 3


def page_left(p, ink, rng):
    q = lambda x, z: (x - 166, z)
    for line in range(12): written(p, 'LumeBlue' if line == 6 else ink, rng, q, 58 if line < 4 and line > 0 or line == 0 else 20, 146, 85 - line * 14.6, 1.9 if line == 6 else 1.5)
    stroke(p, crimson, q(20, 72), q(50, 72), 42, 0.4)
    for a, b in (((20, 94), (50, 94)), ((20, 50), (50, 50)), ((20, 95), (20, 49)), ((50, 95), (50, 49))): stroke(p, gold, q(*a), q(*b), 2.6, 0.8)
    rune(p, gold, 2, q(35, 72), 15, 3.2, 1.1)
    stroke(p, gold, q(18, -98), q(148, -98), 1.6)
    stroke(p, gold, q(18, 101), q(148, 101), 1.6)


def page_right(p, ink, rng):
    center = (84, 14)
    ring_on_page(p, ink, center, 60, 1.8)
    ring_on_page(p, ink, center, 46, 1.2)
    for i in range(10):
        a = math.tau * i / 10
        rune(p, 'LumeCyan', i, (center[0] + math.cos(a) * 53, center[1] + math.sin(a) * 53), 4.6, 1.5, 0.7, a - math.pi / 2)
    for n in range(2):
        corners = [(center[0] + math.cos(math.tau * (i / 3 + n / 6) + math.pi / 6) * 45, center[1] + math.sin(math.tau * (i / 3 + n / 6) + math.pi / 6) * 45) for i in range(3)]
        for i in range(3): stroke(p, 'LumeBlueDeep' if n else ink, corners[i], corners[(i + 1) % 3], 1.3)
    gem = [(0, 26), (11, 12), (9, -12), (0, -24), (-9, -12), (-11, 12)]
    for i in range(6): stroke(p, 'LumeBlue', (center[0] + gem[i][0], center[1] + gem[i][1]), (center[0] + gem[(i + 1) % 6][0], center[1] + gem[(i + 1) % 6][1]), 2.2, 0.9)
    for a, b in ((0, 3), (1, 4), (2, 5)): stroke(p, 'LumeBlue', (center[0] + gem[a][0], center[1] + gem[a][1]), (center[0] + gem[b][0], center[1] + gem[b][1]), 1.1, 0.85)
    for line in range(3): written(p, ink, rng, lambda x, z: (x, z), 20, 148, -62 - line * 13.5)
    stroke(p, gold, (18, -98), (150, -98), 1.6)
    stroke(p, gold, (18, 101), (150, 101), 1.6)


def cetro():
    heart = 268
    body = Peca('Corpo', smooth=34)
    crust, violet = 'NadirCrust', 'LumeViolet'
    wind(body, 'BasaltDark', -90, 64, 17.0, 10, 2.4, core=crust, bulge=0.1, seam='GeodePurple')
    body.lathe([(-104, 0, bronze), (-104, 11, bronze), (-101, 18, gold), (-95, 19.5, gold), (-90, 15, bronze), (-88, 0, bronze)], sides=10)
    body.gem(['GeodePurple', violet, 'GeodePurple', 'VeilDeep'], (0, 0, -124), 17, 19, 21, sides=7, waist=6)
    for i in range(4):
        a = math.tau * i / 4 + math.pi / 4
        out = Vector((math.cos(a), math.sin(a), 0))
        body.sweep(gold, spline([out * 13 + Vector((0, 0, -98)), out * 21 + Vector((0, 0, -112)), out * 20 + Vector((0, 0, -130)), out * 9 + Vector((0, 0, -145))], 4), [4.6, 4.2, 3.4, 0.6], sides=5, flat=0.8)
    body.lathe([(60, 12, bronze), (64, 21, bronze), (70, 24, gold), (79, 24, gold), (84, 20, bronze), (92, 15, bronze), (96, 13, iron), (150, 11.5, iron), (156, 15, bronze), (162, 19, gold), (169, 19, gold), (174, 14, bronze), (186, 13, bronze), (198, 20, gold), (206, 25, gold), (211, 24, bronze), (213, 12, crust), (212, 0, crust)], sides=10)
    for i in range(6):
        a = math.tau * i / 6
        out = Vector((math.cos(a), math.sin(a), 0))
        body.gem([violet], out * 24 + Vector((0, 0, 74.5)), 3.8, 4.4, 4.4, sides=4)
        with body.under(Matrix.Rotation(a, 4, 'Z')): body.block(violet, (12.0, 0, 123), (2.2, 2.6, 44), 0.6)

    def talon(angle):
        path = spline([(18, 0, 200), (40, 0, 214), (55, 0, 244), (54, 0, 280), (38, 0, 312), (16, 0, 330)], 5)
        with body.under(Matrix.Rotation(angle, 4, 'Z')):
            body.sweep(iron, path, ramp([10, 11, 10.5, 9, 6.4, 0.6], len(path)), sides=6, flat=0.55, up=(0, 1, 0), tint=lambda i, k: steel if k in (0, 5) else iron)
            girth = ramp([10, 11, 10.5, 9, 6.4, 0.6], len(path))
            away = [(path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized().cross(Vector((0, 1, 0))) for i in range(len(path))]
            body.sweep(gold, [path[i] - away[i] * girth[i] * 0.98 * (1 if away[i].x < 0 else -1) for i in range(3, len(path) - 3)], [0.5] + [2.4] * 5 + [0.5], sides=4)
            body.sweep(violet, [path[i] + away[i] * girth[i] * 0.98 * (1 if away[i].x < 0 else -1) for i in range(5, len(path) - 6)], [0.3, 1.8, 1.8, 1.6, 0.3], sides=4)
            leaf(body, gold, (34, 0, 206), (0.9, 0, 0.75), (-0.5, 0, 1), 30, 13, 3, 5, bronze)
    for i in range(4): talon(math.tau * i / 4 + math.pi / 4)

    for y in (-3.2, 3.2): hoop(body, gold if y < 0 else bronze, (0, y, heart), 76, 7.2, 3.4, axis=(0, 1, 0), sides=44, start=-73, end=253, edge=bronze)
    for i in range(13):
        a = math.radians(mix(-54, 234, i / 12))
        out = Vector((math.cos(a), 0, math.sin(a)))
        length = (44, 20, 30, 20)[i % 4] if i != 6 else 58
        base = Vector((0, 0, heart)) + out * 77
        leaf(body, gold, base, out, (0, -1, 0), length, 13 if length > 25 else 9, 3.4, 0, bronze)
        for y in (0,) if i == 6 else (-5.5, 5.5): body.gem([violet if i % 2 == 0 else bronze], base - out * 1.5 + Vector((0, y, 0)), 3.6 if y else 5, 3.6 if y else 6, 3.6 if y else 6, sides=4)
    for side in (-1, 1):
        a = math.radians(-62 if side > 0 else 242)
        end = Vector((math.cos(a) * 76, 0, heart + math.sin(a) * 76))
        body.sweep(gold, spline([end, end + Vector((-side * 8, 0, -9)), Vector((side * 17, 0, 194))], 4), [5.2, 5.4, 6], sides=6)
        body.gem([gold, bronze], end, 7, 7, 7, sides=6, waist=2)
    pieces = [body.finish()]

    core = Peca('Nucleo', (0, 0, heart), smooth=80)
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=3, radius=21)
    bmesh.ops.transform(bm, matrix=Matrix.Translation((0, 0, heart)), verts=bm.verts)
    for f in bm.faces: f.material_index = core.color('Black')
    core.merge(bm)
    pieces.append(core.finish())

    orbit = Peca('Anel', (0, 0, heart), smooth=30)
    hoop(orbit, violet, (0, 0, heart), 33, 2.4, 1.2, sides=40, start=12, end=168, edge='GeodePink')
    hoop(orbit, violet, (0, 0, heart), 33, 2.4, 1.2, sides=40, start=192, end=348, edge='GeodePink')
    for a in (0, 180): orbit.gem(['LumeWhite', violet], (math.cos(math.radians(a)) * 33, math.sin(math.radians(a)) * 33, heart), 3.4, 3.4, 3.4, sides=4)
    pieces.append(orbit.finish())

    bits = Peca('Fragmentos', (0, 0, 0), smooth=1)
    rng = random.Random(31)
    for n in range(14):
        a = math.tau * n / 14 + rng.random() * 0.3
        r = 78 + rng.random() * 34
        size = 3.2 + rng.random() * 6.4
        with bits.under(Matrix.Translation((math.cos(a) * r, (rng.random() - 0.5) * 22, math.sin(a) * r)) @ spin(rng.random() * 360, rng.random() * 360, rng.random() * 360)): bits.gem([crust, 'BasaltDark', 'GeodePurple' if n % 4 == 0 else crust], (0, 0, 0), size, size * (0.8 + rng.random()), size * (0.7 + rng.random()), sides=5, squash=0.75)
    pieces.append(bits.finish())

    triangles(pieces)
    export('MAGIA/cetro_vazio', pieces)
    if not photos: return
    pieces[-1].hide_render = True
    shot('cetro_1inteiro', (0, -3000, 100), (0, 0, 100), width=560, up=(0, 0, 1), size=(420, 760))
    shot('cetro_2cabeca', (-520, -1200, 420), (0, 0, 262), width=260, up=(0, 0, 1))
    shot('cetro_3cabeca', (800, 900, 520), (0, 0, 262), width=260, up=(0, 0, 1), cave=True)


def hold(p, wood, cap, trim, wrap):
    path = spline([(0, 22, 6), (0, -6, 0), (0, -42, -13), (0, -76, -31), (0, -100, -46), (0, -112, -54)], 5)
    girth = ramp([21, 19.5, 18.6, 19.2, 21, 17], len(path))
    p.sweep(wood, path, girth, sides=10, flat=0.88, up=(1, 0, 0))
    for at in (6, 9, 12, 15):
        ahead = (path[at + 1] - path[at - 1]).normalized()
        p.sweep(wrap, [path[at] - ahead * 5, path[at] - ahead * 3, path[at] + ahead * 3, path[at] + ahead * 5], [girth[at] - 0.6, girth[at] + 1.5, girth[at] + 1.5, girth[at] - 0.6], sides=10, flat=0.88, up=(1, 0, 0))
    ahead = (path[-1] - path[-3]).normalized()
    end = path[-1]
    p.sweep(cap, [end - ahead * 15, end - ahead * 10, end, end + ahead * 7, end + ahead * 11], [20, 23.5, 23, 17, 8], sides=10, flat=0.9, up=(1, 0, 0))
    p.gem([trim], end + ahead * 13, 6, 6, 6, sides=6, waist=2)


def guard(p, metal, blade, back=6, front=92, drop=40):
    p.sweep(metal, spline([(0, -2, front), (0, -drop * 0.7, front - 4), (0, -drop, front - 24), (0, -drop, back + 22), (0, -drop * 0.55, back + 4)], 5), 4.6, sides=6, flat=1.7)
    p.sweep(blade, spline([(0, 8, back + 42), (0, -10, back + 40), (0, -drop * 0.72, back + 50)], 5), [4.6, 4.2, 2.8], sides=6, flat=1.4)


def besta():
    wood, lacquer = 'RootDark', night
    axis = 72
    body = Peca('Corpo', smooth=34)
    body.loft(wood, [(-398, -62, 26, 19), (-386, -70, 36, 25), (-332, -58, 42, 26), (-244, -18, 47, 24), (-150, 6, 53, 23), (-58, 0, 59, 27), (44, -4, 61, 29), (180, -2, 61, 28), (322, 6, 59, 25), (420, 16, 57, 23), (450, 24, 53, 19)], 9, gold)
    body.loft(bronze, [(-410, -58, 22, 16), (-404, -72, 34, 25), (-388, -74, 40, 28), (-376, -72, 40, 28)], 6, gold)
    for side in (-1, 1):
        ahead = 118 if side < 0 else 0
        body.plate(lacquer, [(-352, -44), (-346, 26), (-262, 36), (-252, -8)], 1.6, 0.8, x=side * 25.6)
        body.plate(gold, [(-330, -30), (-326, 14), (-316, 18), (-318, -30)], 1.4, 0.4, x=side * 27)
        body.gem(['LumeBlue', 'LumeCyan', 'LumeBlueDeep'], (side * 27, 2, -292), 7, 10, 10, sides=6)
        body.plate(lacquer, [(70 + ahead, 6), (62 + ahead, 40), (72 + ahead, 52), (300, 50), (306, 20), (290, 10)], 1.6, 0.8, x=side * 28)
        body.plate(gold, [(84 + ahead, 29), (92 + ahead, 33), (236, 33), (246, 29), (236, 25), (92 + ahead, 25)], 1.4, 0.4, x=side * 29.6)
        body.plate('LumeCyan', [(96 + ahead, 30.6), (232, 30.6), (232, 27.4), (96 + ahead, 27.4)], 1.0, 0.2, x=side * 30.8)
        with body.under(Matrix.Translation((side * 29, 28, 272)) @ Matrix.Rotation(math.radians(90), 4, 'Y')):
            body.ring(gold, (0, 0, 0), (0, 0, 1), 15, 11, 5, sides=16, bevel=0.8)
            body.gem(['LumeCyan', 'LumeBlue'], (0, 0, 0), 7, 5, 5, sides=6)
            for i in range(8):
                a = math.tau * i / 8
                leaf(body, gold, (math.cos(a) * 14, math.sin(a) * 14, 0), (math.cos(a), math.sin(a), 0), (0, 0, side), 13 if i % 2 else 9, 6, 1.6, 0, bronze)
    body.block(steel, (0, 61, 214), (30, 7, 424), 2)
    for side in (-1, 1): body.block(iron, (side * 10.5, 66, 214), (8, 8, 420), 1.6)
    body.block(steel, (0, 63, 20), (40, 14, 66), 3)
    body.lathe([(-15, 0, bronze), (-15, 13, bronze), (-12, 15, gold), (12, 15, gold), (15, 13, bronze), (15, 0, bronze)], sides=12, along=((-15, 66, 20), (15, 66, 20)))
    hold(body, wood, gold, bronze, crimson)
    guard(body, gold, steel)

    for side in (-1, 1):
        body.plate(steel, [(350, 14), (346, 66), (360, 74), (404, 74), (416, 62), (414, 18), (398, 8), (364, 8)], 4, 2, x=side * 27, edge=gold)
        body.sweep(crimson, spline([(side * 30, 18, 372), (side * 52, 40, 352), (side * 34, 70, 378)], 4), 5, sides=6)
        body.sweep(crimson, spline([(side * 30, 18, 394), (side * 52, 42, 410), (side * 34, 70, 392)], 4), 5, sides=6)
        body.sweep(wine, spline([(side * 30, 20, 383), (side * 56, 42, 381), (side * 34, 72, 385)], 4), 5.4, sides=6)
    body.block(iron, (0, 42, 382), (92, 46, 30), 5)
    body.block(gold, (0, 42, 398), (30, 34, 8), 3)
    body.gem(['LumeCyan', 'LumeBlue'], (0, 42, 401), 9, 9, 9, sides=6)
    body.sweep(steel, spline([(-24, 26, 446), (-44, 22, 478), (-38, 12, 520), (0, 4, 536), (38, 12, 520), (44, 22, 478), (24, 26, 446)], 5), 6.4, sides=6, flat=1.5)
    for side in (-1, 1): body.ring(gold, (side * 25, 26, 448), (side * 0.5, 0.1, -0.86), 10.5, 5, 9, sides=8, bevel=1)

    pin = Vector((-56, 25, 104))
    drum = lambda x: Vector((x, pin.y, pin.z))
    body.block(iron, (-32, pin.y, pin.z), (12, 46, 74), 4)
    body.lathe([(0, 0, iron), (0, 26, iron), (3, 29, steel), (14, 29, steel), (17, 26, iron), (17, 0, iron)], sides=16, along=(drum(-34), drum(-51)))
    for i in range(14):
        a = math.tau * i / 14
        body.block(gold, (-42.5, pin.y + math.cos(a) * 29.5, pin.z + math.sin(a) * 29.5), (8, 7, 5.6), 1, (math.degrees(a), 0, 0))
    body.ring(gold, drum(-51.5), (1, 0, 0), 20, 14.5, 3, sides=16, bevel=0.8)
    for i in range(6):
        a = math.tau * i / 6
        body.gem([bronze], (-52, pin.y + math.cos(a) * 17, pin.z + math.sin(a) * 17), 2.4, 2.4, 2.4, sides=6)
    body.block(iron, (-36, 57, 30), (15, 7, 34), 2)
    body.block(iron, (-36, 57, 180), (15, 7, 24), 2)

    body.block(iron, (0, 53, -62), (24, 54, 20), 3)
    body.block(gold, (0, 30, -62), (32, 8, 30), 2)
    for side in (-1, 1):
        body.plate(iron, [(-68, 76), (-67, 117), (-62, 121), (-57, 117), (-56, 76)], 2.4, 0.8, x=side * 9)
        body.gem(['LumeCyan'], (side * 9, 123, -62), 2.3, 2.6, 2.6, sides=4)
    body.block(gold, (0, 107, -62), (22, 4, 7), 1)
    body.sweep(iron, spline([(-24, 66, 414), (-20, 92, 414), (0, 104, 414), (20, 92, 414), (24, 66, 414)], 4), 4, sides=6, flat=1.3)
    body.rod(gold, (0, 102, 414), (0, 121, 414), 2.6, sides=6, tip=1.4)
    body.gem(['LumeCyan'], (0, 122.5, 414), 2.8, 3, 3, sides=6)
    pieces = [body.finish()]

    tips = {}
    for side, label in ((-1, 'E'), (1, 'D')):
        limb = Peca('Braco' + label, (side * 44, 42, 384), smooth=40)
        path = spline([(side * 34, 42, 384), (side * 92, 43, 398), (side * 170, 44, 394), (side * 240, 45, 360), (side * 288, 46, 308), (side * 306, 46, 276)], 6)
        girth = ramp([10.5, 10.2, 9.0, 7.6, 6.0, 4.6], len(path))
        limb.sweep(steel, path, girth, sides=8, flat=2.3, tint=lambda i, k: iron if k in (1, 2, 5, 6) else steel)
        for at, size in ((3, 27), (13, 24), (22, 19)):
            ahead = (path[at + 1] - path[at - 1]).normalized()
            limb.sweep(gold, [path[at] - ahead * 6, path[at] + ahead * 6], [girth[at] + 2.4] * 2, sides=8, flat=2.15)
            limb.sweep(bronze, [path[at] + ahead * 7, path[at] + ahead * 11], [girth[at] + 1.4] * 2, sides=8, flat=2.2)
        for at in range(5, 11):
            ahead = (path[at + 1] - path[at - 1]).normalized()
            limb.sweep(crimson if at % 2 else wine, [path[at] - ahead * 5, path[at] + ahead * 5], [girth[at] + 1.2] * 2, sides=8, flat=2.25)
        end = path[-1]
        limb.sweep(gold, spline([path[-4], end, end + Vector((side * 12, 0, -10)), end + Vector((side * 22, 0, 4))], 3), [7.6, 7.4, 6, 1], sides=6, flat=2.1)
        tips[side] = end + Vector((side * 3, 0, -5))
        pieces.append(limb.finish())

    cord = Peca('Corda', (0, 66, tips[1].z), smooth=60)
    nut = Vector((0, 73, 30))
    for side in (-1, 1):
        cord.sweep(bone, [tips[side], nut + Vector((side * 24, -0.5, 13)), nut + Vector((side * 7, 0, 0))], [3.2, 3.2, 3.4], sides=6)
        cord.sweep(wine, [nut.lerp(tips[side], 0.03), nut.lerp(tips[side], 0.24)], [4.8, 4.8], sides=6)
        cord.sweep(wine, [tips[side].lerp(nut, 0.0), tips[side].lerp(nut, 0.09)], [4.6, 4.6], sides=6)
    cord.sweep(wine, [nut + Vector((-10, 0, 1)), nut + Vector((10, 0, 1))], [4.8, 4.8], sides=6)
    pieces.append(cord.finish())

    crank = Peca('Manivela', pin, smooth=34)
    lean = Matrix.Translation(pin) @ Matrix.Rotation(math.radians(-108), 4, 'X') @ Matrix.Translation(-pin)
    with crank.under(lean):
        crank.rod(gold, pin + Vector((6, 0, 0)), pin + Vector((-9, 0, 0)), 8, sides=10)
        crank.sweep(steel, spline([pin + Vector((-5, 0, 0)), pin + Vector((-8, 26, -5)), pin + Vector((-8, 52, 0))], 4), [6.4, 5, 5.8], sides=6)
        crank.sweep(steel, spline([pin + Vector((-5, 0, 0)), pin + Vector((-7, -12, 3)), pin + Vector((-6, -22, 0))], 3), [6.4, 5.4, 6.6], sides=6)
        crank.gem([gold, bronze], pin + Vector((-6, -24, 0)), 7.6, 7, 7, sides=8, waist=2)
        crank.lathe([(0, 0, gold), (0, 6, gold), (3, 8, wood), (12, 10.6, wood), (23, 10, wood), (30, 6.6, wood), (32, 5, gold), (36, 4, gold), (37, 0, gold)], sides=10, along=(pin + Vector((-10, 52, 0)), pin + Vector((-47, 52, 0))))
    pieces.append(crank.finish())

    claw = Peca('Gancho', (-36, 64, 0), smooth=34)
    for side in (-1, 1): claw.sweep(steel, spline([(side * 13, 85, -20), (side * 14, 91, -6), (side * 14, 88, 8), (side * 14, 76, 11)], 4), [5.4, 5.4, 4.8, 2.4], sides=6)
    claw.block(gold, (0, 85, -22), (40, 10, 12), 2.6)
    claw.sweep(steel, spline([(-18, 85, -22), (-30, 80, -20), (-36, 66, -12)], 4), 5.4, sides=6)
    claw.block(steel, (-36, 63, 92), (8, 7, 212), 1.2)
    for i in range(20): claw.block(iron, (-36, 58.6, -6 + i * 10), (7.4, 4.4, 5), 0.8)
    pieces.append(claw.finish())

    bolt = virote('Virote', Vector((0, axis, 34)))
    pieces.append(bolt)

    triangles(pieces)
    export('MAGIA/besta_pesada', pieces)
    if not photos: return
    shot('besta_1lado', (-3000, 40, 40), (0, 40, 40), width=1040, size=(1200, 560))
    shot('besta_2cima', (0, 3000, 100), (0, 0, 100), width=1040, up=(0, 0, 1), size=(760, 760))
    shot('besta_3frente', (-900, 700, 1300), (0, 40, 150), width=820)
    shot('besta_4mao', (-170, 185, -310), (-170, 185, 700), fov=52, size=(1200, 700), cave=True)
    shot('besta_5mao', (-170, 185, -310), (-170, 185, 700), fov=52, size=(1200, 700))
    shot('besta_6mira', (0, 122.5, -400), (0, 122.5, 700), fov=52, size=(1200, 700))


def virote(name, start, pivot=None):
    bolt = Peca(name, pivot if pivot is not None else start, smooth=34)
    draw_virote(bolt, start)
    return bolt.finish()


def draw_virote(bolt, start):
    start = Vector(start)
    x, y, z = start
    bolt.lathe([(z, 0, iron), (z, 6, iron), (z + 9, 8, iron), (z + 12, 7, bone), (z + 40, 7.2, bone), (z + 300, 7.6, bone), (z + 302, 9.4, gold), (z + 316, 9.8, gold), (z + 318, 8.6, iron), (z + 344, 9.6, iron), (z + 350, 11.4, gold), (z + 358, 11.4, gold), (z + 360, 7, gold), (z + 360, 0, gold)], (x, y), 10)
    for at in (60, 118, 262): bolt.lathe([(z + at, 7, wine), (z + at, 8.6, wine), (z + at + 9, 8.6, wine), (z + at + 9, 7, wine), (z + at, 7, wine)], (x, y), 10)
    for i in range(3):
        a = math.radians(90 + i * 120)
        out = Vector((math.cos(a), math.sin(a), 0))
        side = Vector((-out.y, out.x, 0))
        points = [(14, 6), (18, 22), (40, 25), (100, 13), (108, 6)]
        bm = bmesh.new()
        left = [bm.verts.new(start + out * r + Vector((0, 0, d)) + side * 1.2) for d, r in points]
        right = [bm.verts.new(start + out * r + Vector((0, 0, d)) - side * 1.2) for d, r in points]
        bm.faces.new(left)
        bm.faces.new(list(reversed(right)))
        for k in range(5): bm.faces.new((left[k], left[(k + 1) % 5], right[(k + 1) % 5], right[k]))
        for f in bm.faces: f.material_index = bolt.color(crimson)
        bolt.merge(bm)
        bolt.sweep(gold, spline([start + out * 10 + Vector((0, 0, 346)), start + out * 15.5 + Vector((0, 0, 366)), start + out * 10 + Vector((0, 0, 398))], 4), [4, 3.4, 0.5], sides=5)
    tones = ['LumeCyan', 'LumeBlue', 'LumeWhite', 'LumeBlue', 'LumeTeal']
    quartz(bolt, tones, start + Vector((0, 0, 352)), (0, 0, 1), 12.4, 84, sides=6, tip=0.62, root=0.1, lean=0.05, seed=4, waist=0.8)
    for n in range(3):
        a = math.radians(30 + n * 120)
        out = Vector((math.cos(a), math.sin(a), 0))
        quartz(bolt, tones, start + out * 7 + Vector((0, 0, 354)), out * 0.55 + Vector((0, 0, 1)), 5.4, 34, sides=5, tip=0.5, seed=40 + n)


def arcabuz():
    wood, crust, rock = 'WoodDark', 'CavernRockDark', 'CavernRock'
    axis = 66
    pinks = ['GeodePink', 'GeodePurple', 'GeodePink', 'LumeViolet', 'BorealPink']
    body = Peca('Corpo', smooth=34)
    body.loft(wood, [(-372, -96, 6, 15), (-362, -104, 16, 23), (-306, -84, 24, 27), (-222, -40, 36, 25), (-140, -8, 54, 23), (-58, -2, 62, 26), (60, 4, 56, 28), (210, 12, 54, 27), (330, 20, 54, 25), (386, 28, 54, 20)], 9)
    body.loft(gold, [(-386, -98, 2, 14), (-380, -108, 14, 23), (-362, -108, 20, 26), (-350, -104, 21, 26)], 6, bronze)
    for side in (-1, 1):
        body.plate(crust, [(-332, -72), (-326, -8), (-276, 6), (-246, -14), (-250, -44), (-296, -66)], 2.2, 1, x=side * 25.4, edge=gold)
        rng = random.Random(5 + side)
        for n in range(11):
            a, r = rng.random() * math.tau, math.sqrt(rng.random())
            spot = Vector((side * 25.5, -33 + math.sin(a) * r * 24, -290 + math.cos(a) * r * 32))
            quartz(body, pinks, spot, (side, (rng.random() - 0.5) * 0.7, (rng.random() - 0.5) * 0.7), 5 + rng.random() * 3, 9 + rng.random() * 7, sides=5, seed=60 + n, root=0.1)
        body.plate(gold, [(-60, 34), (-52, 54), (30, 56), (48, 44), (36, 30), (-40, 24)], 1.8, 0.8, x=side * 27.4, edge=bronze)
        for z in (-42, 30): body.gem([bronze], (side * 29.4, 42, z), 4, 4, 4, sides=6)
        for z0, z1 in ((70, 190), (206, 322)): body.plate(gold, [(z0, 26), (z0 + 8, 30), (z1 - 8, 30), (z1, 26), (z1 - 8, 22), (z0 + 8, 22)], 1.2, 0.4, x=side * 27.6)
    hold(body, wood, gold, bronze, 'GeodePurple')
    guard(body, gold, steel)

    facets = lambda i, k: (iron, steel, iron, 'MetalPlateDark')[k % 4]
    body.sweep(iron, [(0, axis, -52), (0, axis, 60), (0, axis, 200), (0, axis, 372)], [27, 26, 24, 23], sides=8, up=(0.38, 0.92, 0), tint=facets)
    body.lathe([(-66, 0, bronze), (-66, 14, bronze), (-60, 24, gold), (-50, 29, gold), (-42, 29, gold), (-38, 25, bronze), (-38, 0, bronze)], (0, axis), 12)
    body.gem(['GeodePink', 'GeodePurple'], (0, axis, -66), 10, 6, 12, sides=6)
    for z, r in ((30, 28.6), (150, 27.4), (262, 26.4), (352, 26.4)):
        body.ring(gold, (0, axis, z), (0, 0, 1), r + 1.4, r - 6, 15, sides=16, bevel=2.4)
        body.gem(['GeodePink'], (0, axis + r + 0.5, z), 4.4, 4, 4, sides=6)
    for z in (90, 206): body.block('GeodePink', (0, axis + 25.0, z), (3.2, 2.2, 72), 0.6)

    rng = random.Random(12)
    sides, rings = 14, []
    profile = [(366, 26), (392, 34), (424, 47), (456, 60), (486, 69), (506, 71)]
    bm = bmesh.new()
    jag = [rng.random() for _ in range(sides)]
    for j, (z, r) in enumerate(profile):
        ring = []
        for i in range(sides):
            a = math.tau * i / sides
            bump = 1 + (rng.random() - 0.5) * 0.17 * min(1, j / 2)
            deep = (jag[i] - 0.5) * 26 if j == len(profile) - 1 else (jag[i] - 0.5) * 10 if j == len(profile) - 2 else 0
            ring.append(bm.verts.new((math.cos(a) * r * bump, axis + math.sin(a) * r * bump, z + deep)))
        rings.append(ring)
    inner = []
    for z, r in ((500, 62), (470, 48), (430, 30), (396, 17)):
        inner.append([bm.verts.new((math.cos(math.tau * i / sides) * r, axis + math.sin(math.tau * i / sides) * r, z + (jag[i] - 0.5) * (26 if z == 500 else 8 if z == 470 else 0))) for i in range(sides)])
    whole = rings + inner
    for j in range(len(whole) - 1):
        for i in range(sides):
            k = (i + 1) % sides
            face = bm.faces.new((whole[j][i], whole[j][k], whole[j + 1][k], whole[j + 1][i]))
            face.material_index = body.color(rng.choice((crust, crust, rock, 'BasaltDark')) if j < len(rings) - 1 else 'OldBone' if j == len(rings) - 1 else ('GeodePurple', 'VeilDeep')[(i + j) % 2])
    bm.faces.new(inner[-1]).material_index = body.color('GeodePink')
    body.merge(bm)
    for i in range(18):
        a = math.tau * i / 18 + 0.1
        out = Vector((math.cos(a), math.sin(a), 0))
        length = (60, 34, 46, 30, 54, 38)[i % 6]
        quartz(body, pinks, Vector((0, axis, 470)) + out * 55, out * (0.62, 0.12, 0.38)[i % 3] + Vector((0, 0, 1)), (13, 9, 11)[i % 3], length + 34, sides=6, seed=80 + i, tip=0.42, root=0.1, waist=0.9)
    for spot, count in ((118, 6), (28, 5), (205, 5), (322, 4), (72, 3)):
        for n in range(count):
            a = math.radians(spot) + (rng.random() - 0.5) * 0.5
            out = Vector((math.cos(a), math.sin(a), 0))
            z = 424 + rng.random() * 46
            r = mix(38, 58, (z - 424) / 46)
            quartz(body, pinks, Vector((0, axis, z)) + out * r, out + Vector((0, 0, 0.55 + rng.random() * 0.6)), 6 + rng.random() * 5, 26 + rng.random() * 30, sides=6, seed=300 + spot + n, tip=0.42, root=0.08)
    for i in range(12):
        a = math.tau * i / 12 + 0.32
        out = Vector((math.cos(a), math.sin(a), 0))
        quartz(body, pinks, Vector((0, axis, 446)) + out * 40, Vector((0, 0, 1)) - out * 0.34, 7, 40 + (i % 3) * 9, sides=5, seed=120 + i, root=0.1)
    for i in range(6):
        a = math.tau * i / 6 + math.pi / 6
        out = Vector((math.cos(a), math.sin(a), 0))
        path = spline([Vector((0, axis, 352)) + out * 28, Vector((0, axis, 394)) + out * 40, Vector((0, axis, 436)) + out * 57, Vector((0, axis, 470)) + out * 72], 4)
        body.sweep(gold, path, [6, 5.4, 4.6, 1.0], sides=6, flat=0.8, up=(0, 0, 1))
        body.gem([bronze], path[8] + out * 5, 3.6, 3.6, 3.6, sides=6)
    body.rod(gold, (0, axis + 58, 480), (0, axis + 86, 480), 3.6, sides=6, tip=1.8)
    body.gem(['LumeWhite', 'GeodePink'], (0, axis + 88, 480), 3.4, 4, 4, sides=6)

    body.rod(bone, (0, 14, 90), (0, 14, 404), 5.4, sides=8)
    body.lathe([(400, 0, gold), (400, 7, gold), (408, 10, gold), (420, 10, bronze), (424, 7, bronze), (424, 0, bronze)], (0, 14), 10)
    for z in (150, 300): body.ring(gold, (0, 16, z), (0, 0, 1), 11, 6, 9, sides=10, bevel=1.4)

    body.plate(iron, [(-44, 60), (-30, 74), (22, 74), (34, 62), (16, 52), (-34, 50)], 2.2, 1, x=31, edge=gold)
    body.block(steel, (34, 74, 16), (15, 6, 24), 1.6)
    body.sweep(steel, spline([(35, 76, 26), (35, 92, 24), (34, 106, 14)], 4), [4, 7, 5], sides=6, flat=1.7, up=(1, 0, 0))
    body.gem(['GeodePink'], (35, 79, 16), 4.4, 3, 7, sides=6)
    pieces = [body.finish()]

    cock = Peca('Cao', (35, 64, -26), smooth=34)
    cock.rod(gold, (29, 64, -26), (41, 64, -26), 9, sides=10)
    cock.sweep(iron, spline([(36, 64, -26), (36, 80, -40), (36, 100, -38), (36, 112, -20)], 4), [7, 6, 5.4, 6.4], sides=6, flat=1.2)
    cock.sweep(iron, spline([(36, 100, -38), (36, 114, -48), (36, 122, -62)], 3), [4.6, 3.8, 1.6], sides=6)
    cock.block(gold, (36, 114, -14), (13, 14, 14), 3)
    quartz(cock, pinks, (36, 113, -8), (0, -0.55, 1), 6, 24, sides=5, seed=7, root=0.1)
    pieces.append(cock.finish())

    load = Peca('Carga', (0, axis, 446), smooth=1)
    for n in range(9):
        a = math.tau * n / 9 * 2.4
        r = 5 + (n % 3) * 9
        out = Vector((math.cos(a), math.sin(a), 0))
        quartz(load, ['GeodePink', 'LumeWhite', 'GeodePink', 'BorealPink'], Vector((0, axis, 432 + (n % 4) * 6)) + out * r, out * 0.25 + Vector((0, 0, 1)), 7.4, 40, sides=5, seed=160 + n, root=0.2)
    pieces.append(load.finish())

    pieces.append(punhado('Punhado', (0, axis, 520)))

    triangles(pieces)
    export('MAGIA/arcabuz_cristal', pieces)
    if not photos: return
    pieces[-1].hide_render = True
    shot('arcabuz_1lado', (3000, 20, 80), (0, 20, 80), width=1060, size=(1200, 560))
    shot('arcabuz_2outro', (-3000, 20, 80), (0, 20, 80), width=1060, size=(1200, 560))
    shot('arcabuz_3frente', (700, 500, 1300), (0, 40, 330), width=520)
    shot('arcabuz_4mao', (-170, 185, -310), (-170, 185, 700), fov=52, size=(1200, 700), cave=True)
    shot('arcabuz_5mao', (-170, 185, -310), (-170, 185, 700), fov=52, size=(1200, 700))
    shot('arcabuz_6mira', (0, 156, -330), (0, 156, 700), fov=52, size=(1200, 700))


def punhado(name, at):
    grain = Peca(name, at, smooth=1)
    rng = random.Random(3)
    for n in range(8):
        a = math.tau * n / 8
        r = 0 if n == 0 else 9 + (n % 3) * 4
        spot = Vector(at) + Vector((math.cos(a) * r, math.sin(a) * r * 0.7, (rng.random() - 0.5) * 16))
        quartz(grain, ['GeodePink', 'LumeWhite', 'GeodePurple', 'BorealPink'], spot, (rng.random() - 0.5, rng.random() - 0.5, rng.random() + 0.2), 5.4 + rng.random() * 2.6, 26 + rng.random() * 12, sides=5, seed=200 + n, root=0.22)
    return grain.finish()


def municao():
    pack = Peca('Virotes', (0, 0, 0), smooth=34)
    for x, y, turn, lean in ((-15, 12, 10, 3), (15, 12, 50, -3), (0, 36, 90, 0), (0, 0, 130, 1)):
        with pack.under(Matrix.Translation((x, y, -215)) @ spin(0, lean, turn)): draw_virote(pack, (0, 0, 0))
    for z in (-96, 44):
        path = [Vector((math.cos(a) * 33, 17 + math.sin(a) * 31, z)) for a in [math.tau * i / 16 for i in range(17)]]
        ribbon(pack, crimson, path, 24, lambda t: (math.cos(t * math.tau), math.sin(t * math.tau), 0), 3, wine)
        pack.block(gold, (0, 49, z), (17, 6, 30), 2)
        pack.gem(['LumeCyan'], (0, 53, z), 4, 3, 4, sides=6)
    pieces = [pack.finish()]

    bag = Peca('Estilhacos', (600, 0, 0), smooth=40)
    rng = random.Random(8)
    with bag.under(Matrix.Translation((600, 0, 0)) @ spin(-90)):
        bag.lathe([(-6, 0, 'CharLeatherDark'), (-6, 40, 'CharLeatherDark'), (4, 58, 'CharLeatherDark'), (26, 68, 'Leather'), (52, 62, 'Leather'), (74, 44, 'Leather'), (84, 37, 'CharLeatherDark'), (92, 40, 'Leather'), (108, 54, 'Leather'), (114, 56, 'CharLeatherDark'), (108, 48, 'CharLeatherDark'), (92, 33, 'CharLeatherDark'), (80, 0, 'CharLeatherDark')], sides=14)
        bag.ring(gold, (0, 0, 84), (0, 0, 1), 43, 34, 9, sides=14, bevel=2.4)
        for a in (0.4, 0.75): bag.sweep(gold, spline([(math.cos(a) * 42, math.sin(a) * 42, 84), (math.cos(a) * 58, math.sin(a) * 58, 70), (math.cos(a) * 68, math.sin(a) * 68, 40), (math.cos(a) * 72, math.sin(a) * 72, 14)], 4), 3, sides=5)
        for a in (0.4, 0.75): bag.gem([bronze], (math.cos(a) * 72, math.sin(a) * 72, 10), 6, 8, 8, sides=6)
        for n in range(15):
            a = math.tau * n / 15 * 2.6
            r = 6 + (n % 5) * 8.4
            out = Vector((math.cos(a), math.sin(a), 0))
            quartz(bag, ['GeodePink', 'GeodePurple', 'BorealPink', 'LumeViolet', 'GeodePink'], out * r + Vector((0, 0, 78)), out * (0.12 + r / 70) + Vector((0, 0, 1)), 8 + rng.random() * 5, 54 + rng.random() * 48 - r * 0.5, sides=6, seed=400 + n, tip=0.4, root=0.1)
    pieces.append(bag.finish())
    triangles(pieces)
    export('MAGIA/municao', pieces)
    if not photos: return
    shot('municao_1virotes', (900, 700, 700), (0, 10, 0), width=520)
    shot('municao_2estilhacos', (1300, 500, 700), (600, 50, 0), width=260)


def projeteis():
    cold = ['LumeCyan', 'LumeBlue', 'LumeWhite', 'LumeBlue', 'VeilBlue', 'LumeTeal']
    pinks = ['GeodePink', 'GeodePurple', 'GeodePink', 'LumeViolet', 'BorealPink']
    pieces = []
    dart = Peca('Dardo', (0, 0, 0), smooth=1)
    quartz(dart, cold, (0, 0, -96), (0, 0, 1), 26, 190, sides=6, tip=0.62, root=0.5, lean=0.0, seed=2, waist=0.62)
    pieces.append(dart.finish())

    big = Peca('Meteoro', (0, 0, 0), smooth=1)
    quartz(big, cold, (0, 620, 0), (0, -1, 0), 300, 1500, sides=7, tip=0.5, root=0.12, lean=0.12, seed=15, waist=0.72)
    for n in range(7):
        a = math.tau * n / 7 + 0.3
        out = Vector((math.cos(a), 0, math.sin(a)))
        size = (1.0, 0.7, 0.86, 0.62, 0.94, 0.74, 0.8)[n]
        quartz(big, cold, out * 170 + Vector((0, 430 + (n % 3) * 70, 0)), out * (0.5 + 0.12 * (n % 3)) + Vector((0, -1, 0)), 150 * size, 900 * size, sides=6, tip=0.5, root=0.1, seed=500 + n, waist=0.8)
    pieces.append(big.finish())

    crust = Peca('MeteoroPedra', (0, 0, 0), smooth=1)
    rng = random.Random(21)
    for n in range(12):
        a = math.tau * n / 12 + rng.random() * 0.4
        r = 60 + rng.random() * 230
        size = 90 + rng.random() * 110
        with crust.under(Matrix.Translation((math.cos(a) * r, 560 + rng.random() * 150, math.sin(a) * r)) @ spin(rng.random() * 360, rng.random() * 360, rng.random() * 360)): crust.gem(['CavernRock', 'CavernRockDark', 'CavernRockDark', 'CavernRockLight' if n % 4 == 0 else 'CavernRock'], (0, 0, 0), size, size * 0.9, size * 0.8, sides=6, waist=size * 0.2, squash=0.8)
    pieces.append(crust.finish())

    crown = Peca('Broto', (0, 0, 0), smooth=1)
    for n in range(15):
        a = math.tau * n / 15 + (rng.random() - 0.5) * 0.25
        ring01 = n % 3
        out = Vector((math.cos(a), 0, math.sin(a)))
        size = (1.0, 0.66, 0.8)[ring01] * (0.85 + rng.random() * 0.3)
        quartz(crown, cold, out * (300, 560, 160)[ring01] + Vector((0, -120, 0)), out * (0.75, 1.15, 0.35)[ring01] + Vector((0, 1, 0)), 120 * size, 1050 * size, sides=6, tip=0.42, root=0.08, seed=600 + n, waist=0.9)
    pieces.append(crown.finish())

    chip = Peca('Lasca', (0, 0, 0), smooth=1)
    quartz(chip, cold, (0, 0, -50), (0, 0, 1), 26, 100, sides=4, tip=0.5, root=0.4, seed=31, waist=0.6)
    pieces.append(chip.finish())
    chip = Peca('LascaRosa', (0, 0, 0), smooth=1)
    quartz(chip, pinks, (0, 0, -50), (0, 0, 1), 26, 100, sides=4, tip=0.5, root=0.4, seed=31, waist=0.6)
    pieces.append(chip.finish())

    shard = Peca('Estilhaco', (0, 0, 0), smooth=1)
    quartz(shard, ['GeodePink', 'LumeWhite', 'BorealPink', 'GeodePink', 'LumeViolet'], (0, 0, -52), (0, 0, 1), 12, 104, sides=5, tip=0.55, root=0.4, seed=17, waist=0.6)
    pieces.append(shard.finish())

    stuck = Peca('VirotePreso', (0, 0, 0), smooth=34)
    draw_virote(stuck, (0, 0, -432))
    pieces.append(stuck.finish())
    triangles(pieces)
    export('MAGIA/projeteis', pieces)
    if not photos: return
    for o in pieces: o.hide_render = o.name not in ('Meteoro', 'MeteoroPedra')
    shot('projeteis_1meteoro', (3200, 900, 3200), (0, 0, 0), width=2300, cave=True)
    for o in pieces: o.hide_render = o.name != 'Broto'
    shot('projeteis_2broto', (3200, 2200, 3200), (0, 300, 0), width=3000)
    for o in pieces: o.hide_render = o.name != 'Dardo'
    shot('projeteis_3dardo', (600, 300, 300), (0, 0, 0), width=260, cave=True)


makers = {'cajado': cajado, 'grimorio': grimorio, 'cetro': cetro, 'besta': besta, 'arcabuz': arcabuz, 'municao': municao, 'projeteis': projeteis}
wanted = [name for name in makers if name in sys.argv] or list(makers)
for name in wanted:
    reset()
    makers[name]()
