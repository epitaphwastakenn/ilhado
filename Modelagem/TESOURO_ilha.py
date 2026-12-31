import math, os, random, sys
import bpy, bmesh
from mathutils import Matrix, Vector, noise
from ilhado_blender import export, preview, reset, root, swatch

tau = math.tau
shots = os.path.join(root, 'shots', 'bl')


class Peca:
    def __init__(self, name, pivot=(0, 0, 0), parent=None):
        self.name, self.pivot, self.parent = name, Vector(pivot), parent
        self.bm = bmesh.new()
        self.colors = []

    def slot(self, color):
        if color not in self.colors: self.colors.append(color)
        return self.colors.index(color)

    def face(self, points, color, smooth=False):
        verts = [p if isinstance(p, bmesh.types.BMVert) else self.bm.verts.new(p) for p in points]
        try: made = self.bm.faces.new(verts)
        except ValueError: return None
        made.material_index, made.smooth = self.slot(color), smooth
        return made

    def box(self, center, size, color, bevel=0.01, turn=None, taper=None, jitter=0, rng=None):
        made = bmesh.new()
        bmesh.ops.create_cube(made, size=1)
        for v in made.verts:
            v.co = Vector(v.co[i] * size[i] for i in range(3))
            if taper and v.co.z > 0: v.co.x, v.co.y = v.co.x * taper[0], v.co.y * taper[1]
            if jitter: v.co += Vector(rng.uniform(-jitter, jitter) for _ in range(3))
        if bevel: bmesh.ops.bevel(made, geom=made.edges[:], offset=min(bevel, min(size) * 0.42), segments=1, affect='EDGES')
        self.merge(made, Matrix.Translation(center) @ (turn or Matrix()), color)

    def merge(self, made, place, color, smooth=False):
        index, seen = self.slot(color), {}
        for v in made.verts: seen[v] = self.bm.verts.new(place @ v.co)
        for f in made.faces:
            g = self.bm.faces.new([seen[v] for v in f.verts])
            g.material_index, g.smooth = index, smooth
        made.free()

    def lathe(self, profile, color, sides=12, place=None, smooth=True, cap=(True, True), scale=(1, 1)):
        place = place or Matrix()
        colors = color if isinstance(color, list) else [color] * (len(profile) - 1)
        rings = [[self.bm.verts.new(place @ Vector((math.cos(tau * i / sides) * r * scale[0], math.sin(tau * i / sides) * r * scale[1], z))) for i in range(sides)] for r, z in profile]
        for k in range(len(rings) - 1):
            for i in range(sides): self.face([rings[k][i], rings[k][(i + 1) % sides], rings[k + 1][(i + 1) % sides], rings[k + 1][i]], colors[k], smooth)
        if cap[0]: self.face([self.bm.verts.new(v.co) for v in reversed(rings[0])], colors[0])
        if cap[1]: self.face([self.bm.verts.new(v.co) for v in rings[-1]], colors[-1])

    def tube(self, points, radius, color, sides=6, closed=False, smooth=True):
        points = [Vector(p) for p in points]
        rings, n, up = [], len(points), None
        for i, p in enumerate(points):
            ahead = points[(i + 1) % n] if closed or i < n - 1 else p
            back = points[i - 1] if closed or i > 0 else p
            way = (ahead - back).normalized()
            if up is None: up = way.orthogonal().normalized()
            up = (up - way * up.dot(way)).normalized()
            side = way.cross(up)
            r = radius[i] if isinstance(radius, (list, tuple)) else radius
            rings.append([self.bm.verts.new(p + (up * math.cos(tau * k / sides) + side * math.sin(tau * k / sides)) * r) for k in range(sides)])
        for i in range(n if closed else n - 1):
            a, b = rings[i], rings[(i + 1) % n]
            for k in range(sides): self.face([a[k], a[(k + 1) % sides], b[(k + 1) % sides], b[k]], color, smooth)
        if not closed:
            self.face([self.bm.verts.new(v.co) for v in reversed(rings[0])], color)
            self.face([self.bm.verts.new(v.co) for v in rings[-1]], color)

    def coin(self, center, turn, color='Gold', r=0.032, thick=0.009):
        self.lathe([(r * 0.86, 0), (r, thick * 0.3), (r, thick * 0.7), (r * 0.86, thick)], [color, 'AgedGold', color], 9, Matrix.Translation(center) @ turn, False)

    def rivet(self, center, normal, r=0.013, color='DrillIron'):
        self.lathe([(r, 0), (r * 0.8, r * 0.45), (r * 0.3, r * 0.7)], color, 6, Matrix.Translation(center) @ Vector(normal).to_track_quat('Z', 'Y').to_matrix().to_4x4(), True, (False, True))

    def gem(self, center, r, color, turn=None):
        self.lathe([(r * 0.05, -r * 0.8), (r, 0), (r * 0.62, r * 0.42)], color, 6, Matrix.Translation(center) @ (turn or Matrix()), False)

    def build(self):
        bmesh.ops.recalc_face_normals(self.bm, faces=[f for f in self.bm.faces]) if self.name in ('terra', 'cova') else None
        for v in self.bm.verts: v.co -= self.pivot
        mesh = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(mesh)
        obj = bpy.data.objects.new(self.name, mesh)
        for color in self.colors: mesh.materials.append(swatch(color))
        obj.location = self.pivot
        bpy.context.scene.collection.objects.link(obj)
        if self.parent:
            obj.parent = self.parent
            obj.matrix_parent_inverse = Matrix.Translation(-self.parent.location)
        return obj


def spin(axis, degrees): return Matrix.Rotation(math.radians(degrees), 4, axis)


def lying(rng, lean=28): return spin('Z', rng.uniform(0, 360)) @ spin('X', rng.uniform(-lean, lean)) @ spin('Y', rng.uniform(-lean, lean))


def scroll(p, center, length, radius, turn, ink=False):
    place = Matrix.Translation(center) @ turn
    coil = [(radius * (1 - 0.72 * t) * math.cos(tau * 1.75 * t), radius * (1 - 0.72 * t) * math.sin(tau * 1.75 * t)) for t in [i / 22 for i in range(23)]]
    for a, b in zip(coil, coil[1:]):
        for flip in (1, -1):
            quad = [Vector((a[0], a[1], -length / 2)), Vector((b[0], b[1], -length / 2)), Vector((b[0], b[1], length / 2)), Vector((a[0], a[1], length / 2))]
            p.face([place @ (v if flip == 1 else v * 1) for v in (quad if flip == 1 else reversed(quad))], 'Paper' if flip == 1 else 'MummyCloth', True)


def garrafa():
    reset()
    miolo, vidro = Peca('miolo'), Peca('vidro')
    axis = spin('Y', 90)
    outer = [(0.045, 0.0), (0.094, 0.006), (0.108, 0.024), (0.112, 0.06), (0.112, 0.235), (0.104, 0.272), (0.078, 0.308), (0.048, 0.335), (0.038, 0.36), (0.036, 0.425), (0.047, 0.43), (0.05, 0.442), (0.047, 0.456), (0.036, 0.46)]
    vidro.lathe(outer, 'JungleGrass', 16, axis, True, (True, False))
    miolo.lathe([(0.049, 0.426), (0.054, 0.434), (0.054, 0.45), (0.049, 0.458)], 'PaintGreen', 16, axis, True, (False, False))
    miolo.lathe([(0.032, 0.40), (0.035, 0.455), (0.042, 0.475), (0.041, 0.515), (0.034, 0.522)], 'PlankLight', 10, axis, True)
    miolo.lathe([(0.0355, 0.463), (0.0415, 0.474)], 'PlankDark', 10, axis, True, (False, False))
    scroll(miolo, (0.16, 0, -0.012), 0.235, 0.058, axis)
    ring = lambda x, r, t, color: miolo.tube([(x, math.cos(tau * i / 14) * r, math.sin(tau * i / 14) * r - 0.012) for i in range(14)], t, color, 5, True)
    ring(0.15, 0.06, 0.009, 'ClothRed')
    ring(0.168, 0.06, 0.009, 'ClothRed')
    miolo.box((0.16, -0.06, 0.012), (0.036, 0.016, 0.034), 'Red', 0.006)
    for k, x in enumerate((0.366, 0.38, 0.394)): miolo.tube([(x, math.cos(tau * i / 12) * 0.041, math.sin(tau * i / 12) * 0.041) for i in range(12)], 0.0075, 'Rope', 5, True)
    miolo.tube([(0.38, -0.042, 0.01), (0.37, -0.066, -0.02), (0.35, -0.085, -0.055), (0.36, -0.1, -0.085)], [0.007, 0.007, 0.006, 0.005], 'Rope', 5)
    vidro.build(), miolo.build()
    export('TESOURO/garrafa')
    preview(shots + '/garrafa.png', (20, 90), 25, 560)


def heap(p, rng, rings, height, color, dark, hollow=False, sides=18, wobble=0.12):
    layers = []
    for r, h in rings:
        layer = []
        for i in range(sides):
            a = tau * i / sides
            away = r * (1 + wobble * noise.noise(Vector((math.cos(a) * 1.7, math.sin(a) * 1.7, r * 2 + 3.1))) * 1.6)
            lift = h * height * (1 + 0.35 * noise.noise(Vector((math.cos(a) * r * 4, math.sin(a) * r * 4, 9.4))))
            layer.append(p.bm.verts.new((math.cos(a) * away, math.sin(a) * away, lift if h > 0 else h)))
        layers.append(layer)
    for k in range(len(layers) - 1):
        for i in range(sides): p.face([layers[k][i], layers[k][(i + 1) % sides], layers[k + 1][(i + 1) % sides], layers[k + 1][i]], dark if rng.random() < 0.3 else color)
    if not hollow: p.face(layers[-1], color)


def clods(p, rng, count, low, high, color, z=0.0):
    for i in range(count):
        a, r, s = rng.uniform(0, tau), rng.uniform(low, high), rng.uniform(0.022, 0.062)
        ball = bmesh.new()
        bmesh.ops.create_icosphere(ball, subdivisions=1, radius=s)
        for v in ball.verts: v.co = Vector((v.co.x * 1.15, v.co.y, v.co.z * 0.72)) * rng.uniform(0.82, 1.15)
        p.merge(ball, Matrix.Translation((math.cos(a) * r, math.sin(a) * r, z + s * 0.32)) @ spin('Z', rng.uniform(0, 360)), color[i % len(color)])


def tabua(p, rng, angle, lift, color, dark):
    turn = spin('Z', angle)
    length, wide, thick, cuts = 1.42, 0.165, 0.045, 7
    rows = []
    for i in range(cuts + 1):
        x = -length / 2 + length * i / cuts
        bend = 0.03 * (1 - (2 * x / length) ** 2)
        edge = rng.uniform(-0.008, 0.008)
        ends = i in (0, cuts)
        row = []
        for side, top in ((-1, 0), (1, 0), (1, 1), (-1, 1)):
            off = rng.uniform(-0.05, 0.05) if ends else 0
            row.append(p.bm.verts.new(turn @ Vector((x + off, side * (wide / 2 + edge), lift + bend + top * thick))))
        rows.append(row)
    for i in range(cuts):
        for k in range(4): p.face([rows[i][k], rows[i][(k + 1) % 4], rows[i + 1][(k + 1) % 4], rows[i + 1][k]], color)
    p.face(list(reversed(rows[0])), dark), p.face(rows[-1], dark)
    for s in (-0.3, 0.12, 0.42):
        n = 6
        for side in (-0.035, 0.04):
            x = s * length + rng.uniform(-0.05, 0.05)
            bend = 0.03 * (1 - (2 * x / length) ** 2)
            p.box(turn @ Vector((x, side, lift + bend + thick)), (rng.uniform(0.12, 0.26), 0.008, 0.004), dark, 0, turn)
    for s in (-0.42, 0.42):
        x = s * length
        p.rivet(turn @ Vector((x, 0.03, lift + 0.03 * (1 - (2 * x / length) ** 2) + thick)), (0, 0, 1), 0.013, 'Rust')


def marca():
    reset()
    rng = random.Random(4)
    terra, tabuas = Peca('terra'), Peca('tabuas')
    heap(terra, rng, [(0.98, -0.14), (0.86, 0.12), (0.66, 0.52), (0.42, 0.86), (0.2, 1.0)], 0.2, 'Soil', 'BarkDark')
    clods(terra, rng, 22, 0.7, 1.08, ['Soil', 'BarkDark', 'Dirt'], -0.02)
    tabua(tabuas, rng, 41, 0.185, 'WoodLight', 'WoodDark')
    tabua(tabuas, rng, -47, 0.232, 'PlankDark', 'WoodDark')
    for x, y, z in ((0.012, -0.03, 0.31), (-0.03, 0.028, 0.31)): tabuas.rivet((x, y, z), (0, 0, 1), 0.016, 'DrillIron')
    stones = Peca('pedras')
    for i, (a, r, s) in enumerate(((0.35, 0.86, 0.11), (1.9, 0.9, 0.085), (2.25, 0.96, 0.06), (3.6, 0.84, 0.12), (5.2, 0.93, 0.09))):
        ball = bmesh.new()
        bmesh.ops.create_icosphere(ball, subdivisions=1, radius=s)
        for v in ball.verts: v.co = Vector((v.co.x * 1.25, v.co.y, v.co.z * 0.75)) * rng.uniform(0.85, 1.12)
        stones.merge(ball, Matrix.Translation((math.cos(a) * r, math.sin(a) * r, 0.06)) @ spin('Z', i * 70), ('RockMid', 'RockLight', 'RockDark')[i % 3])
    terra.build(), tabuas.build(), stones.build()
    export('TESOURO/marca')
    preview(shots + '/marca.png', (25, 90), 35, 560)
    reset()
    rng = random.Random(9)
    cova = Peca('cova')
    heap(cova, rng, [(1.42, -0.5), (1.36, 0.06), (1.24, 0.42), (1.12, 0.84), (1.0, 1.0), (0.9, 0.72), (0.76, 0.42), (0.4, 0.4)], 0.23, 'Soil', 'BarkDark', False, 28, 0.13)
    clods(cova, rng, 58, 1.12, 1.62, ['Soil', 'BarkDark', 'Dirt'], -0.03)
    clods(cova, rng, 26, 0.88, 1.14, ['Soil', 'Dirt', 'BarkDark'], 0.17)
    clods(cova, rng, 14, 0.2, 0.8, ['Soil', 'BarkDark'], 0.08)
    cova.build()
    export('TESOURO/cova')


wide, deep, wall = 1.3, 0.8, 0.5
half, back = wide / 2, deep / 2


def arch(t, r, lift=0.0): return Vector((0, -math.cos(math.pi * t) * r, math.sin(math.pi * t) * r * 0.86 + lift))


def bau():
    reset()
    rng = random.Random(21)
    corpo = Peca('corpo')
    planks = ['WoodDark', 'PlankDark', 'WoodDark', 'BarkLight']
    rows = 4
    tall = (wall - 0.06) / rows
    for i in range(rows):
        z = 0.06 + tall * (i + 0.5)
        flare = 0.93 + 0.07 * (i + 1) / rows
        for s in (-1, 1):
            corpo.box((0, s * (back * flare - 0.025), z), (wide * flare - 0.03, 0.05, tall - 0.008), planks[(i + (s > 0)) % 4], 0.009)
            corpo.box((s * (half * flare - 0.025), 0, z), (0.05, deep * flare - 0.07, tall - 0.008), planks[(i + 2 + (s > 0)) % 4], 0.009)
        corpo.box((0, 0, z), (wide * flare - 0.09, deep * flare - 0.09, tall), 'BarkDark', 0) if i < 2 else None
    corpo.box((0, 0, 0.035), (wide * 0.97, deep * 0.97, 0.07), 'BarkDark', 0.014)
    for s in (-1, 1):
        corpo.box((0, s * (back - 0.016), wall - 0.018), (wide + 0.035, 0.062, 0.058), 'DrillIron', 0.01)
        corpo.box((s * (half - 0.012), 0, wall - 0.018), (0.062, deep + 0.02, 0.058), 'DrillIron', 0.01)
        for t in (-1, 1):
            corpo.box((s * (half * 0.955), t * (back * 0.955), 0.25), (0.125, 0.125, 0.46), 'DrillIron', 0.014, None, (1.03, 1.03))
            corpo.box((s * (half * 0.94), t * (back * 0.94), 0.05), (0.17, 0.17, 0.1), 'AgedGoldDark', 0.018)
            for z in (0.14, 0.25, 0.36):
                corpo.rivet((s * (half * 0.955 - 0.005), t * (back * 0.955 + 0.063), z), (0, t, 0), 0.014, 'AgedGold')
                corpo.rivet((s * (half * 0.955 + 0.063), t * (back * 0.955 - 0.005), z), (s, 0, 0), 0.014, 'AgedGold')
    for x in (-0.3, 0.3):
        for s in (-1, 1):
            corpo.box((x, s * (back * 0.975 + 0.006), 0.255), (0.088, 0.03, 0.44), 'DrillIron', 0.008)
            for z in (0.1, 0.24, 0.38): corpo.rivet((x, s * (back * 0.975 + 0.02), z), (0, s, 0), 0.015, 'AgedGold')
    for s in (-1, 1):
        x = s * (half * 0.985 + 0.012)
        corpo.box((x, 0, 0.33), (0.03, 0.27, 0.07), 'AgedGoldDark', 0.01)
        for y in (-0.095, 0.095): corpo.tube([(x, y, 0.33), (x + s * 0.045, y, 0.335), (x + s * 0.05, y, 0.31)], 0.014, 'AgedGold', 6)
        corpo.tube([(x + s * (0.048 + 0.02 * math.sin(math.pi * i / 10)), -0.095 + 0.19 * i / 10, 0.315 - 0.095 * math.sin(math.pi * i / 10)) for i in range(11)], 0.016, 'Rope', 7)
    front = -(back + 0.018)
    corpo.box((0, front, 0.385), (0.21, 0.035, 0.2), 'AgedGold', 0.014)
    corpo.box((0, front - 0.02, 0.385), (0.155, 0.014, 0.145), 'AgedGoldDark', 0.006)
    corpo.lathe([(0.026, 0), (0.026, 0.012)], 'BarkDark', 10, Matrix.Translation((0, front - 0.026, 0.4)) @ spin('X', 90), False)
    corpo.box((0, front - 0.032, 0.365), (0.02, 0.014, 0.05), 'BarkDark', 0)
    for s in (-1, 1):
        for z in (0.305, 0.465): corpo.rivet((s * 0.085, front - 0.017, z), (0, -1, 0), 0.011, 'BrassDark')
    for i in range(9):
        a, x = rng.choice((-1, 1)), rng.choice((-1, 1)) * rng.uniform(0.4, 0.56)
        r = rng.uniform(0.016, 0.03)
        corpo.lathe([(r, 0), (r * 0.72, r * 0.8), (r * 0.4, r * 0.95)], 'Bone', 7, Matrix.Translation((x, a * (back * 0.94 + 0.004), rng.uniform(0.1, 0.2))) @ Vector((0, a, 0)).to_track_quat('Z', 'Y').to_matrix().to_4x4(), False)
    body = corpo.build()

    hinge = (0, back - 0.01, wall + 0.012)
    tampa = Peca('tampa', hinge)
    staves, r = 8, back - 0.004
    for i in range(staves):
        for a, b, inner in ((i / staves, (i + 1) / staves, False),):
            gap = 0.006
            pts = [arch(a + gap, r), arch(b - gap, r), arch(b - gap, r - 0.05), arch(a + gap, r - 0.05)]
            left, right = [Vector((-half + 0.012, p.y, p.z + hinge[2])) for p in pts], [Vector((half - 0.012, p.y, p.z + hinge[2])) for p in pts]
            color = planks[i % 4]
            for k in range(4):
                n = (k + 1) % 4
                tampa.face([left[k], right[k], right[n], left[n]], 'Velvet' if k == 2 else color)
            tampa.face(left[::-1], color), tampa.face(right, color)
    for i in range(24):
        a, b = i / 24, (i + 1) / 24
        for q, flip, color in ((r - 0.018, False, 'BarkDark'), (r - 0.054, True, 'Velvet')):
            pts = [arch(a, q), arch(b, q)]
            quad = [Vector((-half + 0.02, pts[0].y, pts[0].z + hinge[2])), Vector((half - 0.02, pts[0].y, pts[0].z + hinge[2])), Vector((half - 0.02, pts[1].y, pts[1].z + hinge[2])), Vector((-half + 0.02, pts[1].y, pts[1].z + hinge[2]))]
            tampa.face(quad[::-1] if flip else quad, color)
    for s in (-1, 1):
        x = s * (half - 0.05)
        rim = [arch(i / 12, r - 0.006) for i in range(13)]
        for depth, flip in ((x + s * 0.022, s < 0), (x - s * 0.022, s > 0)):
            pts = [Vector((depth, p.y, p.z + hinge[2])) for p in rim]
            tampa.face(pts if flip else pts[::-1], 'WoodDark' if depth * s > x * s else 'Velvet')
    for x, w in ((-half + 0.02, 0.085), (-0.3, 0.088), (0.3, 0.088), (half - 0.02, 0.085)):
        cuts = 12
        for i in range(cuts):
            a, b = arch(i / cuts, r + 0.022), arch((i + 1) / cuts, r + 0.022)
            c, d = arch((i + 1) / cuts, r - 0.012), arch(i / cuts, r - 0.012)
            left, right = [Vector((x - w / 2, p.y, p.z + hinge[2])) for p in (a, b, c, d)], [Vector((x + w / 2, p.y, p.z + hinge[2])) for p in (a, b, c, d)]
            tampa.face([left[0], right[0], right[1], left[1]], 'DrillIron')
            tampa.face([left[3], left[2], right[2], right[3]], 'DrillIron')
            tampa.face(left[::-1], 'DrillIron'), tampa.face(right, 'DrillIron')
        for t in (0.1, 0.26, 0.42, 0.58, 0.74, 0.9):
            p = arch(t, r + 0.021)
            tampa.rivet((x, p.y, p.z + hinge[2]), (0, p.y, p.z), 0.015, 'AgedGold')
    for s in (-1, 1): tampa.box((0, s * (back - 0.02), hinge[2] + 0.02), (wide + 0.03, 0.058, 0.046), 'DrillIron', 0.01)
    for s in (-1, 1): tampa.box((s * (half - 0.012), 0, hinge[2] + 0.02), (0.056, deep - 0.03, 0.046), 'DrillIron', 0.01)
    tampa.box((0, -(back + 0.02), wall + 0.02), (0.11, 0.032, 0.15), 'AgedGold', 0.012)
    skull = Matrix.Translation((0, -(back + 0.026), wall + 0.12))
    ball = bmesh.new()
    bmesh.ops.create_icosphere(ball, subdivisions=2, radius=0.062)
    for v in ball.verts: v.co = Vector((v.co.x * (0.78 if v.co.z < -0.02 else 1.0), v.co.y * 0.62, v.co.z))
    tampa.merge(ball, skull, 'Bone', True)
    tampa.box(skull @ Vector((0, -0.012, -0.055)), (0.066, 0.044, 0.04), 'Bone', 0.01)
    for s in (-1, 1): tampa.lathe([(0.0175, 0), (0.012, 0.007)], 'BarkDark', 8, skull @ Matrix.Translation((s * 0.024, -0.034, -0.004)) @ spin('X', 90), False)
    tampa.box(skull @ Vector((0, -0.038, -0.028)), (0.011, 0.01, 0.018), 'BarkDark', 0)
    for x in (-0.018, 0, 0.018): tampa.box(skull @ Vector((x, -0.035, -0.06)), (0.004, 0.006, 0.026), 'BarkDark', 0)
    for angle in (32, -32): tampa.tube([skull @ (spin('Y', angle) @ Vector((x, 0.012, -0.02))) for x in (-0.12, -0.105, 0.105, 0.12)], [0.02, 0.012, 0.012, 0.02], 'Bone', 6)
    for x in (-0.3, 0.3): tampa.tube([(x - 0.05, back + 0.012, hinge[2]), (x + 0.05, back + 0.012, hinge[2])], 0.02, 'AgedGoldDark', 8)
    tampa.parent = body
    tampa.build()

    ouro, joias = Peca('ouro'), Peca('joias')
    ouro.parent = joias.parent = body

    def rise(x, y): return 0.4 + 0.17 * math.exp(-((x + 0.14) / 0.34) ** 2 - (y / 0.34) ** 2) + 0.12 * math.exp(-((x - 0.34) / 0.2) ** 2 - ((y - 0.05) / 0.25) ** 2)

    nx, ny, lx, ly = 16, 10, half - 0.075, back - 0.075
    grid = [[ouro.bm.verts.new((-lx + 2 * lx * i / nx, -ly + 2 * ly * j / ny, rise(-lx + 2 * lx * i / nx, -ly + 2 * ly * j / ny) + rng.uniform(-0.012, 0.012))) for j in range(ny + 1)] for i in range(nx + 1)]
    for i in range(nx):
        for j in range(ny): ouro.face([grid[i][j], grid[i + 1][j], grid[i + 1][j + 1], grid[i][j + 1]], rng.choice(('Gold', 'Gold', 'AgedGold', 'Coin')))
    for i in range(120):
        x, y = rng.uniform(-lx + 0.03, lx - 0.03), rng.uniform(-ly + 0.03, ly - 0.03)
        ouro.coin((x, y, rise(x, y) + rng.uniform(0.002, 0.016)), lying(rng, 34), rng.choice(('Gold', 'Gold', 'Coin')))
    for i in range(5): ouro.coin((-0.44 + rng.uniform(-0.004, 0.004), -0.2 + rng.uniform(-0.004, 0.004), 0.44 + i * 0.01), spin('Z', i * 25))
    cup = Matrix.Translation((0.32, -0.06, 0.53)) @ spin('Y', 24) @ spin('X', 14)
    ouro.lathe([(0.055, 0), (0.05, 0.012), (0.014, 0.03), (0.012, 0.075), (0.026, 0.09), (0.06, 0.12), (0.07, 0.165), (0.068, 0.2), (0.058, 0.198), (0.05, 0.13)], 'AgedGold', 12, cup, True, (True, True))
    crown = Matrix.Translation((-0.16, 0.0, 0.575)) @ spin('X', 16) @ spin('Y', -9)
    pts = 10
    for i in range(pts * 2):
        a, b = tau * i / (pts * 2), tau * (i + 1) / (pts * 2)
        ha, hb = (0.115 if i % 4 == 0 else 0.085 if i % 2 == 0 else 0.05), (0.115 if (i + 1) % 4 == 0 else 0.085 if (i + 1) % 2 == 0 else 0.05)
        for rr, flip in ((0.112, 1), (0.102, -1)):
            quad = [crown @ Vector((math.cos(q) * rr, math.sin(q) * rr, z)) for q, z in ((a, 0), (b, 0), (b, hb), (a, ha))]
            ouro.face(quad if flip == 1 else quad[::-1], 'Gold')
    ouro.tube([crown @ Vector((math.cos(tau * i / 20) * 0.112, math.sin(tau * i / 20) * 0.112, 0.008)) for i in range(20)], 0.013, 'AgedGold', 6, True)
    for i in range(5): joias.gem(crown @ Vector((math.cos(tau * i / 5) * 0.115, math.sin(tau * i / 5) * 0.115, 0.034)), 0.019, ('Red', 'LumeCyan', 'Red', 'LumeTeal', 'Red')[i], crown.to_3x3().to_4x4() @ spin('Z', 72 * i) @ spin('Y', 90))
    for i in range(30):
        t = i / 29
        x, y = 0.02 + 0.22 * t, -0.2 - 0.09 * math.sin(t * 7)
        ball = bmesh.new()
        bmesh.ops.create_icosphere(ball, subdivisions=1, radius=0.0145)
        ouro.merge(ball, Matrix.Translation((x, max(y, -ly), rise(x, max(y, -ly)) + 0.02)), 'PlasterWhite', True)
    for x, y, r2, color in ((0.1, 0.16, 0.036, 'LumeTeal'), (-0.38, 0.12, 0.04, 'Red'), (0.46, -0.18, 0.034, 'LumeCyan'), (-0.32, -0.16, 0.03, 'LumeViolet'), (0.13, -0.1, 0.03, 'Red')): joias.gem((x, y, rise(x, y) + 0.03), r2, color, lying(rng, 25))
    hold = Matrix.Translation((-0.42, 0.16, 0.44)) @ spin('Y', -24) @ spin('X', -12)
    ouro.tube([hold @ Vector((0, 0, z)) for z in (0, 0.13)], 0.014, 'Leather', 7)
    ouro.tube([hold @ Vector((0.085 * math.cos(math.pi * i / 8) - 0.02, 0, 0.01 + 0.075 * math.sin(math.pi * i / 8))) for i in range(9)], 0.009, 'AgedGold', 6)
    ouro.lathe([(0.012, 0), (0.024, 0.014), (0.02, 0.034), (0.006, 0.042)], 'Gold', 8, hold @ Matrix.Translation((0, 0, 0.13)))
    ouro.build(), joias.build()
    export('TESOURO/bau')
    preview(shots + '/bau_fechado.png', (20, 200), 18, 620)
    lid = bpy.data.objects['tampa']
    lid.rotation_euler = (math.radians(-104), 0, 0)
    preview(shots + '/bau_aberto.png', (15, 330), 30, 620)


def mapa():
    reset()
    rng = random.Random(3)
    p = Peca('mapa')
    w, h, cols, rows = 0.34, 0.25, 12, 9
    def z(x, y): return 0.012 + 0.02 * (2 * x / w) ** 2 + 0.006 * math.sin(x * 26 + y * 13)
    def edge(i, j):
        x, y = -w / 2 + w * i / cols, -h / 2 + h * j / rows
        if i in (0, cols): x += rng.uniform(-0.01, 0.007) * (1 if i else -1)
        if j in (0, rows): y += rng.uniform(-0.012, 0.007) * (1 if j else -1)
        return Vector((x, y, z(x, y)))
    top = [[edge(i, j) for j in range(rows + 1)] for i in range(cols + 1)]
    for i in range(cols):
        for j in range(rows):
            quad = [top[i][j], top[i + 1][j], top[i + 1][j + 1], top[i][j + 1]]
            rim = i in (0, cols - 1) or j in (0, rows - 1)
            p.face(quad, 'MummyCloth' if rim or rng.random() < 0.06 else 'PlasterCream')
            p.face([v - Vector((0, 0, 0.004)) for v in reversed(quad)], 'Hay')
    def ink(points, width, color):
        for a, b in zip(points, points[1:]):
            a, b = Vector(a), Vector(b)
            side = (b - a).normalized().orthogonal() if False else Vector((-(b - a).y, (b - a).x)).normalized() * width / 2
            p.face([(q.x, q.y, z(q.x, q.y) + 0.0022) for q in (a - side, b - side, b + side, a + side)], color)
    shore = [(math.cos(tau * i / 26) * (0.118 + 0.02 * math.sin(tau * i / 26 * 3)) - 0.005, math.sin(tau * i / 26) * (0.083 + 0.013 * math.sin(tau * i / 26 * 4 + 1))) for i in range(27)]
    shore[-1] = shore[0]
    ink(shore, 0.007, 'WoodDark')
    trail = [(-0.085, -0.045), (-0.06, -0.02), (-0.03, -0.028), (0.0, -0.005), (0.022, 0.012)]
    for a, b in zip(trail, trail[1:]):
        a, b = Vector(a), Vector(b)
        ink([a.lerp(b, 0.08), a.lerp(b, 0.62)], 0.0075, 'TimberRedDark')
    for a, b in (((0.032, 0.0), (0.078, 0.046)), ((0.078, 0.0), (0.032, 0.046))): ink([a, Vector(a).lerp(Vector(b), 0.5), b], 0.013, 'Red')
    for x, y in ((-0.05, 0.035), (-0.027, 0.045), (-0.004, 0.036)): ink([(x - 0.012, y - 0.01), (x, y + 0.012), (x + 0.012, y - 0.01)], 0.005, 'WoodDark')
    for s in (-1, 1):
        coil = [(s * (w / 2 - 0.002) + math.cos(tau * 1.4 * i / 16 - math.pi / 2) * 0.02 * (1 - 0.5 * i / 16) * s, 0.032 + 0.02 + math.sin(tau * 1.4 * i / 16 - math.pi / 2) * 0.02 * (1 - 0.5 * i / 16)) for i in range(17)]
        for a, b in zip(coil, coil[1:]):
            quad = [Vector((a[0], -h / 2 + 0.004, a[1])), Vector((b[0], -h / 2 + 0.004, b[1])), Vector((b[0], h / 2 - 0.004, b[1])), Vector((a[0], h / 2 - 0.004, a[1]))]
            p.face(quad, 'Hay', True), p.face([Vector(v) for v in reversed(quad)], 'MummyCloth', True)
    p.build()
    export('TESOURO/mapa')
    preview(shots + '/mapa.png', (10,), 60, 560)


if __name__ == '__main__':
    for make in (garrafa, marca, bau, mapa): make()
