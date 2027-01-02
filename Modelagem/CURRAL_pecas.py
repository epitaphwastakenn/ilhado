import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Matrix, Vector
from ilhado_blender import export, preview, reset
from CURRAL_kit import *


def cerca_madeira():
    v = Shape()
    for i, z in enumerate((0.26, 0.56, 0.86, 1.13)):
        pts = [(-1.25 + 2.5 * k / 8, (-0.015 if i % 2 else 0.015) + (noise(i * 9 + k) - 0.5) * 0.012, z + (noise(i * 5.1 + k * 1.3) - 0.5) * 0.016) for k in range(9)]
        v.tube(pts, [0.047 + 0.008 * noise(i + k * 2.2) for k in range(9)], 6, pick(planks, i * 3.3 + 1), False, 1.25)
    v.box((0.04, -0.075, 0.46), (0.085, 0.036, 1.5), 'PlankDark', 0.007, spin('Y', 2), (0.7, 0.7), 1)
    for z in (0.26, 0.56, 0.86, 1.13): nail(v, 0.04, -0.094, z)
    v.done('Vao')
    p = Shape()
    log(p, 0, 0, -0.45, 1.27, 0.078, 'BarkLight', 'LogEnd', 8, 0, 1.4)
    p.done('Poste')
    c = Shape()
    log(c, 0, 0, -0.45, 1.36, 0.105, 'BarkDark', 'LogEnd', 9, 0, 2.2)
    c.ring((0, 0, 1.0), 0.102, 0.012, 'Rope', 10, 4)
    c.ring((0, 0, 1.024), 0.101, 0.012, 'Rope', 10, 4)
    c.done('Canto')


def cerca_arame():
    v = Shape()
    for i, z in enumerate((0.2, 0.44, 0.69, 0.94, 1.17)):
        pts = [(-1.25 + 2.5 * k / 8, 0.052 if 0 < k < 8 else 0.03, z - 0.018 * math.sin(math.pi * k / 4) ** 2) for k in range(9)]
        v.tube(pts, 0.0065, 3, 'MetalLight' if i % 2 else 'MetalDark')
        for k in range(8):
            x = -1.1 + 2.2 * (k + 0.5 * noise(i * 3 + k)) / 7.5
            for d in (1, -1): v.tube([(x - 0.014, 0.05 - 0.02, z - 0.012 - 0.024 * d), (x + 0.014, 0.05 + 0.02, z - 0.012 + 0.024 * d)], 0.0045, 3, 'MetalLight')
    log(v, 0.0, 0.0, -0.4, 1.24, 0.04, 'DeadWood', 'LogEnd', 6, 0, 3.0)
    for z in (0.2, 0.44, 0.69, 0.94, 1.17): v.rivet((0, 0.036, z), (0, 1, 0), 0.016, 'MetalDark', 5)
    v.done('Vao')
    p = Shape()
    log(p, 0, 0, -0.45, 1.3, 0.066, 'BarkGray', 'LogEnd', 7, 0, 5.0)
    p.done('Poste')
    c = Shape()
    log(c, 0, 0, -0.45, 1.38, 0.1, 'BarkGray', 'LogEnd', 8, 0, 6.0)
    for z in (0.2, 0.44, 0.69, 0.94, 1.17): c.ring((0, 0, z), 0.101, 0.006, 'MetalDark', 10, 3)
    c.done('Canto')


def cerca_pedra():
    v = Shape()
    v.box((0, 0, 0.3), (2.48, 0.24, 1.3), 'RockDark', 0.0)
    for side in (0, 1):
        pass
    for row in range(7):
        z0 = -0.36 + row * 0.215
        x = -1.27
        k = 0
        thick = 0.47 - row * 0.016
        while x < 1.26:
            w = 0.24 + 0.24 * noise(row * 7.7 + k * 2.9)
            if 1.27 - (x + w) < 0.16: w = 1.27 - x
            color = pick(stones if row < 6 else ('MossRock', 'RockLight', 'PaleRock'), row * 3.1 + k * 1.7)
            if noise(row * 5.5 + k * 9.1) > 0.9: color = 'MossRock'
            rock(v, (x + w / 2, (noise(row + k * 4.4) - 0.5) * 0.03, z0 + 0.108), (w * 1.02, thick, 0.226), color, row * 11 + k, None, 0.045)
            x += w
            k += 1
    v.done('Vao')
    c = Shape()
    for row in range(5):
        s = 0.56 - row * 0.012
        for i in range(2):
            for j in range(2): rock(c, ((i - 0.5) * s * 0.5, (j - 0.5) * s * 0.5, -0.22 + row * 0.3), (s * 0.54, s * 0.54, 0.31), pick(stones, row * 4 + i * 2 + j + 0.5), row * 9 + i * 3 + j)
    rock(c, (0, 0, 1.18), (0.66, 0.66, 0.13), 'PaleRock', 77)
    c.done('Canto')


def gatepost(name, x, high, size):
    p = Shape()
    p.box((0, 0, (high - 0.5) / 2), (size, size, high + 0.5), 'WoodDark', 0.016, None, None, 1)
    p.box((0, 0, high + 0.02), (size + 0.07, size + 0.07, 0.045), 'PlankDark', 0.01, None, None, 1)
    p.lathe([(size * 0.55, high + 0.04, 'PlankDark'), (size * 0.3, high + 0.1, 'PlankDark'), (0, high + 0.13, 'PlankDark')], 4, None, (True, True), 0.5)
    for z in (0.35, 0.95): p.box((0, 0, z), (size + 0.014, size + 0.014, 0.05), 'MetalDark', 0.004, None, None, 1)
    return p.done(name)


def gateleaf(name, hinge, side, width, pickets):
    s = Shape()
    at = lambda u: hinge + side * u
    rows = (0.2, 0.44, 0.68, 0.92, 1.16) if not pickets else (0.3, 0.85)
    for i, z in enumerate(rows): s.beam((at(0.03), 0, z), (at(width - 0.03), 0, z), 0.1, 0.034, pick(planks, i * 2.3 + side), 0.006, (0, 1, 0), None, 1)
    if pickets:
        n = 7
        for k in range(n):
            u = 0.07 + (width - 0.14) * k / (n - 1)
            top = 1.06 + 0.13 * math.sin(math.pi * k / (n - 1))
            s.panel([(at(u) - 0.045, 0.12), (at(u) + 0.045, 0.12), (at(u) + 0.045, top), (at(u), top + 0.07), (at(u) - 0.045, top)], 0.026, facing((0, -0.018, 0), (0, -1, 0)), pick(('PlasterWhite', 'PlasterCream', 'PlasterWhite'), k * 1.3), 0.005, 1)
            for z in rows: nail(s, at(u), -0.046, z)
    else:
        for u in (0.055, width - 0.055, width * 0.5): s.beam((at(u), -0.032, 0.12), (at(u), -0.032, 1.24), 0.1, 0.034, 'PlankDark', 0.006, (0, 1, 0), None, 1)
        s.beam((at(0.08), 0.034, 0.2), (at(width - 0.08), 0.034, 1.16), 0.1, 0.03, 'WoodLight', 0.006, (0, 1, 0), None, 1)
        for u in (0.055, width * 0.5, width - 0.055):
            for z in rows: nail(s, at(u), -0.05, z)
    for z in rows[::len(rows) - 1]:
        s.beam((at(-0.06), -0.056, z), (at(0.34), -0.056, z), 0.055, 0.014, 'MetalDark', 0.003, (0, 1, 0), None, 1)
        s.tube([(at(-0.02), -0.03, z - 0.06), (at(-0.02), -0.03, z + 0.06)], 0.02, 6, 'MetalDark')
    s.box((at(width - 0.1), -0.066, 0.8), (0.14, 0.03, 0.035), 'MetalDark', 0.004, None, None, 1)
    s.done(name, 42, (hinge, 0, 0))


def porteira():
    gatepost('Poste', 0, 1.55, 0.2)
    gateleaf('FolhaE', 1.69, -1, 1.66, False)
    gateleaf('FolhaD', -1.69, 1, 1.66, False)


def portinhola():
    gatepost('Poste', 0, 1.3, 0.13)
    gateleaf('FolhaE', 0.675, -1, 1.33, True)


def cocho():
    s = Shape()
    for y in (-0.27, 0.27):
        for k, z in enumerate((0.34, 0.5)): s.beam((-1.0, y, z), (1.0, y, z + 0.006 * k), 0.16, 0.036, pick(planks, k * 2 + y * 7), 0.006, (0, 1, 0), None, 1)
    for x in (-0.96, 0.96): s.box((x, 0, 0.42), (0.036, 0.52, 0.32), 'PlankDark', 0.006, None, None, 1)
    for k in range(3): s.box((0, -0.17 + k * 0.17, 0.27), (1.96, 0.166, 0.035), pick(planks, k + 5), 0.005, None, None, 1)
    for x in (-0.72, 0.72):
        for d in (-1, 1): s.beam((x + d * 0.03, d * 0.36, -0.3), (x + d * 0.03, -d * 0.3, 0.78 if False else 0.24), 0.08, 0.06, 'WoodDark', 0.008, (1, 0, 0), None, 1)
        for y in (-0.31, 0.31): s.box((x, y, 0.42), (0.075, 0.045, 0.4), 'WoodDark', 0.006, None, None, 1)
        for y in (-1, 1):
            for z in (0.34, 0.5): nail(s, x, y * 0.333, z, (0, y, 0))
    straw(s, (0.2, -0.5, 0.01), (0.6, 0.18), 16, 2.0)
    s.done('Corpo')
    f = Shape()
    f.cushion((0, 0, -0.05), (1.86, 0.48, 0.14), 'Hay', 0.05, 0.03, None, 6)
    straw(f, (0, 0, 0.03), (0.85, 0.2), 46, 8.0, 0.2, 0.7)
    for i in range(7): f.blob((-0.7 + i * 0.24, (noise(i) - 0.5) * 0.24, 0.035), (0.045, 0.04, 0.035), ('ClothOrange', 'HayDark', 'Gold')[i % 3], i, 0.1, 1)
    f.done('Nivel')


def bebedouro():
    s = Shape()
    n = 22
    for i in range(n):
        a = math.tau * i / n
        t = Vector((math.cos(a) * 0.86, math.sin(a) * 0.5, 0))
        d = Vector((-math.sin(a) * 0.86, math.cos(a) * 0.5, 0))
        s.box((t.x, t.y, 0.17 + 0.006 * (i % 3)), (d.length * math.tau / n * 1.02, 0.05, 0.84), pick(planks, i * 1.7), 0.006, spin('Z', math.degrees(math.atan2(d.y, d.x))), None, 1)
    s.lathe([(0.86, 0.12, 'WoodDark'), (0.86, 0.17, 'WoodDark')], 22, None, (True, True), 0, 0.58)
    for z in (0.18, 0.46):
        ring = [(math.cos(math.tau * i / 24) * 0.892, math.sin(math.tau * i / 24) * 0.532, z) for i in range(24)]
        s.tube(ring, 0.02, 4, 'MetalDark', True, 1.4, True, (0, 0, 1))
    s.tube([(0.72, 0.52, -0.3), (0.72, 0.52, 0.86), (0.72, 0.42, 0.93), (0.72, 0.28, 0.93), (0.72, 0.24, 0.84)], 0.03, 8, 'Rust')
    s.ring((0.72, 0.5, 0.8), 0.055, 0.009, 'HullRed', 10, 4, spin('X', 90))
    s.done('Corpo')
    w = Shape()
    w.lathe([(0.83, -0.02, 'WaterShallow'), (0.83, 0.0, 'WaterShallow')], 22, None, (True, True), 0, 0.575)
    w.done('Nivel')


def eggs(s, points):
    for i, (x, y, z) in enumerate(points): s.lathe([(0, -0.03, 'PlasterCream'), (0.019, -0.022, 'PlasterCream'), (0.026, -0.004, 'PlasterCream'), (0.021, 0.018, 'PlasterCream'), (0, 0.036, 'PlasterCream')], 8, Matrix.Translation((x, y, z)) @ spin('X', 62 + i * 20).to_4x4() @ spin('Z', i * 70).to_4x4(), (False, False))


def ninho():
    s = Shape()
    for y in (-0.26, 0.26):
        for z in (0.06, 0.19): s.box((0, y, z), (0.68, 0.026, 0.115), pick(planks, z * 9 + y), 0.004, None, None, 1)
    for x in (-0.33, 0.33):
        for z in (0.06, 0.19, 0.32): s.box((x, 0, z), (0.026, 0.52, 0.115), pick(planks, z * 7 + x), 0.004, None, None, 1)
        for y in (-0.24, 0.24): s.box((x * 0.93, y * 0.93, 0.17), (0.04, 0.04, 0.46), 'WoodDark', 0.004, None, None, 1)
    s.box((0, 0, 0.0), (0.64, 0.5, 0.06), 'WoodDark', 0.004, None, None, 1)
    s.lathe([(0.24, 0.03, 'HayDark'), (0.3, 0.16, 'Hay'), (0.27, 0.235, 'Hay'), (0.2, 0.21, 'Hay'), (0.12, 0.16, 'HayDark'), (0, 0.145, 'HayDark')], 14, None, (True, False), 0, 0.82)
    for i in range(44):
        a = math.tau * i / 44
        straw(s, (math.cos(a) * 0.25, math.sin(a) * 0.2, 0.2), (0.03, 0.03, 0.05), 1, i * 3.3, 0.17, 0.5)
    s.done('Corpo')
    e = Shape()
    eggs(e, [(-0.05, 0.02, 0.185), (0.045, 0.045, 0.185), (0.01, -0.06, 0.185), (0.08, -0.03, 0.19)])
    e.done('Conteudo')


def gable(s, w, d, z0, rise, over, rows, colors, seed):
    for side in (-1, 1): boardroof(s, -w / 2 - over, w / 2 + over, side * (d / 2 + over), z0 - rise * over / (d / 2), 0.0, z0 + rise, rows, colors, seed + side)
    s.beam((-w / 2 - over - 0.01, 0, z0 + rise + 0.045), (w / 2 + over + 0.01, 0, z0 + rise + 0.045), 0.15, 0.05, 'PlankDark', 0.008, (0, 1, 0), None, 1)


def galinheiro():
    s = Shape()
    w, d, lo, hi, rise = 1.7, 1.3, 0.62, 1.42, 0.5
    for x in (-1, 1):
        for y in (-1, 1): s.box((x * (w / 2 - 0.05), y * (d / 2 - 0.05), 0.5), (0.1, 0.1, 1.84), 'WoodDark', 0.008, None, None, 1)
    s.box((0, 0, lo), (w - 0.02, d - 0.02, 0.05), 'PlankDark', 0.005, None, None, 1)
    door = (-0.55, -0.15)
    wallboards(s, -w / 2, door[0], lo, hi, -d / 2, 0.03, reds, 1, 0.15)
    wallboards(s, door[1], w / 2, lo, hi, -d / 2, 0.03, reds, 2, 0.17)
    s.box(((door[0] + door[1]) / 2, -d / 2, (1.14 + hi) / 2), (door[1] - door[0], 0.03, hi - 1.14), 'TimberRed', 0.004, None, None, 1)
    wallboards(s, -w / 2, w / 2, lo, hi, d / 2, 0.03, reds, 3, 0.19)
    for x in (-1, 1):
        for k in range(6):
            y0 = -d / 2 + d * k / 6
            y1 = y0 + d / 6 - 0.005
            top = lambda y: hi + rise * (1 - abs(y) / (d / 2)) - 0.02
            s.panel([(y0, lo), (y1, lo), (y1, top(y1)), (y0, top(y0))] if x > 0 else [(-y1, lo), (-y0, lo), (-y0, top(y0)), (-y1, top(y1))], 0.03, facing((x * (w / 2 - 0.015), 0, 0), (x, 0, 0)) if False else Matrix.Translation((x * w / 2 - (0.03 if x > 0 else 0), 0, 0)) @ Matrix(((0, 0, 1, 0), (1, 0, 0, 0), (0, 1, 0, 0), (0, 0, 0, 1))) @ (Matrix.Identity(4) if x > 0 else Matrix.Scale(-1, 4, (1, 0, 0))), pick(reds, k * 1.7 + x), 0.004, 1)
    gable(s, w, d, hi, rise, 0.14, 4, shingles, 4)
    trim = 'PlasterWhite'
    for x in door: s.box((x, -d / 2 - 0.02, 0.89), (0.05, 0.03, 0.54), trim, 0.004, None, None, 1)
    s.box((-0.35, -d / 2 - 0.02, 1.165), (0.46, 0.03, 0.05), trim, 0.004, None, None, 1)
    s.box((0.4, -d / 2 - 0.017, 1.07), (0.48, 0.02, 0.34), 'Black', 0.0)
    for k in range(5): s.box((0.2 + k * 0.1, -d / 2 - 0.03, 1.07), (0.02, 0.02, 0.34), 'MetalDark', 0.0)
    for z in (0.88, 1.26): s.box((0.4, -d / 2 - 0.032, z), (0.58, 0.035, 0.05), trim, 0.004, None, None, 1)
    for x in (0.135, 0.665): s.box((x, -d / 2 - 0.032, 1.07), (0.05, 0.035, 0.36), trim, 0.004, None, None, 1)
    a, b = Vector((-0.35, -d / 2 - 0.78, -0.03)), Vector((-0.35, -d / 2 - 0.0, lo + 0.015))
    s.beam(a, b, 0.34, 0.032, 'PlankLight', 0.005, (0, 1, 0), None, 1)
    for k in range(6):
        p = a.lerp(b, (k + 0.6) / 6.4)
        s.box((p.x, p.y - 0.01, p.z + 0.024), (0.32, 0.03, 0.026), 'WoodDark', 0.003, spin('X', 39), None, 1)
    nx = w / 2 + 0.19
    s.box((nx - 0.02, 0.1, lo + 0.17), (0.36, 0.9, 0.34), 'TimberRed', 0.008, None, None, 1)
    s.box((nx + 0.0, 0.1, lo + 0.37), (0.44, 0.98, 0.035), 'RoofShingle', 0.006, spin('Y', 14), None, 1)
    s.box((nx + 0.2, 0.1, lo + 0.3), (0.03, 0.14, 0.03), 'MetalDark', 0.004, None, None, 1)
    s.box((0, 0, lo + 0.05), (w - 0.1, d - 0.1, 0.06), 'HayDark', 0.01, None, None, 1)
    straw(s, (-0.3, -0.4, lo + 0.09), (0.45, 0.35), 26, 11)
    straw(s, (-0.35, -1.25, 0.01), (0.5, 0.25), 18, 15)
    s.lathe([(0.0, 2.02, 'BrassDark'), (0.012, 2.02, 'BrassDark'), (0.012, 2.26, 'BrassDark'), (0, 2.27, 'BrassDark')], 6)
    s.panel([(-0.15, 2.3), (-0.05, 2.25), (0.06, 2.25), (0.1, 2.33), (0.15, 2.35), (0.11, 2.37), (0.1, 2.43), (0.06, 2.42), (0.03, 2.33), (-0.07, 2.34), (-0.13, 2.43), (-0.18, 2.4)], 0.012, facing((0, 0.006, 0), (0, -1, 0)), 'BrassDark', 0.002, 1)
    s.done('Corpo')


def casinha_ovelha():
    s = Shape()
    w, d = 2.5, 1.9
    for x in (-1, 1):
        log(s, x * (w / 2 - 0.06), -d / 2 + 0.06, -0.35, 1.72, 0.075, 'BarkLight', 'LogEnd', 7, 0, x + 2)
        log(s, x * (w / 2 - 0.06), d / 2 - 0.06, -0.35, 1.28, 0.075, 'BarkLight', 'LogEnd', 7, 0, x + 5)
        for k in range(6):
            z = 0.09 + k * 0.2
            s.box((x * (w / 2 - 0.12 + 0.08), 0, z), (0.036, d - 0.06, 0.19), pick(greys, k * 2.1 + x), 0.006, None, None, 1)
    for k in range(6): s.box((0, d / 2 - 0.02, 0.09 + k * 0.2), (w - 0.04, 0.036, 0.19), pick(greys, k * 1.7 + 9), 0.006, None, None, 1)
    s.beam((-w / 2 - 0.1, -d / 2 + 0.06, 1.72), (w / 2 + 0.1, -d / 2 + 0.06, 1.72), 0.11, 0.1, 'WoodDark', 0.01, (0, 0, 1), None, 1)
    s.beam((-w / 2 - 0.1, d / 2 - 0.06, 1.29), (w / 2 + 0.1, d / 2 - 0.06, 1.29), 0.11, 0.1, 'WoodDark', 0.01, (0, 0, 1), None, 1)
    boardroof(s, -w / 2 - 0.2, w / 2 + 0.2, d / 2 + 0.22, 1.27, -d / 2 - 0.3, 1.86, 7, shingles, 3, 0.04)
    s.cushion((0, 0.1, 0.03), (w - 0.25, d - 0.25, 0.14), 'HayDark', 0.06, 0.02, None, 5)
    straw(s, (0, -0.1, 0.11), (1.05, 0.8), 80, 21, 0.22)
    s.tube([(-w / 2 + 0.14, -d / 2 + 0.1, 0.07), (0, -d / 2 + 0.09, 0.075), (w / 2 - 0.14, -d / 2 + 0.1, 0.07)], [0.075, 0.07, 0.078], 8, 'BarkLight')
    for x in (-1, 1): s.beam((x * (w / 2 - 0.06), -d / 2 + 0.06, 1.3), (x * (w / 2 - 0.5), -d / 2 + 0.06, 1.68), 0.07, 0.06, 'WoodDark', 0.006, (0, 1, 0), None, 1)
    s.done('Corpo')


def baia_cavalo():
    s = Shape()
    w, d = 2.9, 2.9
    h = w / 2 - 0.08
    for x in (-1, 1):
        for y, top in ((-h, 2.75), (0, 2.5), (h, 2.3)): s.box((x * h, y, (top - 0.4) / 2), (0.14, 0.14, top + 0.4), 'WoodDark', 0.012, None, None, 1)
        for k in range(6): s.box((x * (h + 0.0), 0, 0.14 + k * 0.215), (0.045, d - 0.16, 0.205), pick(planks, k * 2.2 + x * 3), 0.006, None, None, 1)
        s.box((x * h, 0, 1.43), (0.12, d - 0.04, 0.06), 'PlankDark', 0.01, None, None, 1)
        s.beam((x * h, -h - 0.25, 2.8), (x * h, h + 0.25, 2.26), 0.12, 0.14, 'WoodDark', 0.01, (0, 0, 1), None, 1)
    for k in range(10): s.box((0, h, 0.14 + k * 0.215), (w - 0.16, 0.045, 0.205), pick(planks, k * 1.9 + 6), 0.006, None, None, 1)
    boardroof(s, -w / 2 - 0.18, w / 2 + 0.18, h + 0.3, 2.3, -h - 0.34, 2.9, 9, shingles, 7, 0.045)
    s.beam((-h, -h, 2.68), (h, -h, 2.68), 0.16, 0.1, 'WoodDark', 0.01, (0, 0, 1), None, 1)
    for x in (-0.55, 0.55): s.beam((x, h - 0.07, 1.0), (x, h - 0.5, 1.62), 0.05, 0.05, 'WoodDark', 0.006, (1, 0, 0), None, 1)
    for k in range(7): s.tube([(-0.5 + k / 6, h - 0.08, 1.02), (-0.5 + k / 6, h - 0.48, 1.58)], 0.014, 5, 'MetalDark')
    for z, y in ((1.0, h - 0.07), (1.62, h - 0.5)): s.beam((-0.6, y, z), (0.6, y, z), 0.05, 0.05, 'WoodDark', 0.006, (0, 1, 0), None, 1)
    s.cushion((0, h - 0.24, 1.42), (1.0, 0.3, 0.3), 'Hay', 0.1, 0.03, spin('X', 30), 4)
    straw(s, (0, h - 0.3, 1.55), (0.45, 0.12), 24, 4, 0.24, 1.0)
    straw(s, (0, 0, 0.02), (1.25, 1.25), 70, 9, 0.24, 0.3)
    s.tube([(h - 0.05, -h - 0.08, 1.7), (h - 0.05, -h - 0.14, 1.66)], 0.015, 5, 'MetalDark')
    s.ring((h - 0.05, -h - 0.15, 1.45), 0.14, 0.013, 'Rope', 14, 5, spin('X', 90))
    s.ring((h - 0.03, -h - 0.16, 1.43), 0.15, 0.013, 'Rope', 14, 5, spin('X', 84))
    points = [(math.cos(math.radians(a)) * 0.085, math.sin(math.radians(a)) * 0.1) for a in range(-50, 231, 28)]
    s.tube([(x, -h - 0.06 - 0.0, 2.68 + z * 1.0) for x, z in points], 0.016, 5, 'MetalLight')
    s.done('Corpo')


def viveiro():
    s = Shape()
    r, n = 1.35, 8
    pts = [Vector((math.cos(math.tau * (i + 0.5) / n) * r, math.sin(math.tau * (i + 0.5) / n) * r, 0)) for i in range(n)]
    gate = 5
    for i, p in enumerate(pts):
        q = pts[(i + 1) % n]
        s.box((p.x, p.y, 1.0), (0.09, 0.09, 2.7), 'PaintGreen', 0.01, spin('Z', 360 * (i + 0.5) / n), None, 1)
        for z in (2.32,) if i == gate else (0.06, 0.3, 1.2, 2.32): s.beam((p.x, p.y, z), (q.x, q.y, z), 0.06 if z > 0.1 else 0.18, 0.05, 'PaintGreen', 0.005, (0, 0, 1) if False else (q - p).cross(Vector((0, 0, 1))), None, 1)
        if i == gate: continue
        for k in range(1, 8): s.tube([p.lerp(q, k / 8) + Vector((0, 0, 0.3)), p.lerp(q, k / 8) + Vector((0, 0, 2.3))], 0.0055, 3, 'MetalLight')
        for k in range(1, 7): s.tube([p + Vector((0, 0, 0.3 + k * 0.29)), q + Vector((0, 0, 0.3 + k * 0.29))], 0.0045, 3, 'MetalLight')
    for i in range(n):
        p, q = pts[i] * 1.14, pts[(i + 1) % n] * 1.14
        top = Vector((0, 0, 3.05))
        for k in range(4):
            a0, a1 = p.lerp(top * 0, k / 4), q.lerp(top * 0, k / 4)
            lo = Vector((0, 0, 2.36 + 0.66 * k / 4))
            hi = Vector((0, 0, 2.36 + 0.66 * (k + 1) / 4 + 0.03))
            b0, b1 = p * (1 - (k + 1) / 4), q * (1 - (k + 1) / 4)
            o = [a0 * 1.0 + lo, a1 * 1.0 + lo, b1 + hi, b0 + hi]
            solid(s, o, 0.035, pick(('RoofGreen', 'RoofGreen', 'PaintGreen', 'JungleLeafDark'), i * 2.1 + k))
    s.lathe([(0.09, 2.98, 'PaintGreen'), (0.1, 3.06, 'Brass'), (0.03, 3.12, 'Brass'), (0.05, 3.18, 'Brass'), (0, 3.27, 'Brass')], 10)
    s.tube([(-0.95, 0.5, 1.35), (0, 0.42, 1.42), (0.95, 0.5, 1.36)], [0.035, 0.03, 0.035], 6, 'BarkLight')
    s.tube([(-0.9, -0.2, 1.85), (0.1, 0.15, 1.9), (1.0, 0.1, 1.86)], [0.03, 0.028, 0.03], 6, 'BarkDark')
    log(s, 0.35, 0.3, -0.1, 1.9, 0.06, 'BarkDark', 'LogEnd', 7, 0, 3)
    for k in range(3): s.tube([(0.35, 0.3, 0.7 + k * 0.3), (0.35 + 0.35 * math.cos(k * 2.2), 0.3 + 0.3 * math.sin(k * 2.2), 0.95 + k * 0.3)], [0.03, 0.018], 5, 'BarkDark')
    s.lathe([(0.0, 1.0, 'Clay'), (0.13, 1.0, 'Clay'), (0.17, 1.07, 'Clay'), (0.15, 1.07, 'Clay'), (0.12, 1.03, 'HayDark'), (0, 1.045, 'Hay')], 12, Matrix.Translation((-0.4, 0.55, 0.38)), (False, False))
    straw(s, (0, 0, 0.02), (1.0, 1.0), 34, 31, 0.2, 0.3)
    s.done('Corpo')
    p, q = pts[gate], pts[(gate + 1) % n]
    f = Shape()
    a, b = (p, q) if p.x > q.x else (q, p)
    a2, b2 = a.lerp(b, 0.06), a.lerp(b, 0.95)
    for u, v2 in ((a2, a2), (b2, b2)): f.box((u.x, u.y, 1.16), (0.055, 0.045, 2.16), 'PlasterMint', 0.005, None, None, 1)
    for z in (0.12, 0.9, 2.2): f.beam((a2.x, a2.y, z), (b2.x, b2.y, z), 0.055, 0.045, 'PlasterMint', 0.005, (0, 0, 1), None, 1)
    for k in range(1, 7): f.tube([a2.lerp(b2, k / 7) + Vector((0, 0, 0.12)), a2.lerp(b2, k / 7) + Vector((0, 0, 2.2))], 0.0055, 3, 'MetalLight')
    for k in range(1, 9): f.tube([a2 + Vector((0, 0, 0.12 + k * 0.23)), b2 + Vector((0, 0, 0.12 + k * 0.23))], 0.0045, 3, 'MetalLight')
    f.box((b2.x + 0.05, b2.y - 0.035, 1.05), (0.1, 0.03, 0.035), 'Brass', 0.004, None, None, 1)
    f.done('FolhaE', 42, (a2.x, a2.y, 0))
    print('VIVEIRO', [round(c, 3) for c in (a2.x, a2.y, b2.x, b2.y)])


def solid(s, corners, thick, color):
    import bmesh
    piece = bmesh.new()
    c = [Vector(p) for p in corners]
    if (c[3] - c[2]).length < 1e-4: c = c[:3]
    normal = (c[1] - c[0]).cross(c[2] - c[0]).normalized()
    if normal.z < 0: normal = -normal
    top = [piece.verts.new(p + normal * thick) for p in c]
    low = [piece.verts.new(p) for p in c]
    piece.faces.new(top)
    piece.faces.new(list(reversed(low)))
    for i in range(len(c)):
        j = (i + 1) % len(c)
        piece.faces.new((low[i], low[j], top[j], top[i]))
    bmesh.ops.recalc_face_normals(piece, faces=list(piece.faces))
    s.take(piece, Matrix.Identity(4), color)


def fardo_feno():
    s = Shape()
    s.cushion((0, 0, 0.29), (1.15, 0.6, 0.58), 'Hay', 0.05, 0.02, None, 7)
    for x in (-0.3, 0.3):
        ring = [(x, y, z) for y, z in ((-0.31, 0.03), (-0.325, 0.29), (-0.31, 0.56), (0, 0.605), (0.31, 0.56), (0.325, 0.29), (0.31, 0.03), (0, -0.015))]
        s.tube(ring, 0.011, 5, 'Rope', True)
    for i in range(110):
        side = i % 4
        u, v = noise(i * 1.3) - 0.5, noise(i * 2.9)
        c = ((u * 1.08, -0.315, 0.05 + v * 0.48), (u * 1.08, 0.315, 0.05 + v * 0.48), (u * 1.08, (v - 0.5) * 0.52, 0.6), ((0.585 if u > 0 else -0.585), (v - 0.5) * 0.5, 0.05 + noise(i * 7) * 0.48))[side]
        straw(s, c, (0.01, 0.01, 0.01), 1, i * 1.9, 0.15, 0.8)
    straw(s, (0, 0, 0.01), (0.8, 0.5), 26, 17, 0.2, 0.2)
    s.done('Corpo')


def silo():
    s = Shape()
    r, z0, z1 = 0.88, 0.95, 3.1
    for i in range(4):
        a = math.tau * (i + 0.5) / 4
        x, y = math.cos(a) * 0.84, math.sin(a) * 0.84
        s.beam((x * 1.08, y * 1.08, -0.35), (x, y, 1.35), 0.09, 0.09, 'MetalDark', 0.008, (0, 0, 1), None, 1)
        b = math.tau * (i + 1.5) / 4
        s.beam((x * 1.04, y * 1.04, 0.25), (math.cos(b) * 0.84, math.sin(b) * 0.84, 0.92), 0.05, 0.03, 'MetalDark', 0.004, (0, 0, 1), None, 1)
    prof = [(0.13, 0.42, 'MetalDark'), (0.16, 0.5, 'MetalDark'), (r, z0, 'MetalPlate')]
    rows = 9
    for k in range(rows):
        z = z0 + (z1 - z0) * k / rows
        h = (z1 - z0) / rows
        tone = 'MetalPlate' if k % 3 else 'MetalLight'
        prof += [(r + 0.018, z + h * 0.3, tone), (r + 0.018, z + h * 0.62, tone), (r, z + h, 'Rust' if k == 2 else tone)]
    prof += [(r + 0.07, z1 + 0.02, 'RoofRed'), (r + 0.07, z1 + 0.05, 'RoofRed'), (0.2, z1 + 0.52, 'RoofRed'), (0.2, z1 + 0.6, 'MetalDark'), (0.25, z1 + 0.62, 'MetalDark'), (0, z1 + 0.72, 'MetalDark')]
    s.lathe(prof, 20, None, (True, False))
    for i in range(10):
        a = math.tau * i / 10
        c, t = math.cos(a), math.sin(a)
        s.beam((c * (r + 0.075), t * (r + 0.075), z1 + 0.065), (c * 0.2, t * 0.2, z1 + 0.54), 0.03, 0.024, 'TimberRedDark', 0.0, (0, 0, 1))
    lx = (-0.19, 0.19)
    for x in lx: s.beam((x, r + 0.13, -0.2), (x, r + 0.13, z1 + 0.1), 0.04, 0.03, 'MetalDark', 0.004, (0, 1, 0), None, 1)
    for k in range(11): s.tube([(lx[0], r + 0.13, 0.1 + k * 0.29), (lx[1], r + 0.13, 0.1 + k * 0.29)], 0.015, 5, 'MetalLight')
    for z in (1.2, 2.1, 2.95):
        for x in lx: s.beam((x, r - 0.05, z), (x, r + 0.13, z), 0.03, 0.03, 'MetalDark', 0.0, (0, 0, 1))
    s.beam((0, -0.05, 0.5), (0, -0.62, 0.3), 0.26, 0.05, 'MetalLight', 0.006, (1, 0, 0) if False else (0, 0, 1), None, 1)
    for x in (-0.13, 0.13): s.beam((x, -0.05, 0.55), (x, -0.62, 0.35), 0.025, 0.13, 'MetalLight', 0.004, (0, 0, 1), None, 1)
    s.lathe([(0.34, -0.06, 'HayDark'), (0.32, 0.0, 'Gold'), (0.2, 0.07, 'PlasterOchre'), (0.09, 0.15, 'Gold'), (0, 0.19, 'Gold')], 11, Matrix.Translation((0, -0.74, 0)))
    for i in range(34):
        a = math.tau * noise(i * 1.9)
        d = 0.08 + 0.42 * noise(i * 3.7)
        s.blob((math.cos(a) * d, -0.74 + math.sin(a) * d * 0.8, max(0.008, 0.185 - d * 0.62)), (0.016, 0.011, 0.01), ('Gold', 'PlasterOchre', 'HotSpark' if False else 'HayDark')[i % 3], i, 0.0, 1, spin('Z', i * 47))
    s.box((0, -r - 0.02, 1.7), (0.5, 0.03, 0.34), 'PlasterCream', 0.006, None, None, 1)
    s.panel([(-0.03, 1.56), (0.03, 1.56), (0.05, 1.72), (0.09, 1.78), (0.03, 1.77), (0, 1.84), (-0.03, 1.77), (-0.09, 1.78), (-0.05, 1.72)], 0.014, facing((0, -r - 0.032, 0), (0, -1, 0)), 'HayDark', 0.0)
    s.done('Corpo')


def bedframe(s):
    import bmesh
    soil = bmesh.new()
    nx, ny = 16, 8
    top = [[soil.verts.new((-1.53 + 3.06 * i / nx, -0.76 + 1.52 * j / ny, 0.255 + (0.018 * math.sin(j * math.pi / 2 * 1.5) + 0.026 * (noise(i * 3.1 + j * 7.7) - 0.5)) * (0 < i < nx and 0 < j < ny))) for j in range(ny + 1)] for i in range(nx + 1)]
    for i in range(nx):
        for j in range(ny): soil.faces.new((top[i][j], top[i + 1][j], top[i + 1][j + 1], top[i][j + 1])).material_index = s.slot('Soil')
    low = [soil.verts.new((x, y, -0.1)) for x, y in ((-1.53, -0.76), (1.53, -0.76), (1.53, 0.76), (-1.53, 0.76))]
    soil.faces.new(list(reversed(low)))
    edges = ([top[i][0] for i in range(nx + 1)], [top[nx][j] for j in range(ny + 1)], [top[i][ny] for i in range(nx, -1, -1)], [top[0][j] for j in range(ny, -1, -1)])
    for k, edge in enumerate(edges): soil.faces.new([low[k], low[(k + 1) % 4]] + list(reversed(edge)))
    for f in soil.faces:
        if len(f.verts) > 4: f.material_index = s.slot('Soil')
    s.take(soil, Matrix.Identity(4))
    for i in range(12): s.blob((-1.35 + 2.7 * noise(i * 2.1), -0.6 + 1.2 * noise(i * 4.3), 0.262), (0.045, 0.035, 0.022), 'Soil', i, 0.25, 1)
    for y in (-0.8, 0.8):
        for k, z in enumerate((-0.08, 0.13, 0.32)): s.beam((-1.6, y, z), (1.6, y, z), 0.2 if z < 0.3 else 0.13, 0.07, pick(planks, k * 2.7 + y * 3), 0.01, (0, 1, 0), None, 1)
    for x in (-1.55, 1.55):
        for k, z in enumerate((-0.08, 0.13, 0.32)): s.beam((x, -0.77, z), (x, 0.77, z), 0.2 if z < 0.3 else 0.13, 0.07, pick(planks, k * 1.7 + x * 3), 0.01, (1, 0, 0), None, 1)
        for y in (-0.8, 0.8):
            s.box((x, y, 0.1), (0.15, 0.13, 0.78), 'WoodDark', 0.012, None, None, 1)
            for z in (0.13, 0.32): nail(s, x, y + math.copysign(0.066, y), z, (0, math.copysign(1, y), 0), 0.014)
    for y in (-0.8, 0.8): s.box((0, y, 0.1), (0.1, 0.11, 0.7), 'WoodDark', 0.01, None, None, 1)


def canteiro():
    s = Shape()
    bedframe(s)
    s.done('Corpo')


def canteiro_trelica():
    s = Shape()
    bedframe(s)
    y = 0.8
    for x in (-1.5, 0, 1.5): s.box((x, y, 0.95), (0.08, 0.08, 1.9), 'WoodDark', 0.01, None, None, 1)
    s.beam((-1.58, y, 1.9), (1.58, y, 1.9), 0.09, 0.09, 'WoodDark', 0.01, (0, 1, 0), None, 1)
    for k in range(-3, 13):
        for d, off in ((1, -0.016), (-1, 0.016)):
            x0 = -1.5 + k * 0.3 if d > 0 else 1.5 - k * 0.3
            lo, hi = 0.42, 1.86
            a, b = x0, x0 + d * (hi - lo)
            za, zb = lo, hi
            if d > 0:
                if a < -1.5: za += -1.5 - a; a = -1.5
                if b > 1.5: zb -= b - 1.5; b = 1.5
            else:
                if a > 1.5: za += a - 1.5; a = 1.5
                if b < -1.5: zb -= -1.5 - b; b = -1.5
            if zb - za < 0.15: continue
            s.beam((a, y + off, za), (b, y + off, zb), 0.035, 0.014, pick(planks, k + d * 3), 0.0, (0, 1, 0))
    s.done('Corpo')


models = (cerca_madeira, cerca_arame, cerca_pedra, porteira, portinhola, cocho, bebedouro, ninho, galinheiro, casinha_ovelha, baia_cavalo, viveiro, fardo_feno, silo, canteiro, canteiro_trelica)
