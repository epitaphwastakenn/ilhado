import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Matrix, Vector
from CURRAL_kit import *
from CURRAL_pecas import solid, gable

storey = 3.2
white = 'PlasterWhite'


def barnpost(name='Poste', size=0.24, color='TimberRedDark'):
    p = Shape()
    p.box((0, 0, 1.59), (size, size, 3.24), color, 0.014, None, None, 1)
    p.box((0, 0, 0.1), (size + 0.04, size + 0.04, 0.22), 'StoneBlock', 0.014, None, None, 1)
    p.done(name)


def celeiro_parede():
    s = Shape()
    for side in (-1, 1): wallboards(s, -1.44, 1.44, -0.03, 3.14, side * 0.055, 0.045, reds, 3 + side, 0.24)
    s.box((0, 0, 1.55), (2.9, 0.07, 3.16), 'TimberRedDark', 0.0)
    for side in (-1, 1):
        y = side * 0.092
        for z in (0.1, 1.6, 3.06): s.box((0, y, z), (2.84, 0.034, 0.13), white, 0.005, None, None, 1)
        for d in (1, -1): s.beam((-1.34 * d, y + side * 0.003, 0.2), (1.34 * d, y + side * (0.003 if d > 0 else 0.006), 1.5), 0.11, 0.03, white, 0.004, (0, 1, 0), None, 1)
        for x in (-1.2, 0, 1.2):
            for z in (0.1, 1.6, 3.06): nail(s, x, y + side * 0.018, z, (0, side, 0), 0.013)
    s.done('Corpo')
    barnpost()


def celeiro_portao():
    s = Shape()
    for side in (-1, 1): s.box((side * 1.37, 0, 1.55), (0.18, 0.17, 3.16), 'TimberRedDark', 0.01, None, None, 1)
    s.box((0, 0, 2.93), (2.9, 0.16, 0.42), 'TimberRed', 0.01, None, None, 1)
    for side in (-1, 1):
        s.box((0, side * 0.1, 2.76), (2.86, 0.034, 0.11), white, 0.005, None, None, 1)
        s.box((0, side * 0.1, 3.08), (2.86, 0.034, 0.11), white, 0.005, None, None, 1)
        for x in (-1.3, 1.3): s.box((x, side * 0.1, 1.36), (0.1, 0.034, 2.7), white, 0.005, None, None, 1)
    points = [(math.cos(math.radians(a)) * 0.1, math.sin(math.radians(a)) * 0.115) for a in range(-50, 231, 28)]
    for side in (-1, 1): s.tube([(x, side * 0.115, 2.93 + z) for x, z in points], 0.018, 5, 'Rust')
    s.done('Corpo')
    barnpost()
    for name, hinge, side in (('FolhaE', 1.265, -1), ('FolhaD', -1.265, 1)):
        f = Shape()
        x0, x1 = sorted((hinge + side * 0.01, hinge + side * 1.255))
        wallboards(f, x0, x1, 0.05, 2.68, 0, 0.05, reds, 5 + side, 0.21)
        for y in (-0.04, 0.04):
            for z in (0.14, 1.36, 2.58): f.box(((x0 + x1) / 2, y, z), (1.22, 0.03, 0.13), white, 0.004, None, None, 1)
            for x in (x0 + 0.07, x1 - 0.07): f.box((x, y, 1.36), (0.12, 0.032, 2.6), white, 0.004, None, None, 1)
            f.beam((hinge + side * 0.1, y * 1.05, 0.2), (hinge + side * 1.15, y * 1.05, 1.3), 0.1, 0.028, white, 0.003, (0, 1, 0), None, 1)
            f.beam((hinge + side * 0.1, y * 1.05, 2.52), (hinge + side * 1.15, y * 1.05, 1.42), 0.1, 0.028, white, 0.003, (0, 1, 0), None, 1)
        for z in (0.5, 2.25):
            for y in (-0.064, 0.064): f.beam((hinge, y, z), (hinge + side * 0.5, y, z), 0.05, 0.014, 'MetalDark', 0.003, (0, 1, 0), None, 1)
        for y in (-0.07, 0.07): f.ring((hinge + side * 1.14, y * 1.15, 1.08), 0.055, 0.011, 'MetalDark', 12, 5, spin('X', 90))
        f.done(name, 42, (hinge, 0, 0))


knee, kneez, ridge = 0.45, 1.75, 2.75


def profile(x):
    t = -x
    if t >= knee: return kneez * (1.5 - t) / (1.5 - knee)
    return kneez + (ridge - kneez) * (knee - t) / (knee + 1.5)


def celeiro_oitao():
    s = Shape()
    cuts = [-1.47 + 0.245 * i for i in range(13)]
    cuts[4] = -knee
    for i in range(12):
        a, b = cuts[i] + 0.003, cuts[i + 1] - 0.003
        for side in (-1, 1):
            y = side * 0.05 + 0.0225
            s.panel([(a, -0.06), (b, -0.06), (b, profile(b) - 0.02), (a, max(-0.05, profile(a) - 0.02))], 0.045, facing((0, y, 0), (0, -1, 0)), pick(reds, i * 2.3 + side), 0.0)
    for side in (-1, 1):
        s.box((0, side * 0.095, 0.04), (2.92, 0.034, 0.13), white, 0.004, None, None, 1)
        for (a, b) in ((-1.62, -knee), (-knee, 1.5)):
            za = profile(a) if a > -1.5 else -0.2
            s.beam((a, side * 0.125, za + 0.03), (b, side * 0.125, profile(b) + 0.03), 0.2, 0.075, white, 0.005, (0, 1, 0), None, 1)
        for d in (1, -1): s.beam((0.55 - 0.3 * d, side * (0.1 + 0.004 * d), 0.5), (0.55 + 0.3 * d, side * (0.1 + 0.004 * d), 1.45), 0.07, 0.026, white, 0.0, (0, 1, 0))
        for x in (0.2, 0.9): s.box((x, side * 0.1, 0.98), (0.08, 0.036, 1.08), white, 0.004, None, None, 1)
        for z in (0.46, 1.5): s.box((0.55, side * 0.1, z), (0.78, 0.036, 0.08), white, 0.004, None, None, 1)
    s.done('Corpo')


def celeiro_telhado():
    s = Shape()
    eave = (1.5 + 0.3, -0.5)
    def slab(a, b): solid(s, [(-1.5, a[0], a[1]), (1.5, a[0], a[1]), (1.5, b[0], b[1]), (-1.5, b[0], b[1])], 0.05, 'WoodDark')
    slab(eave, (knee, kneez))
    slab((knee, kneez), (-1.5, ridge))
    boardroof(s, -1.5, 1.5, eave[0], eave[1] + 0.04, knee, kneez + 0.05, 9, ('RoofSlate', 'RoofSlateDark', 'RoofSlate', 'RoofSlate'), 3, 0.035)
    boardroof(s, -1.5, 1.5, knee, kneez + 0.05, -1.5, ridge + 0.05, 8, ('RoofSlate', 'RoofSlateDark', 'RoofSlate', 'RoofSlate'), 8, 0.035)
    s.beam((-1.5, -1.45, ridge + 0.12), (1.5, -1.45, ridge + 0.12), 0.05, 0.2, 'RoofSlateDark', 0.008, (0, 0, 1) if False else (0, 1, 0), None, 1)
    for x in (-1.2, 0, 1.2):
        s.beam((x, eave[0] - 0.05, eave[1] + 0.0), (x, knee, kneez - 0.06), 0.09, 0.12, 'WoodDark', 0.0, (1, 0, 0))
        s.beam((x, knee, kneez - 0.06), (x, -1.5, ridge - 0.06), 0.09, 0.12, 'WoodDark', 0.0, (1, 0, 0))
    s.beam((-1.5, knee, kneez - 0.12), (1.5, knee, kneez - 0.12), 0.12, 0.12, 'WoodDark', 0.0)
    s.done('Corpo')


def glasswall(s, g, x0, x1, low, high, cols, rows, frame='PlasterWhite', y=0.0):
    for i in range(cols + 1): s.box((x0 + (x1 - x0) * i / cols, y, (low + high) / 2), (0.055, 0.07, high - low), frame, 0.004, None, None, 1)
    for k in range(rows + 1): s.box(((x0 + x1) / 2, y, low + (high - low) * k / rows), (x1 - x0, 0.06, 0.05), frame, 0.004, None, None, 1)
    for i in range(cols):
        for k in range(rows):
            a, b = x0 + (x1 - x0) * i / cols + 0.02, x0 + (x1 - x0) * (i + 1) / cols - 0.02
            c, d = low + (high - low) * k / rows + 0.02, low + (high - low) * (k + 1) / rows - 0.02
            g.box(((a + b) / 2, y, (c + d) / 2), (b - a, 0.014, d - c), 'Glass', 0.0)


def brickbase(s, x0, x1, top):
    s.box(((x0 + x1) / 2, 0, top / 2 - 0.02), (x1 - x0, 0.17, top), 'Brick', 0.006, None, None, 1)
    rows = 4
    for r in range(rows):
        n = max(1, round((x1 - x0) / 0.3))
        for i in range(n):
            if noise(r * 5 + i * 2.3 + x0) < 0.45: continue
            a = x0 + (x1 - x0) * (i + 0.02) / n
            for side in (-1, 1): s.box((a + (x1 - x0) / n * 0.48, side * 0.083, (r + 0.5) * top / rows - 0.02), ((x1 - x0) / n * 0.9, 0.022, top / rows * 0.82), pick(('Brick', 'RoofTile', 'Clay', 'RoofTileDark'), r * 3 + i), 0.0)
    s.box(((x0 + x1) / 2, 0, top), (x1 - x0, 0.24, 0.055), 'PaleRock', 0.008, None, None, 1)


def estufa_parede():
    s, g = Shape(), Shape()
    brickbase(s, -1.44, 1.44, 0.62)
    glasswall(s, g, -1.4, 1.4, 0.66, 3.12, 4, 2)
    s.done('Corpo')
    g.done('Vidro')
    barnpost('Poste', 0.15, 'PlasterWhite')


def estufa_porta():
    s, g = Shape(), Shape()
    for side in (-1, 1):
        x0, x1 = sorted((side * 1.44, side * 0.66))
        brickbase(s, x0, x1, 0.62)
        glasswall(s, g, x0 + 0.03, x1 - 0.03, 0.66, 3.12, 1, 2)
        s.box((side * 0.66, 0, 1.55), (0.09, 0.12, 3.14), white, 0.006, None, None, 1)
    glasswall(s, g, -0.64, 0.64, 2.3, 3.12, 2, 1)
    s.done('Corpo')
    g.done('Vidro')
    barnpost('Poste', 0.15, 'PlasterWhite')
    f, v = Shape(), Shape()
    hinge = 0.6
    glasswall(f, v, -0.56, 0.56, 0.5, 2.2, 2, 3, 'PlasterMint')
    f.box((0, 0, 0.28), (1.17, 0.055, 0.44), 'PlasterMint', 0.006, None, None, 1)
    for y in (-0.05, 0.05): f.lathe([(0.03, 0, 'Brass'), (0.012, 0.02, 'Brass'), (0.03, 0.04, 'Brass'), (0, 0.055, 'Brass')], 8, facing((-0.5, y * 0.7, 1.05), (0, math.copysign(1, y), 0)))
    f.done('FolhaE', 42, (hinge, 0, 0))
    v.done('VidroFolhaE', 42, (hinge, 0, 0))


rise = 1.55


def estufa_oitao():
    s, g = Shape(), Shape()
    top = lambda x: rise * (x + 1.5) / 3
    s.box((0, 0, 0.02), (2.96, 0.07, 0.07), white, 0.004, None, None, 1)
    s.beam((-1.62, 0, top(-1.62) + 0.05), (1.5, 0, rise + 0.05), 0.12, 0.17, white, 0.005, (0, 1, 0), None, 1)
    for x in (-0.7, 0.0, 0.7, 1.46): s.box((x, 0, top(x) / 2), (0.055, 0.065, top(x)), white, 0.004, None, None, 1)
    for a, b in ((-1.4, -0.72), (-0.68, -0.02), (0.02, 0.68), (0.72, 1.44)): g.panel([(a, 0.04), (b, 0.04), (b, top(b)), (a, top(a))], 0.014, facing((0, 0.007, 0), (0, -1, 0)), 'Glass', 0.0)
    s.done('Corpo')
    g.done('Vidro')


def estufa_telhado():
    s, g = Shape(), Shape()
    z = lambda y: rise * (1.5 - y) / 3
    e = 1.72
    for i in range(5):
        x = -1.47 + 2.94 * i / 4
        s.beam((x, e, z(e)), (x, -1.5, z(-1.5)), 0.055, 0.08, white, 0.004, (1, 0, 0), None, 1)
    for y in (1.69, 0.6, -0.45): s.beam((-1.5, y, z(y)), (1.5, y, z(y)), 0.06, 0.06, white, 0.004, (0, 0, 1), None, 1)
    s.beam((-1.5, -1.45, z(-1.45) + 0.03), (1.5, -1.45, z(-1.45) + 0.03), 0.1, 0.14, white, 0.006, (0, 0, 1), None, 1)
    for i in range(4):
        a, b = -1.45 + 2.94 * i / 4, -1.49 + 2.94 * (i + 1) / 4
        for lo, hi in ((1.66, 0.63), (0.57, -0.42), (-0.48, -1.4)): solid(g, [(a, lo, z(lo)), (b, lo, z(lo)), (b, hi, z(hi)), (a, hi, z(hi))], 0.014, 'Glass')
    s.done('Corpo')
    g.done('Vidro')


def moinho_vento():
    s = Shape()
    n = 8
    ring = lambda r, z: [Vector((math.cos(math.tau * (i + 0.5) / n) * r, math.sin(math.tau * (i + 0.5) / n) * r, z)) for i in range(n)]
    for row in range(3):
        r = 1.5 - row * 0.05
        for i in range(16):
            a = math.tau * (i + 0.5 * (row % 2)) / 16
            rock(s, (math.cos(a) * (r - 0.14), math.sin(a) * (r - 0.14), -0.2 + row * 0.36), (0.6, 0.34, 0.37), pick(stones, row * 5 + i * 1.3), row * 17 + i, spin('Z', math.degrees(a) + 90), 0.04)
    s.lathe([(1.34, -0.35, 'RockDark'), (1.3, 0.72, 'RockDark')], 16)
    s.lathe([(1.5, 0.7, 'PlankDark'), (1.5, 0.78, 'PlankDark'), (1.2, 0.8, 'PlankDark')], 8, None, (True, True), 0.5)
    levels = [(1.28, 0.76), (1.16, 1.55), (1.06, 2.35), (0.96, 3.15), (0.87, 3.95), (0.8, 4.7)]
    for k in range(len(levels) - 1):
        lo, hi = ring(*levels[k]), ring(levels[k + 1][0] + 0.03, levels[k + 1][1] + 0.05)
        for i in range(n):
            a, b, c, d = lo[i], lo[(i + 1) % n], hi[(i + 1) % n], hi[i]
            for h in range(3):
                t0, t1 = h / 3, (h + 1) / 3
                p = [a.lerp(d, t0), b.lerp(c, t0), b.lerp(c, t1), a.lerp(d, t1)]
                out = ((p[0] + p[1]) / 2)
                out.z = 0
                out.normalize()
                wallpiece(s, p, out, 0.045, pick(('PlasterWhite', 'PlasterCream', 'PlasterWhite', 'Canvas'), k * 7 + i * 1.3 + h))
    for i in range(n):
        a, b = ring(1.3, 0.76)[i], ring(0.82, 4.75)[i]
        s.beam(a, b, 0.1, 0.1, 'WoodDark', 0.0, (b - a).cross(Vector((a.y, -a.x, 0))))
    s.lathe([(0.9, 4.68, 'WoodDark'), (0.96, 4.72, 'WoodDark'), (0.96, 4.82, 'WoodDark'), (0.6, 4.84, 'WoodDark')], 16)
    y = -1.2
    s.box((0, y + 0.06, 1.62), (0.86, 0.2, 1.74), 'WoodDark', 0.01, None, None, 1)
    for k in range(4): s.box((-0.27 + k * 0.18, y - 0.06, 1.6), (0.172, 0.05, 1.62), pick(planks, k * 2.2), 0.005, None, None, 1)
    for z in (1.1, 2.1): s.beam((-0.34, y - 0.095, z), (0.2, y - 0.095, z), 0.06, 0.016, 'MetalDark', 0.003, (0, 1, 0), None, 1)
    s.ring((0.26, y - 0.1, 1.55), 0.05, 0.01, 'MetalDark', 10, 4, spin('X', 90))
    for k in range(3): s.box((0, y - 0.28 - k * 0.27, 0.5 - k * 0.24), (1.0, 0.3, 0.62), 'PaleRock', 0.014, None, None, 1)
    s.beam((0.82, -1.0, 1.55), (0.82, -1.52, 1.16), 0.2, 0.12, 'WoodLight', 0.006, (1, 0, 0) if False else (0, 0, 1), None, 1)
    s.cushion((0.82, -1.68, 0.38), (0.46, 0.4, 0.82), 'Canvas', 0.13, 0.03, None, 6)
    s.lathe([(0.17, 0.72, 'Canvas'), (0.2, 0.86, 'Canvas'), (0.17, 0.87, 'Canvas'), (0.15, 0.8, 'PlasterWhite'), (0, 0.84, 'PlasterWhite')], 12, Matrix.Translation((0.82, -1.68, 0)), (False, False))
    for h in (3.0, 3.95):
        r = 1.06 - (h - 2.6) * 0.1
        s.box((0, -r + 0.05, h), (0.4, 0.16, 0.5), 'WoodDark', 0.008, None, None, 1)
        s.box((0, -r - 0.035, h), (0.3, 0.02, 0.4), 'Black', 0.0)
        for d in (0, 1): s.box((0, -r - 0.05, h), (0.3 if d else 0.03, 0.02, 0.03 if d else 0.4), white, 0.0)
    s.done('Corpo')
    c = Shape()
    top = 4.84
    c.lathe([(0.9, top, 'WoodDark'), (0.98, top + 0.06, 'RoofShingle'), (0.9, top + 0.4, 'RoofShingleDark'), (0.72, top + 0.75, 'RoofShingle'), (0.42, top + 1.05, 'RoofShingleDark'), (0.1, top + 1.2, 'RoofShingle'), (0, top + 1.32, 'BrassDark')], 14)
    c.tube([(0, 0.5, top + 0.45), (0, -1.32, top + 0.5)], 0.09, 8, 'WoodDark')
    c.box((0, -0.86, top + 0.46), (0.4, 0.26, 0.4), 'WoodDark', 0.02, None, None, 1)
    c.beam((0, 0.8, top + 0.5), (0, 1.9, top + 0.7), 0.08, 0.08, 'WoodDark', 0.008, (1, 0, 0), None, 1)
    c.panel([(1.45, top + 0.35), (2.2, top + 0.3), (2.3, top + 1.15), (1.5, top + 0.95)], 0.035, Matrix(((0, 0, 1, -0.0175), (1, 0, 0, 0), (0, 1, 0, 0), (0, 0, 0, 1))), 'TimberRed', 0.006, 1)
    c.done('Cabeca', 42, (0, 0, top))
    f = Shape()
    hub = Vector((0, -1.3, top + 0.5))
    f.lathe([(0.17, 0, 'MetalDark'), (0.2, 0.06, 'WoodDark'), (0.2, 0.22, 'WoodDark'), (0.1, 0.28, 'Brass'), (0, 0.31, 'Brass')], 12, facing(hub + Vector((0, 0.08, 0)), (0, -1, 0)))
    for i in range(4):
        turn = spin('Y', i * 90 + 45)
        at = lambda x, y, z: hub + turn @ Vector((x, y, z))
        f.beam(at(0, -0.05, 0), at(0, -0.05, 2.5), 0.085, 0.085, 'WoodDark', 0.006, turn @ Vector((1, 0, 0)), None, 1)
        twist = 0.11
        corners = [at(0.06, -0.06, 0.5), at(0.62, -0.06 + twist, 0.5), at(0.56, -0.06 + twist, 2.42), at(0.06, -0.06, 2.42)]
        wallpiece(f, corners, Vector((0, -1, 0)), 0.018, ('ClothWhite', 'Canvas', 'ClothWhite', 'TimberRed')[i])
        for k in range(7):
            z = 0.5 + 1.92 * k / 6
            f.beam(at(-0.06, -0.1, z), at(0.62, -0.1 + twist, z), 0.03, 0.03, 'WoodLight', 0.0, turn @ Vector((0, 0, 1)))
        f.beam(at(0.62, -0.1 + twist, 0.48), at(0.57, -0.1 + twist, 2.44), 0.03, 0.03, 'WoodLight', 0.0, turn @ Vector((1, 0, 0)))
    f.done('Pas', 42, tuple(hub))


def wallpiece(s, corners, out, thick, color):
    import bmesh
    piece = bmesh.new()
    c = [Vector(p) for p in corners]
    top = [piece.verts.new(p + out * thick) for p in c]
    low = [piece.verts.new(p) for p in c]
    piece.faces.new(top)
    piece.faces.new(list(reversed(low)))
    for i in range(4): piece.faces.new((low[i], low[(i + 1) % 4], top[(i + 1) % 4], top[i]))
    bmesh.ops.recalc_face_normals(piece, faces=list(piece.faces))
    s.take(piece, Matrix.Identity(4), color)


def moinho_mao():
    s = Shape()
    for i in range(4):
        a = math.tau * (i + 0.5) / 4
        s.beam((math.cos(a) * 0.42, math.sin(a) * 0.42, -0.25), (math.cos(a) * 0.3, math.sin(a) * 0.3, 0.6), 0.09, 0.09, 'WoodDark', 0.01, (0, 1, 0), None, 1)
        b = math.tau * (i + 1.5) / 4
        s.beam((math.cos(a) * 0.37, math.sin(a) * 0.37, 0.2), (math.cos(b) * 0.37, math.sin(b) * 0.37, 0.2), 0.06, 0.04, 'PlankDark', 0.006, (0, 0, 1), None, 1)
    s.lathe([(0.5, 0.58, 'PlankDark'), (0.52, 0.6, 'PlankLight'), (0.52, 0.72, 'PlankLight'), (0.48, 0.72, 'PlankLight'), (0.46, 0.64, 'PlasterCream'), (0, 0.64, 'PlasterCream')], 20)
    s.lathe([(0.37, 0.62, 'RockMid'), (0.385, 0.65, 'RockLight'), (0.385, 0.79, 'RockLight'), (0.36, 0.81, 'RockMid'), (0, 0.81, 'RockMid')], 20)
    s.beam((0, -0.46, 0.66), (0, -0.68, 0.58), 0.16, 0.04, 'PlankLight', 0.006, (0, 0, 1), None, 1)
    for x in (-0.08, 0.08): s.beam((x, -0.46, 0.69), (x, -0.68, 0.61), 0.02, 0.08, 'PlankDark', 0.003, (0, 0, 1), None, 1)
    s.lathe([(0.0, -0.03, 'Canvas'), (0.16, -0.03, 'Canvas'), (0.2, 0.1, 'Canvas'), (0.17, 0.3, 'Canvas'), (0.185, 0.34, 'Canvas'), (0.15, 0.335, 'Canvas'), (0.13, 0.28, 'PlasterWhite'), (0, 0.32, 'PlasterWhite')], 14, Matrix.Translation((0, -0.74, 0)), (False, False))
    s.done('Corpo')
    p = Shape()
    p.lathe([(0.35, 0.815, 'RockDark'), (0.36, 0.83, 'StoneBlock'), (0.36, 0.96, 'StoneBlock'), (0.33, 0.985, 'RockLight'), (0.1, 0.97, 'RockMid'), (0.07, 0.9, 'Hay'), (0, 0.91, 'Hay')], 20)
    for k in range(8):
        a = math.tau * k / 8
        p.beam((math.cos(a) * 0.14, math.sin(a) * 0.14, 0.978), (math.cos(a + 0.3) * 0.31, math.sin(a + 0.3) * 0.31, 0.986), 0.02, 0.01, 'RockDark', 0.0)
    p.tube([(0.26, 0, 0.95), (0.26, 0, 1.2)], 0.024, 8, 'WoodLight')
    p.lathe([(0.03, 1.18, 'WoodLight'), (0.038, 1.22, 'WoodLight'), (0, 1.25, 'WoodLight')], 8, Matrix.Translation((0.26, 0, 0)))
    p.done('Pedra')


def forno_barro():
    s = Shape()
    w = 1.5
    for row in range(3):
        for side in range(4):
            turn = spin('Z', side * 90)
            for k in range(4):
                x = -0.56 + 0.375 * k + (0.06 if row % 2 else -0.02)
                if side == 0 and row < 2 and k in (1, 2): continue
                p = turn @ Vector((x, -0.63, -0.13 + row * 0.3))
                rock(s, p, (0.4, 0.3, 0.32), pick(stones, row * 7 + side * 3 + k * 1.3), row * 31 + side * 7 + k, turn, 0.04)
    s.box((0, 0.12, 0.28), (1.2, 1.0, 0.86), 'RockDark', 0.0)
    for k in range(7): log(s, 0, 0, -0.3, 0.3, 0.06, pick(('BarkLight', 'BarkDark', 'BirchBark'), k), 'LogEnd', 7, 0, k) if False else s.tube([(-0.19 + (k % 4) * 0.125 + (0.06 if k > 3 else 0), -0.7, 0.07 + (k // 4) * 0.11), (-0.19 + (k % 4) * 0.125 + (0.06 if k > 3 else 0), -0.3, 0.07 + (k // 4) * 0.11)], 0.056, 7, pick(('BarkLight', 'BarkDark', 'BirchBark'), k * 1.7))
    s.box((0, 0, 0.73), (w + 0.06, w + 0.06, 0.12), 'PaleRock', 0.025, None, None, 1)
    import bmesh
    dome = bmesh.new()
    sides, rings = 24, 8
    base = Vector((0, 0.06, 0.79))
    gap = {k % sides for k in range(-3, 3)}
    rows = {}
    for shell, (r, hgt) in enumerate(((0.68, 0.74), (0.52, 0.56))):
        for j in range(rings + 1):
            phi = math.pi / 2 * j / rings
            for i in range(sides):
                a = math.tau * i / sides - math.pi / 2
                k = 1 + (0.02 * (noise(i * 3 + j * 7) - 0.5) if shell == 0 else 0)
                if j == rings and i > 0: rows[shell, j, i] = rows[shell, j, 0]; continue
                rows[shell, j, i] = dome.verts.new(base + Vector((math.cos(a) * math.cos(phi) * r * k, math.sin(a) * math.cos(phi) * r * k, math.sin(phi) * hgt)))
    lintel = 4
    def quad(points, shell):
        out = []
        for p in points:
            if p not in out: out.append(p)
        if len(out) < 3: return
        f = dome.faces.new(out if shell == 0 else list(reversed(out)))
        f.material_index = s.slot('Clay' if shell == 0 else 'Soot')
    for shell in (0, 1):
        for j in range(rings):
            for i in range(sides):
                if j < lintel and i in gap: continue
                n = (i + 1) % sides
                quad([rows[shell, j, i], rows[shell, j, n], rows[shell, j + 1, n], rows[shell, j + 1, i]], shell)
    first, last = (-3) % sides, 3
    for j in range(lintel):
        for i, flip in ((first, 0), (last, 1)):
            quad([rows[0, j, i], rows[0, j + 1, i], rows[1, j + 1, i], rows[1, j, i]], flip)
    for k in range(-3, 3):
        i, n = k % sides, (k + 1) % sides
        quad([rows[0, lintel, i], rows[0, lintel, n], rows[1, lintel, n], rows[1, lintel, i]], 1)
    bmesh.ops.recalc_face_normals(dome, faces=list(dome.faces))
    s.take(dome, Matrix.Identity(4))
    arch = [(math.cos(math.radians(a)) * 0.46, -0.6, 0.79 + math.sin(math.radians(a)) * 0.52) for a in range(0, 181, 15)]
    for k in range(12):
        p, q = Vector(arch[k]), Vector(arch[k + 1])
        turn = Matrix.Rotation(-math.atan2(q.z - p.z, q.x - p.x), 3, 'Y')
        s.box((p + q) / 2, ((q - p).length * 0.96, 0.17, 0.13), pick(('Brick', 'RoofTile', 'RoofTileDark'), k * 1.9), 0.01, turn, None, 1)
        out = Vector((((p + q) / 2).x, 0, ((p + q) / 2).z - 0.79))
        middle = (p + q) / 2 + out.normalized() * 0.07 + Vector((0, 0.2, 0))
        s.box(middle, ((q - p).length * 1.34, 0.28, 0.25), 'Clay', 0.0, turn)
    s.lathe([(0.17, 1.38, 'Clay'), (0.13, 1.5, 'Clay'), (0.12, 1.86, 'Clay'), (0.16, 1.9, 'RoofTile'), (0.16, 1.95, 'RoofTile'), (0.1, 1.95, 'Soot'), (0.09, 1.7, 'Soot'), (0, 1.69, 'Soot')], 12, Matrix.Translation((0, 0.28, 0)), (True, False))
    for i, a in enumerate((20, 60, 100, 140, 200, 240, 300, 340)):
        t = math.radians(a)
        s.rivet((math.cos(t) * 0.655, 0.06 + math.sin(t) * 0.655 if math.sin(t) > -0.6 else 0.06 + math.sin(t) * 0.6, 0.95), (math.cos(t), math.sin(t), 0.25), 0.05, ('LabTeal', 'PlasterOchre')[i % 2], 8)
    s.tube([(0.84, -0.5, 0.0), (0.72, -0.62, 1.3)], 0.018, 6, 'WoodLight')
    s.box((0.706, -0.634, 1.45), (0.25, 0.02, 0.32), 'PlankLight', 0.008, spin('Z', 20), None, 1)
    s.done('Corpo')
    b = Shape()
    for i in range(16): b.blob((-0.3 + 0.6 * noise(i), 0.3 + 0.16 * noise(i * 3), 0.815), (0.055, 0.045, 0.035), ('Ember', 'Fire', 'Ember')[i % 3], i, 0.2, 1)
    b.done('Brilho')


def espantalho():
    s = Shape()
    s.tube([(0, 0.03, -0.4), (0.01, 0.03, 0.8), (0, 0.03, 1.66)], [0.045, 0.04, 0.035], 7, 'BarkLight')
    s.tube([(-0.82, 0.02, 1.36), (0, 0.0, 1.39), (0.82, 0.02, 1.35)], [0.026, 0.032, 0.026], 6, 'BarkLight')
    for side in (-1, 1): straw(s, (side * 0.76, 0.0, 1.345), (0.05, 0.03, 0.04), 16, 3 + side, 0.22, 0.4)
    straw(s, (0, 0, 0.56), (0.12, 0.08, 0.06), 22, 9, 0.24, -1.6)
    straw(s, (0, 0, 0.01), (0.3, 0.3), 14, 19, 0.2, 0.3)
    s.cushion((0, -0.01, 1.74), (0.31, 0.29, 0.36), 'CharCanvas', 0.14, 0.02, None, 6)
    for x in (-0.07, 0.07): s.rivet((x, -0.15, 1.79), (x * 0.9, -1, 0.05), 0.026, 'Black', 8)
    s.lathe([(0.028, 0, 'ClothOrange'), (0.016, 0.06, 'ClothOrange'), (0, 0.12, 'ClothOrange')], 7, facing((0, -0.145, 1.735), (0, -1, -0.15)))
    for k in range(6): s.beam((-0.085 + k * 0.034, -0.156, 1.655 - 0.012 * (1 if 0 < k < 5 else -1)), (-0.085 + k * 0.034, -0.156, 1.68 - 0.012 * (1 if 0 < k < 5 else -1)), 0.006, 0.006, 'Black', 0.0)
    s.tube([(-0.1, -0.15, 1.685), (-0.05, -0.162, 1.66), (0.05, -0.162, 1.66), (0.1, -0.15, 1.685)], 0.006, 4, 'Black')
    s.ring((0, 0, 1.56), 0.085, 0.014, 'Rope', 12, 5)
    straw(s, (0, 0, 1.56), (0.08, 0.08, 0.03), 12, 29, 0.13, -0.8)
    s.done('Corpo')
    for index, (coat, cuff, patch, hat, band, leg) in enumerate((('ClothRed', 'ClothNavy', 'ClothYellow', 'Hay', 'ClothRed', 'Denim'), ('ClothBlack', 'PlasterWhite', 'ClothRed', 'ClothBlack', 'ClothRed', 'ClothGray'), ('ClothYellow', 'PaintGreen', 'ClothPink', 'PaintGreen', 'ClothOrange', 'ClothGreen'))):
        t = Shape()
        torso = [(0.18, 0.78, coat), (0.22, 0.84, coat), (0.2, 1.05, coat), (0.235, 1.32, coat), (0.2, 1.45, coat), (0.09, 1.54, coat)]
        if index == 2: torso = [(0.34, 0.6, coat), (0.3, 0.75, coat)] + torso[2:]
        t.lathe(torso, 14, None, (True, True), 0, 0.68)
        for side in (-1, 1): t.tube([(side * 0.16, 0, 1.4), (side * 0.42, 0.0, 1.37), (side * 0.72, 0.01, 1.325)], [0.1, 0.085, 0.1], 9, coat)
        for side in (-1, 1): t.tube([(side * 0.68, 0.01, 1.33), (side * 0.735, 0.01, 1.322)], [0.108, 0.113], 9, cuff)
        for k in range(3): t.rivet((0, -0.15 - 0.006 * k, 0.95 + k * 0.17), (0, -1, 0), 0.018, patch, 8)
        t.box((0.11, -0.142, 0.98), (0.11, 0.02, 0.12), patch, 0.004, spin('Z', 14), None, 1)
        if index != 2:
            for side in (-1, 1): t.tube([(side * 0.09, 0, 0.84), (side * 0.1, 0.0, 0.58), (side * 0.13, -0.01, 0.34)], [0.1, 0.085, 0.095], 9, leg)
        if index == 0: t.lathe([(0.36, 1.87, hat), (0.37, 1.885, hat), (0.17, 1.915, hat), (0.155, 1.93, band), (0.15, 1.975, band), (0.14, 1.98, hat), (0.11, 2.07, hat), (0, 2.09, hat)], 16)
        if index == 1:
            t.lathe([(0.27, 1.88, hat), (0.275, 1.9, hat), (0.15, 1.905, hat), (0.15, 1.95, band), (0.155, 1.951, hat), (0.165, 2.2, hat), (0, 2.205, hat)], 16)
            for side in (-1, 1): t.panel([(0.0, -0.035), (side * 0.09, -0.06), (side * 0.09, 0.06), (0.0, 0.035)][::side], 0.025, facing((0, -0.17, 1.5), (0, -1, 0)), band, 0.005, 1)
        if index == 2:
            t.lathe([(0.4, 1.85, hat), (0.41, 1.865, hat), (0.17, 1.9, hat), (0.16, 1.92, band), (0.155, 1.96, band), (0.14, 1.97, hat), (0.08, 2.15, hat), (0, 2.34, hat)], 16)
            for k in range(7):
                a = math.tau * k / 7
                t.rivet((math.cos(a) * 0.3, math.sin(a) * 0.204, 0.68), (math.cos(a), math.sin(a) * 1.4, 0.2), 0.035, 'ClothPink', 6)
        t.done('Tela%d' % index)


def poco():
    s = Shape()
    for row in range(4):
        for i in range(14):
            a = math.tau * (i + 0.5 * (row % 2)) / 14
            rock(s, (math.cos(a) * 0.76, math.sin(a) * 0.76, -0.2 + row * 0.25), (0.36, 0.28, 0.26), pick(stones, row * 7 + i * 1.9), row * 13 + i, spin('Z', math.degrees(a) + 90), 0.04)
    s.lathe([(0.66, -0.35, 'RockDark'), (0.66, 0.68, 'RockDark'), (0.72, 0.68, 'RockDark'), (0.72, -0.35, 'RockDark'), (0.66, -0.35, 'RockDark')], 18, None, (False, False))
    s.lathe([(0.67, 0.0, 'WaterDeep'), (0.67, 0.12, 'WaterDeep')], 18)
    for i in range(12):
        a = math.tau * i / 12
        s.box((math.cos(a) * 0.77, math.sin(a) * 0.77, 0.72), (0.415, 0.36, 0.07), pick(('PaleRock', 'RockLight', 'StoneBlock'), i * 1.7), 0.014, spin('Z', math.degrees(a) + 90), None, 1)
    for x in (-0.86, 0.86):
        s.box((x, 0, 1.02), (0.12, 0.14, 2.6), 'WoodDark', 0.012, None, None, 1)
        for d in (-1, 1): s.beam((x, 0, 1.85), (x, d * 0.48, 2.2), 0.07, 0.07, 'WoodDark', 0.006, (1, 0, 0), None, 1)
    s.beam((-0.9, 0, 2.3), (0.9, 0, 2.3), 0.1, 0.12, 'WoodDark', 0.01, (0, 0, 1), None, 1)
    gable(s, 1.85, 1.1, 2.1, 0.5, 0.14, 4, shingles, 2)
    for x in (-0.84, 0.84): solid2(s, x)
    s.done('Corpo')
    c = Shape()
    c.tube([(-0.95, 0, 1.55), (0.95, 0, 1.55)], 0.055, 8, 'LogLight')
    for k in range(6): c.ring((-0.11 + k * 0.045, 0, 1.55), 0.07, 0.022, 'Rope', 10, 5, spin('Y', 90))
    c.tube([(0.94, 0, 1.55), (1.02, 0, 1.55), (1.03, 0, 1.28), (1.05, 0, 1.27), (1.2, 0, 1.27)], 0.02, 6, 'MetalDark')
    c.tube([(1.08, 0, 1.27), (1.22, 0, 1.27)], 0.032, 7, 'WoodLight')
    c.done('Manivela', 42, (0, 0, 1.55))
    r = Shape()
    r.tube([(0, -0.07, 1.52), (0, -0.07, 1.16)], 0.014, 6, 'Rope')
    r.done('Corda', 42, (0, -0.07, 1.52))
    b = Shape()
    b.lathe([(0.1, 0.84, 'PlankDark'), (0.135, 1.04, 'PlankLight'), (0.12, 1.04, 'PlankLight'), (0.095, 0.9, 'WaterShallow'), (0, 0.9, 'WaterShallow')], 12, Matrix.Translation((0, -0.07, 0)))
    for z, rr in ((0.89, 0.109), (0.99, 0.127)): hoop(b, (0, -0.07, z), rr, 'MetalDark', 0.022, 0.006, 12)
    b.tube([(-0.127, -0.07, 1.02), (-0.09, -0.07, 1.12), (0, -0.07, 1.165), (0.09, -0.07, 1.12), (0.127, -0.07, 1.02)], 0.009, 5, 'MetalDark')
    b.done('Balde', 42, (0, -0.07, 0.84))


def solid2(s, x): s.panel([(-0.5, 2.1), (0.5, 2.1), (0, 2.56)] if x > 0 else [(-0.5, 2.1), (0.5, 2.1), (0, 2.56)], 0.03, Matrix(((0, 0, 1, x - 0.015), (1, 0, 0, 0), (0, 1, 0, 0), (0, 0, 0, 1))), 'PlankDark', 0.0)


def colmeia():
    s = Shape()
    for x in (-0.24, 0.24):
        for y in (-0.2, 0.2): s.box((x, y, 0.02), (0.06, 0.06, 0.66), 'WoodDark', 0.006, None, None, 1)
    s.box((0, -0.03, 0.36), (0.62, 0.62, 0.04), 'PlankDark', 0.006, None, None, 1)
    for k, (z, h, c) in enumerate(((0.51, 0.26, 'PlasterCream'), (0.76, 0.22, 'PlasterOchre'), (0.96, 0.17, 'PlasterCream'))):
        s.box((0, 0, z), (0.52 - 0.004 * k, 0.48 - 0.004 * k, h), c, 0.008, None, None, 1)
        for y in (-0.25, 0.25): s.box((0, y, z + 0.04), (0.16, 0.03, 0.03), 'PlankDark', 0.005, None, None, 1)
        for x in (-0.262, 0.262):
            for dz in (-0.3, 0, 0.3): s.box((x * 0.985, -0.2, z + dz * h), (0.012, 0.05, h * 0.16), 'PlankLight', 0.0)
    s.box((0, -0.246, 0.41), (0.3, 0.02, 0.026), 'Black', 0.0)
    s.box((0, 0, 1.065), (0.6, 0.56, 0.05), 'RoofSlate', 0.01, None, None, 1)
    rock(s, (0.08, 0.05, 1.14), (0.22, 0.17, 0.11), 'RockMid', 5)
    for k, (x, y, z, a) in enumerate(((0.06, -0.3, 0.386, 20), (-0.09, -0.27, 0.386, 200), (0.13, -0.256, 0.47, 90), (-0.15, -0.256, 0.58, 40), (0.05, -0.255, 0.79, 140), (0.24, -0.33, 0.6, 10))):
        turn = spin('Z', a)
        s.blob((x, y, z + 0.012), (0.019, 0.011, 0.011), 'Gold', k, 0.0, 1, turn)
        s.blob(Vector((x, y, z + 0.012)) + turn @ Vector((0.008, 0, 0)), (0.006, 0.0125, 0.0125), 'Black', k, 0.0, 1, turn)
        for d in (-1, 1): s.blob(Vector((x, y, z + 0.024)) + turn @ Vector((-0.003, d * 0.012, 0)), (0.008, 0.013, 0.003), 'White', k, 0.0, 1, turn)
    turn = spin('X', -16)
    for dx in (-0.2, 0.2): s.box(Vector((0.02, -0.42, 0.13)) + turn @ Vector((dx, 0, 0)), (0.03, 0.03, 0.3), 'PlankLight', 0.003, turn, None, 1)
    for dz in (-0.14, 0.14): s.box(Vector((0.02, -0.42, 0.13)) + turn @ Vector((0, 0, dz)), (0.5 if dz > 0 else 0.43, 0.03, 0.03), 'PlankLight', 0.003, turn, None, 1)
    s.box(Vector((0.02, -0.42, 0.13)) + turn @ Vector((0, 0, 0)), (0.38, 0.016, 0.26), 'PlasterOchre', 0.0, turn)
    for r in range(5):
        for c in range(7):
            if noise(r * 7 + c) > 0.86: continue
            place = Matrix.Translation(Vector((0.02, -0.42, 0.13)) + turn @ Vector((-0.165 + c * 0.054 + (0.027 if r % 2 else 0), -0.008, -0.1 + r * 0.05))) @ turn.to_4x4() @ spin('X', 90).to_4x4()
            s.lathe([(0.024, 0, 'Gold'), (0.021, 0.007, 'Gold'), (0.0, 0.004, 'HayDark')], 6, place, (False, False))
    s.done('Corpo')


def placa_texto():
    s = Shape()
    for x in (-0.5, 0.5): log(s, x, 0.05, -0.4, 1.56, 0.05, 'BarkLight', 'LogEnd', 7, 0, x + 3)
    for k, z in enumerate((1.0, 1.2, 1.4)): s.box(((noise(k) - 0.5) * 0.04, -0.02, z), (1.42 - 0.03 * (k % 2), 0.045, 0.195), ('PlankLight', 'WoodLight', 'PlankLight')[k], 0.008, None, None, 1)
    for x in (-0.5, 0.5):
        for z in (1.0, 1.2, 1.4): nail(s, x, -0.045, z, (0, -1, 0), 0.013)
    s.done('Corpo')


def varal_luz():
    s, g, d = Shape(), Shape(), Shape()
    for x in (-2.0, 2.0):
        log(s, x, 0, -1.0, 2.62, 0.065, 'BarkLight', 'LogEnd', 8, 0, x + 4)
        s.ring((x, 0, 2.5), 0.066, 0.012, 'Rope', 10, 5)
        s.tube([(x, -0.05, 2.5), (x * 0.985, -0.09, 2.5)], 0.01, 5, 'MetalDark')
    sag = lambda x: 2.5 - 0.34 * (1 - (x / 1.97) ** 2)
    s.tube([(-1.97 + 3.94 * k / 20, -0.09, sag(-1.97 + 3.94 * k / 20)) for k in range(21)], 0.009, 4, 'Black')
    for k in range(9):
        x = -1.72 + 3.44 * k / 8
        z = sag(x)
        s.lathe([(0.02, z - 0.055, 'BrassDark'), (0.02, z - 0.02, 'BrassDark'), (0.012, z + 0.005, 'Black')], 8, Matrix.Translation((x, -0.09, 0)))
        for bulb, c in ((g, ('Flash', 'HotSpark')[k % 2]), (d, 'PlasterCream')): bulb.lathe([(0, z - 0.142, c), (0.036, z - 0.125, c), (0.042, z - 0.095, c), (0.016, z - 0.055, c)], 8, Matrix.Translation((x, -0.09, 0)))
    s.done('Corpo')
    g.done('Brilho')
    d.done('Apagado')
    empty('Luz', (0, -0.09, 2.1))


def pier():
    s = Shape()
    n = 12
    for k in range(n):
        y = -1.5 + 3.0 * (k + 0.5) / n
        s.box(((noise(k * 2.2) - 0.5) * 0.04, y, -0.035), (2.94, 3.0 / n - 0.012, 0.07), pick(greys + ('PlankLight',), k * 1.7), 0.008, None, None, 1)
        for x in (-1.2, 1.2): nail(s, x, y, 0.0, (0, 0, 1), 0.012)
    for x in (-1.2, 0, 1.2): s.box((x, 0, -0.15), (0.13, 2.99, 0.16), 'WoodDark', 0.008, None, None, 1)
    for y in (-1.25, 1.25): s.box((0, y, -0.3), (2.7, 0.14, 0.15), 'WoodDark', 0.008, None, None, 1)
    for x in (-1.36, 1.36):
        s.lathe([(0.075, -0.2, 'MetalDark'), (0.075, 0.03, 'MetalDark'), (0.05, 0.06, 'MetalDark'), (0.05, 0.2, 'MetalDark'), (0.085, 0.235, 'MetalDark'), (0.075, 0.28, 'MetalDark'), (0, 0.295, 'MetalDark')], 10, Matrix.Translation((x, 0.0, 0)))
        for z in (0.09, 0.118, 0.146): s.ring((x, 0, z), 0.058, 0.015, 'Rope', 10, 5)
    s.ring((-1.2, 0.85, 0.02), 0.17, 0.02, 'Rope', 14, 5)
    s.ring((-1.2, 0.85, 0.055), 0.14, 0.02, 'Rope', 14, 5)
    s.done('Corpo')
    for i, (x, y) in enumerate(((-1.3, -1.25), (1.3, -1.25), (-1.3, 1.25), (1.3, 1.25))):
        p = Shape()
        p.lathe([(0.105, -1, 'KelpDark'), (0.105, -0.5, 'BarkDark'), (0.1, 0, 'BarkDark')], 9)
        o = p.done('Estaca%d' % i)
        o.location = (x, y, -0.1)
    import bpy
    bpy.context.view_layer.update()


def pier_escada():
    s = Shape()
    steps = 11
    for k in range(steps):
        y = 1.5 - 3.0 * (k + 0.5) / steps
        z = -0.19 * (k + 0.55)
        s.box((0, y, z - 0.03), (2.2, 3.0 / steps + 0.03, 0.06), pick(greys, k * 1.9) if k < 6 else 'KelpDark', 0.008, None, None, 1)
    for x in (-1.06, 1.06):
        s.beam((x, 1.5, -0.14), (x, -1.45, -2.05), 0.09, 0.26, 'WoodDark', 0.01, (1, 0, 0) if False else (0, 0, 1), None, 1)
        for y, top in ((1.38, 0.95), (-0.2, 0.0)): s.lathe([(0.06, top - 2.2, 'KelpDark'), (0.06, top - 1.0, 'BarkDark'), (0.055, top, 'BarkLight'), (0.03, top + 0.03, 'LogEnd')], 8, Matrix.Translation((x * 1.1, y, 0)))
        s.beam((x * 1.1, 1.42, 0.9), (x * 1.1, -0.25, -0.1), 0.07, 0.06, 'PlankLight', 0.008, (0, 0, 1), None, 1)
    s.done('Corpo')


def lampiao_celeiro():
    s, q, g, v, d = Shape(), Shape(), Shape(), Shape(), Shape()
    s.box((0, -0.016, 0.06), (0.12, 0.032, 0.3), 'MetalDark', 0.008, None, None, 1)
    for z in (-0.05, 0.17): nail(s, 0, -0.034, z, (0, -1, 0), 0.014)
    s.tube(curve([(0, -0.03, 0.0), (0, -0.12, 0.13), (0, -0.25, 0.2), (0, -0.33, 0.17), (0, -0.33, 0.13)], 4), 0.013, 7, 'MetalDark')
    s.tube([(0, -0.03, 0.14), (0, -0.16, 0.155)], 0.009, 6, 'MetalDark')
    s.done('Corpo')
    c, hook = Matrix.Translation((0, -0.33, 0)), 0.13
    q.ring((0, -0.33, hook - 0.02), 0.022, 0.005, 'MetalLight', 10, 5, spin('X', 90))
    q.lathe([(0.02, -0.02, 'MetalDark'), (0.15, -0.055, 'PaintGreen'), (0.155, -0.045, 'PaintGreen'), (0.06, 0.03, 'PaintGreen'), (0.045, 0.07, 'MetalDark'), (0.02, 0.09, 'MetalDark'), (0, 0.095, 'MetalDark')], 16, c)
    q.lathe([(0.0, -0.285, 'MetalDark'), (0.07, -0.28, 'MetalDark'), (0.075, -0.235, 'MetalDark'), (0.055, -0.225, 'MetalDark'), (0, -0.22, 'MetalDark')], 14, c)
    for i in range(4):
        a = math.tau * (i + 0.5) / 4
        x, y = math.cos(a), math.sin(a)
        q.tube([(x * 0.066, -0.33 + y * 0.066, -0.24), (x * 0.078, -0.33 + y * 0.078, -0.14), (x * 0.06, -0.33 + y * 0.06, -0.04)], 0.0055, 5, 'MetalDark')
    for z in (-0.14,): q.ring((0, -0.33, z), 0.078, 0.005, 'MetalDark', 14, 5)
    q.done('Pendente', 42, (0, -0.33, hook))
    for shape, tone in ((g, 'HotSpark'), (d, 'PlasterCream')): shape.lathe([(0.02, -0.215, tone), (0.032, -0.18, tone), (0.028, -0.12, tone), (0.01, -0.07, tone), (0, -0.065, tone)], 9, c)
    g.done('Brilho', 42, (0, -0.33, hook))
    d.done('Apagado', 42, (0, -0.33, hook))
    empty('Luz', (0, -0.36, -0.16))


def mel():
    s = Shape()
    s.lathe([(0.04, 0, 'AmberX' if False else 'Gold'), (0.052, 0.008, 'Gold'), (0.055, 0.05, 'Gold'), (0.05, 0.082, 'HotSpark' if False else 'Gold'), (0.04, 0.092, 'PlasterCream'), (0.042, 0.1, 'PlasterCream')], 16)
    s.lathe([(0.03, 0.098, 'ClothRed'), (0.062, 0.088, 'ClothRed'), (0.05, 0.1, 'ClothRed'), (0.046, 0.116, 'ClothRed'), (0, 0.12, 'ClothRed')], 14)
    s.ring((0, 0, 0.097), 0.049, 0.004, 'Rope', 14, 4)
    s.box((0, -0.054, 0.045), (0.055, 0.006, 0.042), 'PlasterCream', 0.002, None, None, 1)
    s.blob((0, -0.058, 0.046), (0.011, 0.004, 0.008), 'Black', 1, 0, 1)
    s.tube([(0.02, 0.0, 0.1), (0.055, 0.01, 0.19)], 0.005, 6, 'WoodLight')
    s.done('Corpo')


models = (celeiro_parede, celeiro_portao, celeiro_oitao, celeiro_telhado, estufa_parede, estufa_porta, estufa_oitao, estufa_telhado, moinho_vento, moinho_mao, forno_barro, espantalho, poco, colmeia, placa_texto, varal_luz, pier, pier_escada, lampiao_celeiro, mel)
