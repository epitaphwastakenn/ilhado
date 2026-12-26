import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ARSENAL_kit import *

paint, shade, wear, bare, bright, dark = 'AirlinerTeal', 'DeepBlue', 'LabTeal', 'SteelGrayLight', 'SnowShadow', 'MetalPlateDark'
upright = Matrix(((1, 0, 0, 0), (0, 0, 1, 0), (0, -1, 0, 0), (0, 0, 0, 1)))
sides = 12


def outline(wide, thick, flat):
    points = []
    for i in range(6):
        for shift in (-1, 1):
            a = math.radians(60 * i + shift * 24)
            hexa = Vector((math.cos(a), math.sin(a))) * (math.cos(math.radians(30)) / math.cos(math.radians(24)))
            x, y = math.cos(a), math.sin(a)
            box = Vector((x, y)) / max(abs(x), abs(y))
            points.append(Vector(((hexa.x * (1 - flat) + box.x * flat) * wide, (hexa.y * (1 - flat) + box.y * flat) * thick)))
    return points


def bar(p, rows, tint):
    bm = bmesh.new()
    rings = []
    for (y, z), (ty, tz), wide, thick, flat in rows:
        ahead = Vector((0, ty, tz)).normalized()
        across = Vector((0, -ahead.z, ahead.y))
        rings.append([bm.verts.new(Vector((q.x, y, z)) + across * q.y) for q in outline(wide, thick, flat)])
    for i in range(1, len(rings)):
        for k in range(sides):
            face = bm.faces.new((rings[i - 1][k], rings[i - 1][(k + 1) % sides], rings[i][(k + 1) % sides], rings[i][k]))
            face.material_index = p.color(tint(i, k))
    bm.faces.new(rings[0]).material_index = p.color(bright)
    bm.faces.new(rings[-1]).material_index = p.color(bright)
    p.merge(bm)


def path(points):
    rows = []
    for i, (y, z, wide, thick, flat) in enumerate(points):
        a, b = points[max(i - 1, 0)], points[min(i + 1, len(points) - 1)]
        rows.append(((y, z), (b[0] - a[0], b[1] - a[1]), wide, thick, flat))
    return rows


def claw(p, side):
    bm = bmesh.new()
    rows = [(-94.5, 405, 0.4, 20.5, 7.4), (-100, 387, 1.8, 22, 6.6), (-107, 368, 4.0, 23, 5.0), (-116, 350, 7.0, 23, 3.0), (-126, 336, 9.8, 21.5, 0.6)]
    rings = []
    for i, (y, z, inner, outer, thick) in enumerate(rows):
        a, b = rows[max(i - 1, 0)], rows[min(i + 1, len(rows) - 1)]
        ahead = Vector((0, b[0] - a[0], b[1] - a[1])).normalized()
        across = Vector((0, -ahead.z, ahead.y)) * thick
        middle = Vector((0, y, z))
        rings.append([bm.verts.new(middle + Vector((side * x, 0, 0)) + across * k) for x, k in ((inner, -1), (outer - 2, -1), (outer, -0.4), (outer, 0.4), (outer - 2, 1), (inner, 1))])
    for i in range(1, len(rings)):
        for k in range(6):
            j = (k + 1) % 6
            face = bm.faces.new((rings[i - 1][k], rings[i - 1][j], rings[i][j], rings[i][k]))
            face.material_index = p.color(bright if k in (1, 2, 3) or i == 4 else dark if k == 5 else bare)
    for ring in (rings[0], rings[-1]): bm.faces.new(ring).material_index = p.color(bright)
    p.merge(bm)


def tape(p, low, high, radius):
    turns = 8
    step = (high - low) / turns
    rows = [(low, 0, 'CharStrap'), (low, radius - 1.6, 'CharStrap')]
    for i in range(turns):
        z = low + i * step
        rows += [(z + 0.8, radius + 0.5, 'DrillIron'), (z + step - 0.2, radius - 1.1, 'CharStrap')]
    rows += [(high, radius - 2.2, 'CharStrap'), (high, 0, 'CharStrap')]
    p.lathe(rows, sides=12)


def pe_de_cabra():
    p = Peca('Corpo', smooth=30)
    shaft = 14.4
    points = [(-13, -128, 21, 0.8, 1.0), (-10.5, -121, 21, 2.4, 1.0), (-6, -106, 20.2, 6.2, 0.9), (-2.4, -92, 18, 9.6, 0.6), (-0.6, -78, 15.6, 12.6, 0.25), (0, -64, shaft, shaft, 0)]
    points += [(0, z, shaft, shaft, 0) for z in (-40, 60, 96, 142, 190, 238, 284, 326, 360)]
    center, bend = (-50, 382), 50
    for k in range(0, 9):
        a = math.radians(k * 20.5)
        grown = k / 8
        points.append((center[0] + math.cos(a) * bend, center[1] + math.sin(a) * bend * 1.12, shaft + (20 - shaft) * max(0, grown - 0.45) / 0.55, shaft - 5.6 * max(0, grown - 0.45) / 0.55, max(0, grown - 0.45) / 0.55 * 0.8))
    points.append((-97.5, 396, 21, 7.4, 0.95))
    rows = path(points)
    total = len(rows)
    worn = {(8, 3), (9, 3), (11, 7), (13, 11), (14, 11), (15, 5), (16, 1), (17, 1), (18, 9), (19, 9), (20, 9), (21, 3), (22, 3)}
    ragged = {0: 0, 2: 1, 4: 0, 6: 2, 8: 1, 10: 0}

    def tint(i, k):
        edge = k % 2 == 1
        if i <= 2: return bright
        if i == 3: return bare if edge else bright
        if i == 4: return bare
        if i >= total - 3 - (ragged[k] if not edge else 2): return bare
        if edge: return bare if (i, k) in worn else wear
        return paint
    bar(p, rows, tint)
    for side in (-1, 1): claw(p, side)
    tape(p, -62, 62, 17)
    for z in (72, 84): p.ring('DrillPaint', (0, 0, z), (0, 0, 1), 16.2, 10, 6, sides=12, bevel=1.2)
    for y, z, w, t, turn in ((0, 164, 8, 26, 90), (0, 270, 7, 18, 30), (0, 214, 6, 15, 270), (0, 312, 7, 22, 210), (0, 124, 5, 12, 330)):
        with p.under(spin(0, 0, turn)):
            half = shaft * math.cos(math.radians(30))
            bm = bmesh.new()
            shape = [(-w, -t * 0.5), (-w * 0.2, -t), (w * 0.9, -t * 0.4), (w * 0.5, t * 0.3), (w, t * 0.8), (-w * 0.3, t), (-w * 0.8, t * 0.35)]
            bm.faces.new([bm.verts.new((x * 0.62, half + 0.3, z + q * 0.5)) for x, q in shape]).material_index = p.color(bare)
            bmesh.ops.triangulate(bm, faces=bm.faces)
            for f in bm.faces:
                if f.normal.y < 0: f.normal_flip()
            p.merge(bm, recalc=False)
    bmesh.ops.transform(p.bm, matrix=upright, verts=p.bm.verts)
    p.pivot = Vector((upright @ p.pivot.to_4d())[:3])
    return p.finish()


reset()
made = pe_de_cabra()
triangles([made])
export('MELEE/pe_de_cabra')
folder = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'shots', 'modelos', 'pe_de_cabra')
shoot(folder + '_1.png', (3000, 160, 0), (0, 160, 0), width=720, size=(460, 820))
shoot(folder + '_2.png', (1700, 700, 2300), (0, 160, 0), width=720, size=(460, 820))
shoot(folder + '_3.png', (1600, 1050, 1500), (0, 380, 40), width=240, size=(620, 820))
shoot(folder + '_4.png', (1500, 200, 1900), (0, -70, 0), width=220, size=(620, 820))
