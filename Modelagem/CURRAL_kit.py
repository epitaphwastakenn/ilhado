import math, os, sys
from mathutils import Matrix, Vector
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from DECOR_kit import Shape, noise, spin, empty, curve, facing

planks = ('WoodLight', 'PlankLight', 'WoodLight', 'LogLight', 'PlankDark')
greys = ('BarkGray', 'DeadWood', 'PlankDark', 'DeadWood', 'WoodLight')
stones = ('RockLight', 'StoneBlock', 'RockMid', 'PaleRock', 'RockMid', 'Concrete')
reds = ('TimberRed', 'TimberRed', 'TimberRedDark', 'TimberRed', 'RoofRed')
shingles = ('RoofShingle', 'RoofShingleDark', 'RoofShingle', 'PlankDark', 'RoofShingle')


def pick(options, seed): return options[int(noise(seed) * len(options)) % len(options)]


def log(s, x, y, low, high, radius, color='BarkLight', end='LogEnd', sides=8, lean=0.0, seed=1.0):
    wob = lambda k: radius * (0.94 + 0.12 * noise(seed + k))
    h = high - low
    s.lathe([(wob(1) * 0.9, low, color), (wob(2), low + h * 0.3, color), (wob(3) * 0.96, low + h * 0.7, color), (wob(4) * 0.95, high - radius * 0.35, color), (radius * 0.72, high, end)], sides, Matrix.Translation((x + lean, y, 0)) @ Matrix.Rotation(seed * 2.1, 4, 'Z'))


def nail(s, x, y, z, normal=(0, -1, 0), r=0.011): s.rivet((x, y, z), normal, r, 'MetalDark', 5)


def straw(s, center, spread, count, seed=1.0, length=0.16, lift=0.4, colors=('Hay', 'HayDark', 'Hay')):
    for i in range(count):
        a = math.tau * noise(seed + i * 1.7)
        r = math.sqrt(noise(seed + i * 3.1))
        p = Vector(center) + Vector((math.cos(a) * r * spread[0], math.sin(a) * r * spread[1], (noise(seed + i * 5.3) - 0.5) * (spread[2] if len(spread) > 2 else 0.0)))
        b = a + (noise(seed + i * 2.3) - 0.5) * 2.4
        d = Vector((math.cos(b), math.sin(b), (noise(seed + i * 4.7) - 0.3) * lift)).normalized() * length * (0.6 + 0.7 * noise(seed + i * 6.1))
        s.tube([p - d * 0.3, p + d * 0.5 + Vector((0, 0, 0.012)), p + d], [0.006, 0.0065, 0.003], 3, colors[i % len(colors)])


def wallboards(s, x0, x1, low, high, y, thick, colors, seed=1.0, wide=0.24, gap=0.006, top=None, turn=None, bevel=0.005):
    count = max(1, round((x1 - x0) / wide))
    step = (x1 - x0) / count
    for i in range(count):
        a, b = x0 + step * i + gap / 2, x0 + step * (i + 1) - gap / 2
        drop = (noise(seed + i * 1.3) - 0.5) * 0.012
        color = pick(colors, seed + i * 2.7)
        if top: place, outline = facing((0, y + thick / 2, 0), (0, -1, 0)), [(a, low), (b, low), (b, top(b)), (a, top(a))]
        else: place, outline = facing((0, y + thick / 2, 0), (0, -1, 0)), [(a, low), (b, low), (b, high + drop), (a, high + drop)]
        s.panel(outline, thick + (noise(seed + i * 4.1) - 0.5) * 0.008, place, color, bevel, 1)


def boardroof(s, x0, x1, y0, z0, y1, z1, rows, colors, seed=1.0, thick=0.035, lap=0.05):
    a, b = Vector((0, y0, z0)), Vector((0, y1, z1))
    along = b - a
    step = along / rows
    up = Vector((0, -along.z, along.y)).normalized()
    if up.z < 0: up = -up
    for i in range(rows):
        p = a + step * i - along.normalized() * lap
        q = a + step * (i + 1)
        c = (p + q) / 2 + up * (thick * 0.5 + 0.006)
        angle = math.atan2(along.z, along.y)
        turn = Matrix.Rotation(angle, 3, 'X') @ Matrix.Rotation(-0.045 if along.y > 0 else -0.045, 3, 'X')
        cuts = [x0] + sorted(x0 + (x1 - x0) * ((k + 0.3 + 0.5 * noise(seed + i * 3.3 + k)) / 3) for k in range(1, 3)) + [x1]
        for k in range(3):
            s.box(((cuts[k] + cuts[k + 1]) / 2, c.y, c.z), (cuts[k + 1] - cuts[k] - 0.004, (q - p).length, thick), pick(colors, seed + i * 1.9 + k * 7.1), 0.004, turn, None, 1)


def rock(s, center, size, color, seed=1.0, turn=None, rough=0.05):
    import bmesh
    piece = bmesh.new()
    bmesh.ops.create_cube(piece, size=1.0)
    bmesh.ops.bevel(piece, geom=list(piece.edges), offset=0.16, segments=1, affect='EDGES', profile=0.5)
    for i, v in enumerate(piece.verts):
        k = 1 + (noise(seed + i * 3.7) - 0.5) * 2 * rough
        v.co = Vector((v.co.x * size[0] * k, v.co.y * size[1] * (1 + (noise(seed + i * 5.9) - 0.5) * rough), v.co.z * size[2] * k))
    s.take(piece, Matrix.Translation(center) @ (turn.to_4x4() if turn else Matrix.Identity(4)), color)


def hoop(s, center, radius, color='MetalDark', wide=0.045, thick=0.014, sides=16, squash=1.0):
    z = center[2]
    s.lathe([(radius, z - wide / 2, color), (radius + thick, z - wide / 2, color), (radius + thick, z + wide / 2, color), (radius, z + wide / 2, color), (radius, z - wide / 2, color)], sides, Matrix.Translation((center[0], center[1], 0)), (False, False), 0.0, squash)


def ironhinge(s, x, y, z, length, side=1):
    s.beam((x, y, z), (x + length * side, y, z), 0.05, 0.016, 'MetalDark', 0.004, (0, 0, 1), None, 1)
    for k in (0.25, 0.75): nail(s, x + length * side * k, y - 0.008, z)
